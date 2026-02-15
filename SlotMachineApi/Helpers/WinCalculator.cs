namespace SlotMachineApi.Helpers;

public static class WinCalculator
{
    public static List<List<(int Col, int Row)>> GenerateWinLines(int width, int height)
    {
        var allLines = new List<List<(int Col, int Row)>>();

        // Generate horizontal lines (one per row)
        for (int row = 0; row < height; row++)
        {
            var line = new List<(int Col, int Row)>();
            for (int col = 0; col < width; col++)
            {
                line.Add((col, row));
            }
            allLines.Add(line);
        }

        // Generate diagonal zig-zag lines (one per starting row)
        for (int startRow = 0; startRow < height; startRow++)
        {
            var line = GenerateDiagonalLine(width, height, startRow);
            allLines.Add(line);
        }

        // Deduplicate win lines
        return DeduplicateLines(allLines);
    }

    private static List<(int Col, int Row)> GenerateDiagonalLine(int width, int height, int startRow)
    {
        var line = new List<(int Col, int Row)>();
        int currentRow = startRow;
        int direction = 1; // 1 = down, -1 = up

        for (int col = 0; col < width; col++)
        {
            line.Add((col, currentRow));

            if (col < width - 1) // Don't calculate next position after last column
            {
                int nextRow = currentRow + direction;

                // If next row would go out of bounds, flip direction then apply
                if (nextRow < 0 || nextRow >= height)
                {
                    direction = -direction;
                    nextRow = currentRow + direction;
                }

                // If still out of bounds (height <= 1), stay at current row
                if (nextRow >= 0 && nextRow < height)
                {
                    currentRow = nextRow;
                }
            }
        }

        return line;
    }

    private static List<List<(int Col, int Row)>> DeduplicateLines(List<List<(int Col, int Row)>> lines)
    {
        var uniqueLines = new List<List<(int Col, int Row)>>();
        var seen = new HashSet<string>();

        foreach (var line in lines)
        {
            var key = string.Join(",", line.Select(p => $"{p.Col}:{p.Row}"));
            if (!seen.Contains(key))
            {
                seen.Add(key);
                uniqueLines.Add(line);
            }
        }

        return uniqueLines;
    }

    public static decimal CalculateLineWin(int[][] matrix, List<(int Col, int Row)> winLine, decimal bet)
    {
        if (winLine.Count == 0)
            return 0;

        // Extract symbols from the win line
        var symbols = winLine.Select(p => matrix[p.Col][p.Row]).ToList();

        return CalculateLineWinFromSymbols(symbols, bet);
    }

    public static decimal CalculateLineWinFromSymbols(List<int> symbols, decimal bet)
    {
        if (symbols.Count == 0)
            return 0;

        int firstSymbol = symbols[0];
        int consecutiveCount = 1;

        // Count consecutive symbols matching the first symbol
        for (int i = 1; i < symbols.Count; i++)
        {
            if (symbols[i] == firstSymbol)
            {
                consecutiveCount++;
            }
            else
            {
                break;
            }
        }

        // Win only if series length > 2 (i.e., 3 or more)
        if (consecutiveCount > 2)
        {
            int sum = firstSymbol * consecutiveCount;
            return sum * bet;
        }

        return 0;
    }

    public static decimal CalculateTotalWin(int[][] matrix, int width, int height, decimal bet)
    {
        var winLines = GenerateWinLines(width, height);
        decimal totalWin = 0;

        foreach (var line in winLines)
        {
            totalWin += CalculateLineWin(matrix, line, bet);
        }

        return totalWin;
    }

    public static int[][] GenerateRandomMatrix(int width, int height, Random? random = null)
    {
        random ??= Random.Shared;
        var matrix = new int[width][];

        for (int col = 0; col < width; col++)
        {
            matrix[col] = new int[height];
            for (int row = 0; row < height; row++)
            {
                matrix[col][row] = random.Next(0, 10); // Random int 0-9
            }
        }

        return matrix;
    }
}
