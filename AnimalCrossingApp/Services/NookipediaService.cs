using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AnimalCrossingApp.Data;
using AnimalCrossingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalCrossingApp.Services;

public class NookipediaService
{
    public const string HttpClientName = "Nookipedia";

    private static readonly JsonSerializerOptions NookipediaJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    private readonly HttpClient _httpClient;
    private readonly Nookipedia _context;
    private readonly string? _apiKey;

    public NookipediaService(
        IHttpClientFactory httpClientFactory,
        Nookipedia context,
        IConfiguration configuration)
    {
        _httpClient = httpClientFactory.CreateClient(HttpClientName);
        _context = context;
        _apiKey = configuration["NookipediaApi:ApiKey"]?.Trim();
    }

    public async Task<List<Villager>> FetchNewHorizonsVillagersAsync()
    {
        if (string.IsNullOrEmpty(_apiKey))
        {
            throw new InvalidOperationException(
                "Nookipedia API key is missing.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, "villagers?game=nh&nhdetails=true");
        request.Headers.TryAddWithoutValidation("Accept-Version", "1.0.0");
        request.Headers.TryAddWithoutValidation("X-API-KEY", _apiKey);

        var response = await _httpClient.SendAsync(request);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException(
                "401 Unauthorized.");
        }

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<List<NookipediaVillagerDto>>(NookipediaJsonOptions);
        if (payload is null)
            throw new InvalidOperationException("Failed to deserialize villagers from Nookipedia.");

        return payload.Select(MapDtoToVillager).ToList();
    }

    public async Task SeedIfEmptyAsync()
    {
        await RepairLegacySnakeCaseSeedAsync();

        if (await _context.Villagers.AnyAsync())
            return;

        var villagers = await FetchNewHorizonsVillagersAsync();

        await _context.Villagers.AddRangeAsync(villagers);
        await _context.SaveChangesAsync();
    }

    private async Task RepairLegacySnakeCaseSeedAsync()
    {
        if (!await _context.Villagers.AnyAsync())
            return;

        var allMissingImages = await _context.Villagers.AllAsync(v =>
            string.IsNullOrWhiteSpace(v.ImageUrl) && string.IsNullOrWhiteSpace(v.IconUrl));

        var allMissingNhFlavor = await _context.Villagers.AllAsync(v =>
            string.IsNullOrWhiteSpace(v.Catchphrase) && string.IsNullOrWhiteSpace(v.Hobby));

        if (!allMissingImages || !allMissingNhFlavor)
            return;


        _context.Villagers.RemoveRange(_context.Villagers);
        await _context.SaveChangesAsync();
    }

    private static Villager MapDtoToVillager(NookipediaVillagerDto dto)
    {
        var nh = dto.NhDetails;
        return new Villager
        {
            NookId = dto.Id ?? dto.Name.ToLowerInvariant(),
            Name = dto.Name,
            Species = dto.Species,
            Gender = dto.Gender,
            Personality = dto.Personality,
            Birthday = dto.Birthday,
            Catchphrase = FirstNonEmpty(
                nh?.Catchphrase,
                dto.Phrase,
                dto.Catchphrase,
                dto.Quote,
                nh?.Quote),
            Hobby = FirstNonEmpty(nh?.Hobby),
            ImageUrl = FirstNonEmpty(nh?.ImageUrl, nh?.PhotoUrl, dto.ImageUrl),
            IconUrl = FirstNonEmpty(nh?.IconUrl, dto.IconUrl),
        };
    }

    private static string FirstNonEmpty(params string?[] values)
    {
        foreach (var v in values)
        {
            if (!string.IsNullOrWhiteSpace(v))
                return v;
        }

        return string.Empty;
    }
}

public class NookipediaVillagerDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Personality { get; set; } = string.Empty;
    public string Birthday { get; set; } = string.Empty;
    public string Phrase { get; set; } = string.Empty;
    public string Catchphrase { get; set; } = string.Empty;
    public string Quote { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    public NhDetails? NhDetails { get; set; }
}

public class NhDetails
{
    public string Hobby { get; set; } = string.Empty;
    public string Catchphrase { get; set; } = string.Empty;
    public string Quote { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string PhotoUrl { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
}
