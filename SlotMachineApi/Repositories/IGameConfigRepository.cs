using SlotMachineApi.Models;

namespace SlotMachineApi.Repositories;

public interface IGameConfigRepository
{
    Task<GameConfig?> GetConfigAsync();
    Task<GameConfig> CreateAsync(GameConfig config);
    Task<GameConfig?> UpdateAsync(int width, int height);
}
