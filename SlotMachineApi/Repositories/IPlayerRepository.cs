using SlotMachineApi.Models;

namespace SlotMachineApi.Repositories;

public interface IPlayerRepository
{
    Task<Player?> GetByPlayerIdAsync(string playerId);
    Task<Player> CreateAsync(Player player);
    Task<Player?> UpdateBalanceAsync(string playerId, decimal amount);
    Task<Player?> DeductBetIfSufficientAsync(string playerId, decimal bet);
    Task CreateIndexAsync();
}
