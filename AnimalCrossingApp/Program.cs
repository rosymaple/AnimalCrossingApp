using AnimalCrossingApp.Components;
using AnimalCrossingApp.Data;
using AnimalCrossingApp.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var sqliteConnectionString = ResolveSqliteConnectionString(
    builder.Environment.ContentRootPath,
    builder.Configuration.GetConnectionString("DefaultConnection"));

builder.Services.AddDbContext<Nookipedia>(options =>
    options.UseSqlite(sqliteConnectionString));

builder.Services.AddHttpClient(NookipediaService.HttpClientName, client =>
{
    client.BaseAddress = new Uri("https://api.nookipedia.com/");
});
builder.Services.AddScoped<NookipediaService>();

var app = builder.Build();

using (var migrateScope = app.Services.CreateScope())
{
    var db = migrateScope.ServiceProvider.GetRequiredService<Nookipedia>();
    await db.Database.MigrateAsync();
}

using (var seedScope = app.Services.CreateScope())
{
    var service = seedScope.ServiceProvider.GetRequiredService<NookipediaService>();
    await service.SeedIfEmptyAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static string ResolveSqliteConnectionString(string contentRoot, string? configured)
{
    var connectionString = string.IsNullOrWhiteSpace(configured)
        ? "Data Source=nookipedia.db"
        : configured;

    var csb = new SqliteConnectionStringBuilder(connectionString);
    if (!Path.IsPathRooted(csb.DataSource))
        csb.DataSource = Path.GetFullPath(Path.Combine(contentRoot, csb.DataSource));

    return csb.ConnectionString;
}

