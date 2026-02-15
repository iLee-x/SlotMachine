using Moq;
using SlotMachineApi.Models;
using SlotMachineApi.Repositories;
using SlotMachineApi.Services;
using Xunit;

namespace SlotMachineApi.Tests.Services;

public class PlayerServiceTests
{
    private readonly Mock<IPlayerRepository> _mockPlayerRepository;
    private readonly PlayerService _service;

    public PlayerServiceTests()
    {
        _mockPlayerRepository = new Mock<IPlayerRepository>();
        _service = new PlayerService(_mockPlayerRepository.Object);
    }

    [Fact]
    public async Task GetPlayerAsync_ExistingPlayer_ReturnsPlayer()
    {
        // Arrange
        var player = new Player { PlayerId = "player1", Balance = 100m };
        _mockPlayerRepository
            .Setup(r => r.GetByPlayerIdAsync("player1"))
            .ReturnsAsync(player);

        // Act
        var result = await _service.GetPlayerAsync("player1");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("player1", result.PlayerId);
        Assert.Equal(100m, result.Balance);
    }

    [Fact]
    public async Task GetPlayerAsync_NonExistingPlayer_ReturnsNull()
    {
        // Arrange
        _mockPlayerRepository
            .Setup(r => r.GetByPlayerIdAsync("unknown"))
            .ReturnsAsync((Player?)null);

        // Act
        var result = await _service.GetPlayerAsync("unknown");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreatePlayerAsync_CreatesAndReturnsPlayer()
    {
        // Arrange
        _mockPlayerRepository
            .Setup(r => r.CreateAsync(It.IsAny<Player>()))
            .ReturnsAsync((Player p) => p);

        // Act
        var result = await _service.CreatePlayerAsync("newplayer", 500m);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("newplayer", result.PlayerId);
        Assert.Equal(500m, result.Balance);
    }

    [Fact]
    public async Task UpdateBalanceAsync_ExistingPlayer_ReturnsUpdatedPlayer()
    {
        // Arrange
        var updatedPlayer = new Player { PlayerId = "player1", Balance = 200m };
        _mockPlayerRepository
            .Setup(r => r.UpdateBalanceAsync("player1", 100m))
            .ReturnsAsync(updatedPlayer);

        // Act
        var result = await _service.UpdateBalanceAsync("player1", 100m);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200m, result.Balance);
    }

    [Fact]
    public async Task UpdateBalanceAsync_NonExistingPlayer_ReturnsNull()
    {
        // Arrange
        _mockPlayerRepository
            .Setup(r => r.UpdateBalanceAsync("unknown", 100m))
            .ReturnsAsync((Player?)null);

        // Act
        var result = await _service.UpdateBalanceAsync("unknown", 100m);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateBalanceAsync_NegativeAmount_DeductsBalance()
    {
        // Arrange
        var updatedPlayer = new Player { PlayerId = "player1", Balance = 50m };
        _mockPlayerRepository
            .Setup(r => r.UpdateBalanceAsync("player1", -50m))
            .ReturnsAsync(updatedPlayer);

        // Act
        var result = await _service.UpdateBalanceAsync("player1", -50m);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(50m, result.Balance);
    }

    [Fact]
    public async Task EnsurePlayerExistsAsync_PlayerExists_DoesNotCreate()
    {
        // Arrange
        _mockPlayerRepository
            .Setup(r => r.GetByPlayerIdAsync("player1"))
            .ReturnsAsync(new Player { PlayerId = "player1", Balance = 100m });

        // Act
        await _service.EnsurePlayerExistsAsync("player1", 1000m);

        // Assert
        _mockPlayerRepository.Verify(r => r.CreateAsync(It.IsAny<Player>()), Times.Never);
    }

    [Fact]
    public async Task EnsurePlayerExistsAsync_PlayerNotExists_CreatesPlayer()
    {
        // Arrange
        _mockPlayerRepository
            .Setup(r => r.GetByPlayerIdAsync("newplayer"))
            .ReturnsAsync((Player?)null);

        _mockPlayerRepository
            .Setup(r => r.CreateAsync(It.IsAny<Player>()))
            .ReturnsAsync((Player p) => p);

        // Act
        await _service.EnsurePlayerExistsAsync("newplayer", 1000m);

        // Assert
        _mockPlayerRepository.Verify(
            r => r.CreateAsync(It.Is<Player>(p =>
                p.PlayerId == "newplayer" && p.Balance == 1000m)),
            Times.Once);
    }
}
