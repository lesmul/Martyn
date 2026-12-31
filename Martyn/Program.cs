using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Œcie¿ka bazy danych — ZAWSZE bezwzglêdna
var dbPath = builder.Environment.IsProduction()
    ? "/home/site/wwwroot/App_Data/windowconfig.db"
    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "windowconfig.db");

// Upewnij siê, ¿e katalog istnieje
var dir = Path.GetDirectoryName(dbPath);
if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
    Directory.CreateDirectory(dir);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();


try
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var logger = scope.ServiceProvider
        .GetRequiredService<ILogger<Program>>();

    logger.LogWarning("Rozpoczynam inicjalizacjê bazy danych.");

    // Usuniêcie starej bazy danych
    db.Database.EnsureDeleted();

    logger.LogWarning("Stara baza danych zosta³a usuniêta.");

    // Utworzenie nowej bazy wed³ug aktualnego AppDbContext
    db.Database.EnsureCreated();

    logger.LogInformation(
        "Nowa baza danych zosta³a utworzona poprawnie.");

    // Kontrola po³¹czenia
    if (!db.Database.CanConnect())
    {
        throw new Exception(
            "Nie mo¿na po³¹czyæ siê z now¹ baz¹ danych.");
    }

    logger.LogInformation(
        "Po³¹czenie z baz¹ SQLite dzia³a poprawnie.");
}
catch (Exception ex)
{
    Console.WriteLine("B£¥D INICJALIZACJI BAZY!");
    Console.WriteLine(ex.ToString());

    throw;
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
