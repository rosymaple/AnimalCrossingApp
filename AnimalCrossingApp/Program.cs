using AnimalCrossingApp.Components;
using AnimalCrossingApp.Data;
using AnimalCrossingApp.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// enable razor components and interactive server components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// connect to the local database
var sqliteConnectionString = ResolveSqliteConnectionString(
    builder.Environment.ContentRootPath,
    builder.Configuration.GetConnectionString("DefaultConnection"));

// add the database context
builder.Services.AddDbContext<Nookipedia>(options =>
    options.UseSqlite(sqliteConnectionString));

// Nookipedia API initialization
builder.Services.AddHttpClient(NookipediaService.HttpClientName, client =>
{
    client.BaseAddress = new Uri("https://api.nookipedia.com/");
});
builder.Services.AddScoped<NookipediaService>();

var app = builder.Build();

// apply updates to schema in the database
using (var migrateScope = app.Services.CreateScope())
{
    var db = migrateScope.ServiceProvider.GetRequiredService<Nookipedia>();
    await db.Database.MigrateAsync();
}

// seed database with default villagers, if user deletes all villagers
// only run if the database is empty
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
app.UseAntiforgery();   // needed for server-side components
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

