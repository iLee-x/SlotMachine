using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SlotMachineApi.Models;
using Xunit;

namespace SlotMachineApi.Tests.Integration;

public class SlotMachineApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public SlotMachineApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    #region Spin Endpoint Tests

    [Fact]
    public async Task Spin_ValidRequest_ReturnsOkWithSpinResponse()
    {
        // Arrange
        var request = new SpinRequest { PlayerId = "player1", Bet = 10m };

        // Act
        var response = await _client.PostAsJsonAsync("/api/slotmachine/spin", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var spinResponse = JsonSerializer.Deserialize<SpinResponse>(content, _jsonOptions);

        Assert.NotNull(spinResponse);
        Assert.NotNull(spinResponse.ResultMatrix);
        Assert.Equal(5, spinResponse.ResultMatrix.Length); // Default width
        Assert.All(spinResponse.ResultMatrix, col => Assert.Equal(3, col.Length)); // Default height
        Assert.True(spinResponse.WinAmount >= 0);
        Assert.True(spinResponse.Balance >= 0);
    }

    [Fact]
    public async Task Spin_ZeroBet_ReturnsBadRequest()
    {
        // Arrange
        var request = new SpinRequest { PlayerId = "player1", Bet = 0 };

        // Act
        var response = await _client.PostAsJsonAsync("/api/slotmachine/spin", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Spin_NegativeBet_ReturnsBadRequest()
    {
        // Arrange
        var request = new SpinRequest { PlayerId = "player1", Bet = -5m };

        // Act
        var response = await _client.PostAsJsonAsync("/api/slotmachine/spin", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Spin_InsufficientBalance_ReturnsBadRequest()
    {
        // Arrange - bet more than initial balance (1000)
        var request = new SpinRequest { PlayerId = "player1", Bet = 10000m };

        // Act
        var response = await _client.PostAsJsonAsync("/api/slotmachine/spin", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Spin_UnknownPlayer_ReturnsNotFound()
    {
        // Arrange
        var request = new SpinRequest { PlayerId = "unknownplayer", Bet = 10m };

        // Act
        var response = await _client.PostAsJsonAsync("/api/slotmachine/spin", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Spin_DeductsBalanceCorrectly()
    {
        // Arrange - First add some balance to ensure we have enough
        var addBalanceRequest = new UpdateBalanceRequest { PlayerId = "player1", Amount = 500m };
        await _client.PostAsJsonAsync("/api/slotmachine/updatebalance", addBalanceRequest);

        // Get initial balance
        var getBalanceResponse = await _client.PostAsJsonAsync("/api/slotmachine/updatebalance",
            new UpdateBalanceRequest { PlayerId = "player1", Amount = 0m });
        var initialBalance = JsonSerializer.Deserialize<UpdateBalanceResponse>(
            await getBalanceResponse.Content.ReadAsStringAsync(), _jsonOptions)?.Balance ?? 0;

        // Act - Spin with bet
        var spinRequest = new SpinRequest { PlayerId = "player1", Bet = 50m };
        var spinResponse = await _client.PostAsJsonAsync("/api/slotmachine/spin", spinRequest);
        var spinResult = JsonSerializer.Deserialize<SpinResponse>(
            await spinResponse.Content.ReadAsStringAsync(), _jsonOptions);

        // Assert - Balance should be (initial - bet + winAmount)
        Assert.NotNull(spinResult);
        var expectedBalance = initialBalance - 50m + spinResult.WinAmount;
        Assert.Equal(expectedBalance, spinResult.Balance);
    }

    #endregion

    #region UpdateBalance Endpoint Tests

    [Fact]
    public async Task UpdateBalance_AddAmount_ReturnsOkWithNewBalance()
    {
        // Arrange
        var request = new UpdateBalanceRequest { PlayerId = "player1", Amount = 100m };

        // Act
        var response = await _client.PostAsJsonAsync("/api/slotmachine/updatebalance", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var balanceResponse = JsonSerializer.Deserialize<UpdateBalanceResponse>(content, _jsonOptions);

        Assert.NotNull(balanceResponse);
        Assert.True(balanceResponse.Balance > 0);
    }

    [Fact]
    public async Task UpdateBalance_SubtractAmount_ReturnsOkWithReducedBalance()
    {
        // Arrange - First add balance
        await _client.PostAsJsonAsync("/api/slotmachine/updatebalance",
            new UpdateBalanceRequest { PlayerId = "player1", Amount = 200m });

        // Get current balance
        var currentResponse = await _client.PostAsJsonAsync("/api/slotmachine/updatebalance",
            new UpdateBalanceRequest { PlayerId = "player1", Amount = 0m });
        var currentBalance = JsonSerializer.Deserialize<UpdateBalanceResponse>(
            await currentResponse.Content.ReadAsStringAsync(), _jsonOptions)?.Balance ?? 0;

        // Act - Subtract amount
        var request = new UpdateBalanceRequest { PlayerId = "player1", Amount = -50m };
        var response = await _client.PostAsJsonAsync("/api/slotmachine/updatebalance", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var balanceResponse = JsonSerializer.Deserialize<UpdateBalanceResponse>(
            await response.Content.ReadAsStringAsync(), _jsonOptions);

        Assert.NotNull(balanceResponse);
        Assert.Equal(currentBalance - 50m, balanceResponse.Balance);
    }

    [Fact]
    public async Task UpdateBalance_UnknownPlayer_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdateBalanceRequest { PlayerId = "nonexistent", Amount = 100m };

        // Act
        var response = await _client.PostAsJsonAsync("/api/slotmachine/updatebalance", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    #region Config Endpoint Tests

    [Fact]
    public async Task GetConfig_ReturnsDefaultConfig()
    {
        // Act
        var response = await _client.GetAsync("/api/slotmachine/config");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var config = JsonSerializer.Deserialize<JsonElement>(content);

        Assert.Equal(5, config.GetProperty("width").GetInt32());
        Assert.Equal(3, config.GetProperty("height").GetInt32());
    }

    [Fact]
    public async Task UpdateConfig_ValidRequest_ReturnsUpdatedConfig()
    {
        // Arrange
        var request = new GameConfig { Width = 7, Height = 4 };

        // Act
        var response = await _client.PutAsJsonAsync("/api/slotmachine/config", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var config = JsonSerializer.Deserialize<JsonElement>(content);

        Assert.Equal(7, config.GetProperty("width").GetInt32());
        Assert.Equal(4, config.GetProperty("height").GetInt32());

        // Restore default config
        await _client.PutAsJsonAsync("/api/slotmachine/config", new GameConfig { Width = 5, Height = 3 });
    }

    [Fact]
    public async Task UpdateConfig_InvalidWidth_ReturnsBadRequest()
    {
        // Arrange
        var request = new GameConfig { Width = 0, Height = 3 };

        // Act
        var response = await _client.PutAsJsonAsync("/api/slotmachine/config", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateConfig_InvalidHeight_ReturnsBadRequest()
    {
        // Arrange
        var request = new GameConfig { Width = 5, Height = -1 };

        // Act
        var response = await _client.PutAsJsonAsync("/api/slotmachine/config", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Spin_AfterConfigChange_UsesNewDimensions()
    {
        // Arrange - Change config to 3x2
        await _client.PutAsJsonAsync("/api/slotmachine/config", new GameConfig { Width = 3, Height = 2 });

        // Act
        var spinRequest = new SpinRequest { PlayerId = "player1", Bet = 1m };
        var response = await _client.PostAsJsonAsync("/api/slotmachine/spin", spinRequest);

        // Assert
        var spinResponse = JsonSerializer.Deserialize<SpinResponse>(
            await response.Content.ReadAsStringAsync(), _jsonOptions);

        Assert.NotNull(spinResponse);
        Assert.Equal(3, spinResponse.ResultMatrix.Length); // New width
        Assert.All(spinResponse.ResultMatrix, col => Assert.Equal(2, col.Length)); // New height

        // Restore default config
        await _client.PutAsJsonAsync("/api/slotmachine/config", new GameConfig { Width = 5, Height = 3 });
    }

    #endregion

    #region Concurrency Tests

    [Fact]
    public async Task Spin_ConcurrentSpins_MaintainsBalanceIntegrity()
    {
        // Arrange - Add significant balance
        await _client.PostAsJsonAsync("/api/slotmachine/updatebalance",
            new UpdateBalanceRequest { PlayerId = "player1", Amount = 10000m });

        // Get initial balance
        var initialResponse = await _client.PostAsJsonAsync("/api/slotmachine/updatebalance",
            new UpdateBalanceRequest { PlayerId = "player1", Amount = 0m });
        var initialBalance = JsonSerializer.Deserialize<UpdateBalanceResponse>(
            await initialResponse.Content.ReadAsStringAsync(), _jsonOptions)?.Balance ?? 0;

        // Act - Fire 10 concurrent spins with bet of 10 each
        var spinTasks = Enumerable.Range(0, 10)
            .Select(_ => _client.PostAsJsonAsync("/api/slotmachine/spin",
                new SpinRequest { PlayerId = "player1", Bet = 10m }))
            .ToList();

        var responses = await Task.WhenAll(spinTasks);

        // Assert - All should succeed or fail gracefully
        var successCount = responses.Count(r => r.StatusCode == HttpStatusCode.OK);
        Assert.True(successCount > 0, "At least some spins should succeed");

        // Calculate total bet and wins
        decimal totalBet = 0;
        decimal totalWin = 0;
        foreach (var response in responses.Where(r => r.StatusCode == HttpStatusCode.OK))
        {
            var spinResult = JsonSerializer.Deserialize<SpinResponse>(
                await response.Content.ReadAsStringAsync(), _jsonOptions);
            if (spinResult != null)
            {
                totalBet += 10m;
                totalWin += spinResult.WinAmount;
            }
        }

        // Get final balance
        var finalResponse = await _client.PostAsJsonAsync("/api/slotmachine/updatebalance",
            new UpdateBalanceRequest { PlayerId = "player1", Amount = 0m });
        var finalBalance = JsonSerializer.Deserialize<UpdateBalanceResponse>(
            await finalResponse.Content.ReadAsStringAsync(), _jsonOptions)?.Balance ?? 0;

        // Final balance should equal initial - totalBet + totalWin
        Assert.Equal(initialBalance - totalBet + totalWin, finalBalance);
    }

    #endregion
}
