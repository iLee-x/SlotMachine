using MongoDB.Driver;
using SlotMachineApi.Configuration;
using SlotMachineApi.Models;
using Microsoft.Extensions.Options;

namespace SlotMachineApi.Repositories;

public class PlayerRepository : IPlayerRepository
{
    private readonly IMongoCollection<Player> _players;

    public PlayerRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
        var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _players = database.GetCollection<Player>("players");
    }

    public async Task<Player?> GetByPlayerIdAsync(string playerId)
    {
        return await _players.Find(p => p.PlayerId == playerId).FirstOrDefaultAsync();
    }

    public async Task<Player> CreateAsync(Player player)
    {
        await _players.InsertOneAsync(player);
        return player;
    }

    public async Task<Player?> UpdateBalanceAsync(string playerId, decimal amount)
    {
        var filter = Builders<Player>.Filter.Eq(p => p.PlayerId, playerId);
        var update = Builders<Player>.Update.Inc(p => p.Balance, amount);
        var options = new FindOneAndUpdateOptions<Player>
        {
            ReturnDocument = ReturnDocument.After
        };

        return await _players.FindOneAndUpdateAsync(filter, update, options);
    }

    public async Task<Player?> DeductBetIfSufficientAsync(string playerId, decimal bet)
    {
        var filter = Builders<Player>.Filter.And(
            Builders<Player>.Filter.Eq(p => p.PlayerId, playerId),
            Builders<Player>.Filter.Gte(p => p.Balance, bet)
        );
        var update = Builders<Player>.Update.Inc(p => p.Balance, -bet);
        var options = new FindOneAndUpdateOptions<Player>
        {
            ReturnDocument = ReturnDocument.After
        };

        return await _players.FindOneAndUpdateAsync(filter, update, options);
    }

    public async Task CreateIndexAsync()
    {
        var indexKeys = Builders<Player>.IndexKeys.Ascending(p => p.PlayerId);
        var indexOptions = new CreateIndexOptions { Unique = true };
        var indexModel = new CreateIndexModel<Player>(indexKeys, indexOptions);
        await _players.Indexes.CreateOneAsync(indexModel);
    }
}
