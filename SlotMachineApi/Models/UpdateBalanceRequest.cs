using System.ComponentModel.DataAnnotations;

namespace SlotMachineApi.Models;

public class UpdateBalanceRequest
{
    [Required]
    public string PlayerId { get; set; } = string.Empty;

    [Required]
    public decimal Amount { get; set; }
}
