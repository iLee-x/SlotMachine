using SlotMachineApi.Models;
using SlotMachineApi.Repositories;

namespace SlotMachineApi.Services;

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _playerRepository;

    public PlayerService(IPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    public async Task<Player?> GetPlayerAsync(string playerId)
    {
        return await _playerRepository.GetByPlayerIdAsync(playerId);
    }

    public async Task<Player> CreatePlayerAsync(string playerId, decimal initialBalance)
    {
        var player = new Player
        {
            PlayerId = playerId,
            Balance = initialBalance
        };
        return await _playerRepository.CreateAsync(player);
    }

    public async Task<Player?> UpdateBalanceAsync(string playerId, decimal amount)
    {
        return await _playerRepository.UpdateBalanceAsync(playerId, amount);
    }

    public async Task EnsurePlayerExistsAsync(string playerId, decimal defaultBalance)
    {
        var existingPlayer = await _playerRepository.GetByPlayerIdAsync(playerId);
        if (existingPlayer == null)
        {
            await CreatePlayerAsync(playerId, defaultBalance);
        }
    }
}
