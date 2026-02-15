using Microsoft.AspNetCore.Mvc;
using SlotMachineApi.Models;
using SlotMachineApi.Services;

namespace SlotMachineApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SlotMachineController : ControllerBase
{
    private readonly ISlotMachineService _slotMachineService;
    private readonly IPlayerService _playerService;

    public SlotMachineController(
        ISlotMachineService slotMachineService,
        IPlayerService playerService)
    {
        _slotMachineService = slotMachineService;
        _playerService = playerService;
    }

    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new { message = "pong", timestamp = DateTime.UtcNow });
    }

    [HttpPost("spin")]
    public async Task<IActionResult> Spin([FromBody] SpinRequest request)
    {
        if (request.Bet <= 0)
        {
            return BadRequest("Bet must be greater than 0");
        }

        var result = await _slotMachineService.SpinAsync(request.PlayerId, request.Bet);
        if (result == null)
        {
            // Check if player exists to return appropriate error
            var player = await _playerService.GetPlayerAsync(request.PlayerId);
            if (player == null)
            {
                return NotFound($"Player '{request.PlayerId}' not found");
            }
            return BadRequest("Insufficient balance");
        }

        return Ok(result);
    }

    [HttpPost("updatebalance")]
    public async Task<IActionResult> UpdateBalance([FromBody] UpdateBalanceRequest request)
    {
        var player = await _playerService.UpdateBalanceAsync(request.PlayerId, request.Amount);
        if (player == null)
        {
            return NotFound($"Player '{request.PlayerId}' not found");
        }

        return Ok(new UpdateBalanceResponse { Balance = player.Balance });
    }

    [HttpPost("createplayer")]
    public async Task<IActionResult> CreatePlayer([FromBody] UpdateBalanceRequest request)
    {
        try
        {
            var existingPlayer = await _playerService.GetPlayerAsync(request.PlayerId);
            if (existingPlayer != null)
            {
                return Ok(new { message = "Player already exists", balance = existingPlayer.Balance });
            }

            var player = await _playerService.CreatePlayerAsync(request.PlayerId, request.Amount);
            return Ok(new { message = "Player created", balance = player.Balance });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, details = ex.ToString() });
        }
    }

    [HttpGet("player/{playerId}")]
    public async Task<IActionResult> GetPlayer(string playerId)
    {
        var player = await _playerService.GetPlayerAsync(playerId);
        if (player == null)
        {
            return NotFound($"Player '{playerId}' not found");
        }
        return Ok(new { playerId = player.PlayerId, balance = player.Balance });
    }

    [HttpGet("config")]
    public async Task<IActionResult> GetConfig()
    {
        var config = await _slotMachineService.GetConfigAsync();
        if (config == null)
        {
            return NotFound("Game configuration not found");
        }

        return Ok(new { config.Width, config.Height });
    }

    [HttpPut("config")]
    public async Task<IActionResult> UpdateConfig([FromBody] GameConfig request)
    {
        if (request.Width <= 0 || request.Height <= 0)
        {
            return BadRequest("Width and height must be greater than 0");
        }

        var config = await _slotMachineService.UpdateConfigAsync(request.Width, request.Height);
        if (config == null)
        {
            return NotFound("Game configuration not found");
        }

        return Ok(new { config.Width, config.Height });
    }
}
