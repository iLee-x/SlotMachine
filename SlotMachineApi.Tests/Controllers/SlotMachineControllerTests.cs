using Microsoft.AspNetCore.Mvc;
using Moq;
using SlotMachineApi.Controllers;
using SlotMachineApi.Models;
using SlotMachineApi.Services;
using Xunit;

namespace SlotMachineApi.Tests.Controllers;

public class SlotMachineControllerTests
{
    private readonly Mock<ISlotMachineService> _mockSlotMachineService;
    private readonly Mock<IPlayerService> _mockPlayerService;
    private readonly SlotMachineController _controller;

    public SlotMachineControllerTests()
    {
        _mockSlotMachineService = new Mock<ISlotMachineService>();
        _mockPlayerService = new Mock<IPlayerService>();
        _controller = new SlotMachineController(
            _mockSlotMachineService.Object,
            _mockPlayerService.Object);
    }

    #region Spin Tests

    [Fact]
    public async Task Spin_ZeroBet_ReturnsBadRequest()
    {
        // Arrange
        var request = new SpinRequest { PlayerId = "player1", Bet = 0 };

        // Act
        var result = await _controller.Spin(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Spin_NegativeBet_ReturnsBadRequest()
    {
        // Arrange
        var request = new SpinRequest { PlayerId = "player1", Bet = -10m };

        // Act
        var result = await _controller.Spin(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Spin_InsufficientBalance_ReturnsBadRequest()
    {
        // Arrange
        var request = new SpinRequest { PlayerId = "player1", Bet = 1000m };
        _mockSlotMachineService
            .Setup(s => s.SpinAsync("player1", 1000m))
            .ReturnsAsync((SpinResponse?)null);
        _mockPlayerService
            .Setup(s => s.GetPlayerAsync("player1"))
            .ReturnsAsync(new Player { PlayerId = "player1", Balance = 100m });

        // Act
        var result = await _controller.Spin(request);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains("Insufficient balance", badRequest.Value?.ToString());
    }

    [Fact]
    public async Task Spin_PlayerNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new SpinRequest { PlayerId = "unknown", Bet = 10m };
        _mockSlotMachineService
            .Setup(s => s.SpinAsync("unknown", 10m))
            .ReturnsAsync((SpinResponse?)null);
        _mockPlayerService
            .Setup(s => s.GetPlayerAsync("unknown"))
            .ReturnsAsync((Player?)null);

        // Act
        var result = await _controller.Spin(request);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Contains("unknown", notFound.Value?.ToString());
    }

    [Fact]
    public async Task Spin_ValidRequest_ReturnsOkWithSpinResponse()
    {
        // Arrange
        var request = new SpinRequest { PlayerId = "player1", Bet = 10m };
        var spinResponse = new SpinResponse
        {
            ResultMatrix = new[] { new[] { 3, 2, 1 }, new[] { 3, 3, 2 } },
            WinAmount = 90m,
            Balance = 180m
        };
        _mockSlotMachineService
            .Setup(s => s.SpinAsync("player1", 10m))
            .ReturnsAsync(spinResponse);

        // Act
        var result = await _controller.Spin(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<SpinResponse>(okResult.Value);
        Assert.Equal(90m, response.WinAmount);
        Assert.Equal(180m, response.Balance);
        Assert.NotNull(response.ResultMatrix);
    }

    #endregion

    #region UpdateBalance Tests

    [Fact]
    public async Task UpdateBalance_PlayerNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdateBalanceRequest { PlayerId = "unknown", Amount = 100m };
        _mockPlayerService
            .Setup(s => s.UpdateBalanceAsync("unknown", 100m))
            .ReturnsAsync((Player?)null);

        // Act
        var result = await _controller.UpdateBalance(request);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Contains("unknown", notFound.Value?.ToString());
    }

    [Fact]
    public async Task UpdateBalance_ValidRequest_ReturnsOkWithNewBalance()
    {
        // Arrange
        var request = new UpdateBalanceRequest { PlayerId = "player1", Amount = 100m };
        var player = new Player { PlayerId = "player1", Balance = 200m };
        _mockPlayerService
            .Setup(s => s.UpdateBalanceAsync("player1", 100m))
            .ReturnsAsync(player);

        // Act
        var result = await _controller.UpdateBalance(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<UpdateBalanceResponse>(okResult.Value);
        Assert.Equal(200m, response.Balance);
    }

    [Fact]
    public async Task UpdateBalance_NegativeAmount_ReturnsOkWithReducedBalance()
    {
        // Arrange
        var request = new UpdateBalanceRequest { PlayerId = "player1", Amount = -50m };
        var player = new Player { PlayerId = "player1", Balance = 50m };
        _mockPlayerService
            .Setup(s => s.UpdateBalanceAsync("player1", -50m))
            .ReturnsAsync(player);

        // Act
        var result = await _controller.UpdateBalance(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<UpdateBalanceResponse>(okResult.Value);
        Assert.Equal(50m, response.Balance);
    }

    #endregion

    #region Config Tests

    [Fact]
    public async Task GetConfig_ConfigExists_ReturnsOkWithConfig()
    {
        // Arrange
        var config = new GameConfig { Width = 5, Height = 3 };
        _mockSlotMachineService
            .Setup(s => s.GetConfigAsync())
            .ReturnsAsync(config);

        // Act
        var result = await _controller.GetConfig();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task GetConfig_ConfigNotFound_ReturnsNotFound()
    {
        // Arrange
        _mockSlotMachineService
            .Setup(s => s.GetConfigAsync())
            .ReturnsAsync((GameConfig?)null);

        // Act
        var result = await _controller.GetConfig();

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateConfig_InvalidWidth_ReturnsBadRequest()
    {
        // Arrange
        var request = new GameConfig { Width = 0, Height = 3 };

        // Act
        var result = await _controller.UpdateConfig(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateConfig_InvalidHeight_ReturnsBadRequest()
    {
        // Arrange
        var request = new GameConfig { Width = 5, Height = -1 };

        // Act
        var result = await _controller.UpdateConfig(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateConfig_ConfigNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new GameConfig { Width = 6, Height = 4 };
        _mockSlotMachineService
            .Setup(s => s.UpdateConfigAsync(6, 4))
            .ReturnsAsync((GameConfig?)null);

        // Act
        var result = await _controller.UpdateConfig(request);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateConfig_ValidRequest_ReturnsOkWithUpdatedConfig()
    {
        // Arrange
        var request = new GameConfig { Width = 6, Height = 4 };
        var updatedConfig = new GameConfig { Width = 6, Height = 4 };
        _mockSlotMachineService
            .Setup(s => s.UpdateConfigAsync(6, 4))
            .ReturnsAsync(updatedConfig);

        // Act
        var result = await _controller.UpdateConfig(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    #endregion
}
