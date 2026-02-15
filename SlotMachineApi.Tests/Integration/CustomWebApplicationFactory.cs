using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using SlotMachineApi.Configuration;
using Testcontainers.MongoDb;
using Xunit;

namespace SlotMachineApi.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MongoDbContainer _mongoContainer = new MongoDbBuilder()
        .WithImage("mongo:7.0")
        .Build();

    public string ConnectionString => _mongoContainer.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _mongoContainer.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        await _mongoContainer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing IMongoClient registration
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IMongoClient));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add test MongoDB client
            services.AddSingleton<IMongoClient>(_ => new MongoClient(ConnectionString));

            // Configure test database settings
            services.Configure<MongoDbSettings>(options =>
            {
                options.ConnectionString = ConnectionString;
                options.DatabaseName = "SlotMachineTestDb";
            });
        });
    }
}
