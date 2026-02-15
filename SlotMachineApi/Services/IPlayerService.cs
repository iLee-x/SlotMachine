using SlotMachineApi.Models;

namespace SlotMachineApi.Services;

public interface IPlayerService
{
    Task<Player?> GetPlayerAsync(string playerId);
    Task<Player> CreatePlayerAsync(string playerId, decimal initialBalance);
    Task<Player?> UpdateBalanceAsync(string playerId, decimal amount);
    Task EnsurePlayerExistsAsync(string playerId, decimal defaultBalance);
}
