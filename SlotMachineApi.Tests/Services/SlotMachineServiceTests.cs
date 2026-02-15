using Moq;
using SlotMachineApi.Models;
using SlotMachineApi.Repositories;
using SlotMachineApi.Services;
using Xunit;

namespace SlotMachineApi.Tests.Services;

public class SlotMachineServiceTests
{
    private readonly Mock<IPlayerRepository> _mockPlayerRepository;
    private readonly Mock<IGameConfigRepository> _mockGameConfigRepository;
    private readonly SlotMachineService _service;

    public SlotMachineServiceTests()
    {
        _mockPlayerRepository = new Mock<IPlayerRepository>();
        _mockGameConfigRepository = new Mock<IGameConfigRepository>();
        _service = new SlotMachineService(
            _mockPlayerRepository.Object,
            _mockGameConfigRepository.Object);
    }

    [Fact]
    public async Task SpinAsync_InsufficientBalance_ReturnsNull()
    {
        // Arrange
        _mockPlayerRepository
            .Setup(r => r.DeductBetIfSufficientAsync("player1", 100m))
            .ReturnsAsync((Player?)null);

        // Act
        var result = await _service.SpinAsync("player1", 100m);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task SpinAsync_PlayerNotFound_ReturnsNull()
    {
        // Arrange
        _mockPlayerRepository
            .Setup(r => r.DeductBetIfSufficientAsync("unknown", 10m))
            .ReturnsAsync((Player?)null);

        // Act
        var result = await _service.SpinAsync("unknown", 10m);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task SpinAsync_ValidSpin_ReturnsBetDeductedAndMatrixGenerated()
    {
        // Arrange
        var player = new Player { PlayerId = "player1", Balance = 90m }; // After 10m bet deducted
        _mockPlayerRepository
            .Setup(r => r.DeductBetIfSufficientAsync("player1", 10m))
            .ReturnsAsync(player);

        _mockGameConfigRepository
            .Setup(r => r.GetConfigAsync())
            .ReturnsAsync(new GameConfig { Width = 5, Height = 3 });

        _mockPlayerRepository
            .Setup(r => r.UpdateBalanceAsync("player1", It.IsAny<decimal>()))
            .ReturnsAsync((string id, decimal amount) =>
                new Player { PlayerId = id, Balance = 90m + amount });

        // Act
        var result = await _service.SpinAsync("player1", 10m);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.ResultMatrix.Length); // width
        Assert.All(result.ResultMatrix, col => Assert.Equal(3, col.Length)); // height
        Assert.True(result.WinAmount >= 0);
    }

    [Fact]
    public async Task SpinAsync_GameConfigNotFound_ThrowsException()
    {
        // Arrange
        var player = new Player { PlayerId = "player1", Balance = 90m };
        _mockPlayerRepository
            .Setup(r => r.DeductBetIfSufficientAsync("player1", 10m))
            .ReturnsAsync(player);

        _mockGameConfigRepository
            .Setup(r => r.GetConfigAsync())
            .ReturnsAsync((GameConfig?)null);

        // Refund should be called
        _mockPlayerRepository
            .Setup(r => r.UpdateBalanceAsync("player1", 10m))
            .ReturnsAsync(new Player { PlayerId = "player1", Balance = 100m });

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.SpinAsync("player1", 10m));

        // Verify refund was attempted
        _mockPlayerRepository.Verify(r => r.UpdateBalanceAsync("player1", 10m), Times.Once);
    }

    [Fact]
    public async Task SpinAsync_WinAmount_AddedToBalance()
    {
        // Arrange
        var playerAfterBet = new Player { PlayerId = "player1", Balance = 90m };
        var playerAfterWin = new Player { PlayerId = "player1", Balance = 190m };

        _mockPlayerRepository
            .Setup(r => r.DeductBetIfSufficientAsync("player1", 10m))
            .ReturnsAsync(playerAfterBet);

        _mockGameConfigRepository
            .Setup(r => r.GetConfigAsync())
            .ReturnsAsync(new GameConfig { Width = 5, Height = 3 });

        _mockPlayerRepository
            .Setup(r => r.UpdateBalanceAsync("player1", It.Is<decimal>(d => d > 0)))
            .ReturnsAsync(playerAfterWin);

        // Act
        var result = await _service.SpinAsync("player1", 10m);

        // Assert
        Assert.NotNull(result);
        // If there was a win, UpdateBalanceAsync should have been called
        if (result.WinAmount > 0)
        {
            _mockPlayerRepository.Verify(
                r => r.UpdateBalanceAsync("player1", It.Is<decimal>(d => d > 0)),
                Times.Once);
        }
    }

    [Fact]
    public async Task GetConfigAsync_ReturnsConfig()
    {
        // Arrange
        var config = new GameConfig { Width = 5, Height = 3 };
        _mockGameConfigRepository
            .Setup(r => r.GetConfigAsync())
            .ReturnsAsync(config);

        // Act
        var result = await _service.GetConfigAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.Width);
        Assert.Equal(3, result.Height);
    }

    [Fact]
    public async Task UpdateConfigAsync_UpdatesAndReturnsConfig()
    {
        // Arrange
        var updatedConfig = new GameConfig { Width = 6, Height = 4 };
        _mockGameConfigRepository
            .Setup(r => r.UpdateAsync(6, 4))
            .ReturnsAsync(updatedConfig);

        // Act
        var result = await _service.UpdateConfigAsync(6, 4);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(6, result.Width);
        Assert.Equal(4, result.Height);
    }

    [Fact]
    public async Task EnsureConfigExistsAsync_ConfigExists_DoesNotCreate()
    {
        // Arrange
        _mockGameConfigRepository
            .Setup(r => r.GetConfigAsync())
            .ReturnsAsync(new GameConfig { Width = 5, Height = 3 });

        // Act
        await _service.EnsureConfigExistsAsync(5, 3);

        // Assert
        _mockGameConfigRepository.Verify(r => r.CreateAsync(It.IsAny<GameConfig>()), Times.Never);
    }

    [Fact]
    public async Task EnsureConfigExistsAsync_ConfigNotExists_CreatesConfig()
    {
        // Arrange
        _mockGameConfigRepository
            .Setup(r => r.GetConfigAsync())
            .ReturnsAsync((GameConfig?)null);

        _mockGameConfigRepository
            .Setup(r => r.CreateAsync(It.IsAny<GameConfig>()))
            .ReturnsAsync((GameConfig c) => c);

        // Act
        await _service.EnsureConfigExistsAsync(5, 3);

        // Assert
        _mockGameConfigRepository.Verify(
            r => r.CreateAsync(It.Is<GameConfig>(c => c.Width == 5 && c.Height == 3)),
            Times.Once);
    }
}
