using System.ComponentModel.DataAnnotations;

namespace SlotMachineApi.Models;

public class SpinRequest
{
    [Required]
    public string PlayerId { get; set; } = string.Empty;

    [Required]
    public decimal Bet { get; set; }
}
