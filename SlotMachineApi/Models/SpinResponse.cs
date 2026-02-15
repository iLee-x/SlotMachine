namespace SlotMachineApi.Models;

public class SpinResponse
{
    public int[][] ResultMatrix { get; set; } = Array.Empty<int[]>();
    public decimal WinAmount { get; set; }
    public decimal Balance { get; set; }
}
