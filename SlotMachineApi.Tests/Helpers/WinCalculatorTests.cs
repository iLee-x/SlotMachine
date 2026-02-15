using SlotMachineApi.Helpers;
using Xunit;

namespace SlotMachineApi.Tests.Helpers;

public class WinCalculatorTests
{
    #region Line Win Calculation Tests

    [Fact]
    public void CalculateLineWinFromSymbols_ThreeConsecutive3s_Returns9TimesBet()
    {
        // [3,3,3,4,5] → 3 consecutive 3s → sum = 9 → win = 9 × bet
        var symbols = new List<int> { 3, 3, 3, 4, 5 };
        decimal bet = 10m;

        var result = WinCalculator.CalculateLineWinFromSymbols(symbols, bet);

        Assert.Equal(90m, result); // 9 × 10
    }

    [Fact]
    public void CalculateLineWinFromSymbols_OnlyOneMatch_Returns0()
    {
        // [2,3,2] → only 1 consecutive 2 from start → win = 0
        var symbols = new List<int> { 2, 3, 2 };
        decimal bet = 10m;

        var result = WinCalculator.CalculateLineWinFromSymbols(symbols, bet);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateLineWinFromSymbols_ThreeConsecutive7s_Returns21TimesBet()
    {
        // [7,7,7,3,7,7,3] → 3 consecutive 7s from start → sum = 21 → win = 21 × bet
        var symbols = new List<int> { 7, 7, 7, 3, 7, 7, 3 };
        decimal bet = 10m;

        var result = WinCalculator.CalculateLineWinFromSymbols(symbols, bet);

        Assert.Equal(210m, result); // 21 × 10
    }

    [Fact]
    public void CalculateLineWinFromSymbols_FourConsecutive5s_Returns20TimesBet()
    {
        // [5,5,5,5] → 4 consecutive 5s → sum = 20 → win = 20 × bet
        var symbols = new List<int> { 5, 5, 5, 5 };
        decimal bet = 10m;

        var result = WinCalculator.CalculateLineWinFromSymbols(symbols, bet);

        Assert.Equal(200m, result); // 20 × 10
    }

    [Fact]
    public void CalculateLineWinFromSymbols_FiveConsecutive5s_Returns25TimesBet()
    {
        // [5,5,5,5,5] → 5 consecutive 5s → sum = 25 → win = 25 × bet
        var symbols = new List<int> { 5, 5, 5, 5, 5 };
        decimal bet = 10m;

        var result = WinCalculator.CalculateLineWinFromSymbols(symbols, bet);

        Assert.Equal(250m, result); // 25 × 10
    }

    [Fact]
    public void CalculateLineWinFromSymbols_NoConsecutiveFromStart_Returns0()
    {
        // [1,2,3,4,5] → 0 consecutive from start (first is unique) → win = 0
        var symbols = new List<int> { 1, 2, 3, 4, 5 };
        decimal bet = 10m;

        var result = WinCalculator.CalculateLineWinFromSymbols(symbols, bet);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateLineWinFromSymbols_AllSameSymbol_ReturnsCorrectWin()
    {
        // [4,4,4,4,4] → 5 consecutive 4s → sum = 20 → win = 20 × bet
        var symbols = new List<int> { 4, 4, 4, 4, 4 };
        decimal bet = 10m;

        var result = WinCalculator.CalculateLineWinFromSymbols(symbols, bet);

        Assert.Equal(200m, result); // 20 × 10
    }

    [Fact]
    public void CalculateLineWinFromSymbols_TwoConsecutiveOnly_Returns0()
    {
        // [6,6,3,4,5] → 2 consecutive 6s → series length must be > 2 → win = 0
        var symbols = new List<int> { 6, 6, 3, 4, 5 };
        decimal bet = 10m;

        var result = WinCalculator.CalculateLineWinFromSymbols(symbols, bet);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateLineWinFromSymbols_EmptySymbols_Returns0()
    {
        var symbols = new List<int>();
        decimal bet = 10m;

        var result = WinCalculator.CalculateLineWinFromSymbols(symbols, bet);

        Assert.Equal(0m, result);
    }

    #endregion

    #region Win Line Generation Tests

    [Fact]
    public void GenerateWinLines_5x3Matrix_Returns6UniqueLines()
    {
        // For 5x3: 3 horizontal lines + 3 diagonal lines = 6 lines
        var lines = WinCalculator.GenerateWinLines(5, 3);

        Assert.Equal(6, lines.Count);
    }

    [Fact]
    public void GenerateWinLines_5x3Matrix_HorizontalLinesCorrect()
    {
        var lines = WinCalculator.GenerateWinLines(5, 3);

        // Row 0 horizontal line
        var row0Line = lines.FirstOrDefault(l =>
            l.All(p => p.Row == 0) && l.Count == 5);
        Assert.NotNull(row0Line);
        Assert.Equal(new List<(int, int)> { (0, 0), (1, 0), (2, 0), (3, 0), (4, 0) }, row0Line);

        // Row 1 horizontal line
        var row1Line = lines.FirstOrDefault(l =>
            l.All(p => p.Row == 1) && l.Count == 5);
        Assert.NotNull(row1Line);

        // Row 2 horizontal line
        var row2Line = lines.FirstOrDefault(l =>
            l.All(p => p.Row == 2) && l.Count == 5);
        Assert.NotNull(row2Line);
    }

    [Fact]
    public void GenerateWinLines_5x3Matrix_DiagonalLine0Correct()
    {
        // Start row 0, down: (0,0) → (1,1) → (2,2) → (3,1) → (4,0)
        var lines = WinCalculator.GenerateWinLines(5, 3);
        var expected = new List<(int Col, int Row)> { (0, 0), (1, 1), (2, 2), (3, 1), (4, 0) };

        Assert.Contains(expected, lines);
    }

    [Fact]
    public void GenerateWinLines_5x3Matrix_DiagonalLine1Correct()
    {
        // Start row 1, down: (0,1) → (1,2) → (2,1) → (3,0) → (4,1)
        var lines = WinCalculator.GenerateWinLines(5, 3);
        var expected = new List<(int Col, int Row)> { (0, 1), (1, 2), (2, 1), (3, 0), (4, 1) };

        Assert.Contains(expected, lines);
    }

    [Fact]
    public void GenerateWinLines_5x3Matrix_DiagonalLine2Correct()
    {
        // Start row 2, down: (0,2) → (1,1) → (2,0) → (3,1) → (4,2)
        var lines = WinCalculator.GenerateWinLines(5, 3);
        var expected = new List<(int Col, int Row)> { (0, 2), (1, 1), (2, 0), (3, 1), (4, 2) };

        Assert.Contains(expected, lines);
    }

    [Fact]
    public void GenerateWinLines_Height1_DeduplicatesHorizontalAndDiagonal()
    {
        // When height=1, diagonal and horizontal are the same
        var lines = WinCalculator.GenerateWinLines(5, 1);

        // Should only have 1 line after deduplication
        Assert.Single(lines);
        Assert.Equal(new List<(int, int)> { (0, 0), (1, 0), (2, 0), (3, 0), (4, 0) }, lines[0]);
    }

    [Fact]
    public void GenerateWinLines_Height2_ProducesCorrectZigZag()
    {
        // For height=2, the zig-zag bounces every step
        var lines = WinCalculator.GenerateWinLines(3, 2);

        // 2 horizontal lines + 2 diagonal lines (may deduplicate)
        Assert.True(lines.Count >= 2 && lines.Count <= 4);

        // Check diagonal from row 0: (0,0) → (1,1) → (2,0)
        var diag0 = new List<(int Col, int Row)> { (0, 0), (1, 1), (2, 0) };
        Assert.Contains(diag0, lines);

        // Check diagonal from row 1: (0,1) → (1,0) → (2,1)
        var diag1 = new List<(int Col, int Row)> { (0, 1), (1, 0), (2, 1) };
        Assert.Contains(diag1, lines);
    }

    #endregion

    #region Total Win Calculation Tests

    [Fact]
    public void CalculateTotalWin_DocumentExample_Returns27TimesBet()
    {
        // The example from the document:
        // Row 0: 3 3 3 4 5
        // Row 1: 2 3 2 3 3
        // Row 2: 1 2 3 3 3
        // resultMatrix[col][row]
        var matrix = new int[][]
        {
            new[] { 3, 2, 1 }, // col 0
            new[] { 3, 3, 2 }, // col 1
            new[] { 3, 2, 3 }, // col 2
            new[] { 4, 3, 3 }, // col 3
            new[] { 5, 3, 3 }  // col 4
        };
        decimal bet = 10m;

        var result = WinCalculator.CalculateTotalWin(matrix, 5, 3, bet);

        // Horizontal row 0: [3,3,3,4,5] → 9 × bet
        // Diagonal start 0: [3,3,3,3,5] → 12 × bet
        // Diagonal start 1: [2,2,2,4,3] → 6 × bet
        // Total = (9 + 12 + 6) × bet = 27 × bet
        Assert.Equal(270m, result); // 27 × 10
    }

    [Fact]
    public void CalculateTotalWin_NoWins_Returns0()
    {
        // No winning lines
        var matrix = new int[][]
        {
            new[] { 1, 2, 3 }, // col 0
            new[] { 4, 5, 6 }, // col 1
            new[] { 7, 8, 9 }, // col 2
            new[] { 1, 2, 3 }, // col 3
            new[] { 4, 5, 6 }  // col 4
        };
        decimal bet = 10m;

        var result = WinCalculator.CalculateTotalWin(matrix, 5, 3, bet);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateTotalWin_AllSameSymbol_ReturnsAllLinesWin()
    {
        // All 5s - every line wins
        var matrix = new int[][]
        {
            new[] { 5, 5, 5 }, // col 0
            new[] { 5, 5, 5 }, // col 1
            new[] { 5, 5, 5 }, // col 2
            new[] { 5, 5, 5 }, // col 3
            new[] { 5, 5, 5 }  // col 4
        };
        decimal bet = 10m;

        var result = WinCalculator.CalculateTotalWin(matrix, 5, 3, bet);

        // 6 lines, each with 5 consecutive 5s = 25 per line
        // Total = 6 × 25 × bet = 150 × bet
        Assert.Equal(1500m, result); // 150 × 10
    }

    #endregion

    #region Random Matrix Generation Tests

    [Fact]
    public void GenerateRandomMatrix_CorrectDimensions()
    {
        var matrix = WinCalculator.GenerateRandomMatrix(5, 3);

        Assert.Equal(5, matrix.Length); // width
        foreach (var col in matrix)
        {
            Assert.Equal(3, col.Length); // height
        }
    }

    [Fact]
    public void GenerateRandomMatrix_ValuesInRange()
    {
        var matrix = WinCalculator.GenerateRandomMatrix(5, 3);

        foreach (var col in matrix)
        {
            foreach (var value in col)
            {
                Assert.InRange(value, 0, 9);
            }
        }
    }

    [Fact]
    public void GenerateRandomMatrix_DifferentSeedsProduceDifferentResults()
    {
        var random1 = new Random(12345);
        var random2 = new Random(67890);

        var matrix1 = WinCalculator.GenerateRandomMatrix(5, 3, random1);
        var matrix2 = WinCalculator.GenerateRandomMatrix(5, 3, random2);

        // At least one value should be different
        bool hasDifference = false;
        for (int col = 0; col < 5 && !hasDifference; col++)
        {
            for (int row = 0; row < 3 && !hasDifference; row++)
            {
                if (matrix1[col][row] != matrix2[col][row])
                {
                    hasDifference = true;
                }
            }
        }

        Assert.True(hasDifference);
    }

    #endregion
}
