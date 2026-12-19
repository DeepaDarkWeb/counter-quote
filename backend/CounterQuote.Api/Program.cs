
using CounterQuote.Api.Data;
using CounterQuote.Api.Models;
using CounterQuote.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string dataFolder = Path.GetFullPath(
    builder.Configuration["DataFolder"] ?? "data",
    builder.Environment.ContentRootPath);

Directory.CreateDirectory(dataFolder);

// Register database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        $"Data Source={Path.Combine(dataFolder, "app.db")}"));

// Register calculation services
builder.Services.AddScoped<GeometryCalculator>();
builder.Services.AddScoped<QuoteCalculator>();

// Register controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Build application only after all registrations
var app = builder.Build();

// Database initialization
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Jobs.Any())
    {
        db.Jobs.AddRange(
            new Job
            {
                CustomerName = "Sample: Kitchen",
                Material = "Granite",
                CreatedDate = DateTime.UtcNow
            },
            new Job
            {
                CustomerName = "Sample: Bathroom",
                Material = "Quartz",
                CreatedDate = DateTime.UtcNow
            });

        db.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
