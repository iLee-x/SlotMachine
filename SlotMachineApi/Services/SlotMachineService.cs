using SlotMachineApi.Helpers;
using SlotMachineApi.Models;
using SlotMachineApi.Repositories;

namespace SlotMachineApi.Services;

public class SlotMachineService : ISlotMachineService
{
    private readonly IPlayerRepository _playerRepository;
    private readonly IGameConfigRepository _gameConfigRepository;

    public SlotMachineService(
        IPlayerRepository playerRepository,
        IGameConfigRepository gameConfigRepository)
    {
        _playerRepository = playerRepository;
        _gameConfigRepository = gameConfigRepository;
    }

    public async Task<SpinResponse?> SpinAsync(string playerId, decimal bet)
    {
        // Atomically deduct bet if player has sufficient balance
        var player = await _playerRepository.DeductBetIfSufficientAsync(playerId, bet);
        if (player == null)
        {
            // Either player doesn't exist or insufficient balance
            return null;
        }

        // Get game config from DB (not cached)
        var config = await _gameConfigRepository.GetConfigAsync();
        if (config == null)
        {
            // Refund the bet if config is missing
            await _playerRepository.UpdateBalanceAsync(playerId, bet);
            throw new InvalidOperationException("Game configuration not found");
        }

        // Generate random matrix
        var matrix = WinCalculator.GenerateRandomMatrix(config.Width, config.Height);

        // Calculate total win
        var winAmount = WinCalculator.CalculateTotalWin(matrix, config.Width, config.Height, bet);

        // Add winnings to balance atomically
        if (winAmount > 0)
        {
            player = await _playerRepository.UpdateBalanceAsync(playerId, winAmount);
        }

        return new SpinResponse
        {
            ResultMatrix = matrix,
            WinAmount = winAmount,
            Balance = player?.Balance ?? 0
        };
    }

    public async Task<GameConfig?> GetConfigAsync()
    {
        return await _gameConfigRepository.GetConfigAsync();
    }

    public async Task<GameConfig?> UpdateConfigAsync(int width, int height)
    {
        return await _gameConfigRepository.UpdateAsync(width, height);
    }

    public async Task EnsureConfigExistsAsync(int defaultWidth, int defaultHeight)
    {
        var existingConfig = await _gameConfigRepository.GetConfigAsync();
        if (existingConfig == null)
        {
            var config = new GameConfig
            {
                Width = defaultWidth,
                Height = defaultHeight
            };
            await _gameConfigRepository.CreateAsync(config);
        }
    }
}
