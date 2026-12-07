namespace AdventOfCode26.Core.Days.Day03;

public sealed class Day03Solver
{
    public Day03AnalysisResult Analyze(string puzzleInput)
    {
        ArgumentNullException.ThrowIfNull(puzzleInput);
        if (string.IsNullOrWhiteSpace(puzzleInput))
        {
            throw new ArgumentException("Pega un mapa de árboles para analizar.", nameof(puzzleInput));
        }

        var mapRows = new List<string>();
        var treeCount = 0;
        using var reader = new StringReader(puzzleInput);
        string? row;
        while ((row = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(row))
            {
                throw new FormatException($"La fila {mapRows.Count + 1} está vacía.");
            }

            if (mapRows.Count > 0 && row.Length != mapRows[0].Length)
            {
                throw new FormatException(
                    $"El mapa debe ser rectangular. La fila {mapRows.Count + 1} tiene {row.Length} caracteres; se esperaban {mapRows[0].Length}.");
            }

            for (var x = 0; x < row.Length; x++)
            {
                if (row[x] is not ('#' or '.'))
                {
                    throw new FormatException(
                        $"El carácter «{row[x]}» de la fila {mapRows.Count + 1}, columna {x + 1} no es válido. Usa # para árbol y . para suelo.");
                }

                if (row[x] == '#')
                {
                    treeCount++;
                }
            }

            mapRows.Add(row);
        }

        if (mapRows.Count == 0)
        {
            throw new ArgumentException("Pega un mapa de árboles para analizar.", nameof(puzzleInput));
        }

        var map = mapRows.ToArray();
        var width = map[0].Length;
        var height = map.Length;
        var squareCount = 0L;

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (map[y][x] != '#')
                {
                    continue;
                }

                var largestSquareSize = Math.Min(width - x, height - y) - 1;
                for (var size = 1; size <= largestSquareSize; size++)
                {
                    if (map[y][x + size] == '#' &&
                        map[y + size][x] == '#' &&
                        map[y + size][x + size] == '#')
                    {
                        squareCount++;
                    }
                }
            }
        }

        return new Day03AnalysisResult(
            Array.AsReadOnly(map),
            treeCount,
            squareCount);
    }
}
