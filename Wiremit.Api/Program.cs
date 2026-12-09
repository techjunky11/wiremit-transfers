using Microsoft.EntityFrameworkCore;
using Wiremit.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

string? envConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
string? dbPath = Environment.GetEnvironmentVariable("DB_PATH");

string connectionString = !string.IsNullOrWhiteSpace(envConnectionString)
    ? envConnectionString
    : $"Data Source={!string.IsNullOrWhiteSpace(dbPath) ? dbPath : "wiremit.db"}";

builder.Services.AddDbContext<WiremitDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WiremitDbContext>();
    DbSeeder.SeedIfEmpty(db);
}

app.MapControllers();

app.Run();

public partial class Program;