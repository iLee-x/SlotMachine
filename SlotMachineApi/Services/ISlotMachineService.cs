using SlotMachineApi.Models;

namespace SlotMachineApi.Services;

public interface ISlotMachineService
{
    Task<SpinResponse?> SpinAsync(string playerId, decimal bet);
    Task<GameConfig?> GetConfigAsync();
    Task<GameConfig?> UpdateConfigAsync(int width, int height);
    Task EnsureConfigExistsAsync(int defaultWidth, int defaultHeight);
}
