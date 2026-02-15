using MongoDB.Driver;
using SlotMachineApi.Configuration;
using SlotMachineApi.Models;
using Microsoft.Extensions.Options;

namespace SlotMachineApi.Repositories;

public class GameConfigRepository : IGameConfigRepository
{
    private readonly IMongoCollection<GameConfig> _gameConfig;

    public GameConfigRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
        var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _gameConfig = database.GetCollection<GameConfig>("gameconfig");
    }

    public async Task<GameConfig?> GetConfigAsync()
    {
        return await _gameConfig.Find(_ => true).FirstOrDefaultAsync();
    }

    public async Task<GameConfig> CreateAsync(GameConfig config)
    {
        await _gameConfig.InsertOneAsync(config);
        return config;
    }

    public async Task<GameConfig?> UpdateAsync(int width, int height)
    {
        var filter = Builders<GameConfig>.Filter.Empty;
        var update = Builders<GameConfig>.Update
            .Set(c => c.Width, width)
            .Set(c => c.Height, height);
        var options = new FindOneAndUpdateOptions<GameConfig>
        {
            ReturnDocument = ReturnDocument.After
        };

        return await _gameConfig.FindOneAndUpdateAsync(filter, update, options);
    }
}
