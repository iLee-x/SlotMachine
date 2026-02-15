using MongoDB.Driver;
using SlotMachineApi.Configuration;
using SlotMachineApi.Repositories;
using SlotMachineApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure MongoDB settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// Register MongoDB client as singleton
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = builder.Configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>();
    return new MongoClient(settings?.ConnectionString ?? "mongodb://localhost:27017");
});

// Register repositories
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<IGameConfigRepository, GameConfigRepository>();

// Register services
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<ISlotMachineService, SlotMachineService>();

var app = builder.Build();

// Seed the database
await SeedDatabaseAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

async Task SeedDatabaseAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var playerRepository = scope.ServiceProvider.GetRequiredService<IPlayerRepository>();
    var playerService = scope.ServiceProvider.GetRequiredService<IPlayerService>();
    var slotMachineService = scope.ServiceProvider.GetRequiredService<ISlotMachineService>();

    // Create unique index on playerId
    await playerRepository.CreateIndexAsync();

    // Seed default player
    await playerService.EnsurePlayerExistsAsync("player1", 1000.0m);

    // Seed default game config
    await slotMachineService.EnsureConfigExistsAsync(5, 3);
}

// Make Program accessible for WebApplicationFactory
public partial class Program { }
