namespace AdventOfCode26.Core.Days.Day04;

public sealed class Day04Solver
{
    private const char DefaultColor = 'r';

    public Day04ReprintResult Repair(string puzzleInput)
    {
        ArgumentNullException.ThrowIfNull(puzzleInput);

        var barcodes = new List<Day04BarcodeResult>();
        var totalInstructions = 0L;
        using var reader = new StringReader(puzzleInput);
        string? line;
        var lineNumber = 0;

        while ((line = reader.ReadLine()) is not null)
        {
            lineNumber++;
            var barcode = line.Trim().ToLowerInvariant();
            if (barcode.Length == 0)
            {
                continue;
            }

            for (var index = 0; index < barcode.Length; index++)
            {
                if (!IsColor(barcode[index]) && barcode[index] != '?')
                {
                    throw new FormatException(
                        $"El carácter «{barcode[index]}» de la fila {lineNumber}, columna {index + 1} no es válido. Usa r, o, y, g, b, v o ?.");
                }
            }

            var instructions = FindShortestInstructions(barcode);
            var printedBarcode = new char[barcode.Length];
            for (var index = 0; index < printedBarcode.Length; index++)
            {
                printedBarcode[index] = instructions[index % instructions.Length];
            }

            var barcodeResult = new Day04BarcodeResult(
                barcode,
                instructions,
                new string(printedBarcode));
            barcodes.Add(barcodeResult);
            totalInstructions += barcodeResult.InstructionCount;
        }

        if (barcodes.Count == 0)
        {
            throw new ArgumentException("Pega al menos un código de barras para reparar.", nameof(puzzleInput));
        }

        return new Day04ReprintResult(
            Array.AsReadOnly(barcodes.ToArray()),
            totalInstructions);
    }

    private static string FindShortestInstructions(string barcode)
    {
        for (var period = 1; period <= barcode.Length; period++)
        {
            var pattern = new char[period];
            Array.Fill(pattern, '?');
            var isCompatible = true;

            for (var index = 0; index < barcode.Length; index++)
            {
                var color = barcode[index];
                if (color == '?')
                {
                    continue;
                }

                var patternIndex = index % period;
                if (pattern[patternIndex] == '?')
                {
                    pattern[patternIndex] = color;
                }
                else if (pattern[patternIndex] != color)
                {
                    isCompatible = false;
                    break;
                }
            }

            if (!isCompatible)
            {
                continue;
            }

            for (var index = 0; index < pattern.Length; index++)
            {
                if (pattern[index] == '?')
                {
                    pattern[index] = DefaultColor;
                }
            }

            return new string(pattern);
        }

        throw new InvalidOperationException("No se encontró una secuencia válida para el código de barras.");
    }

    private static bool IsColor(char value) =>
        value is 'r' or 'o' or 'y' or 'g' or 'b' or 'v';
}
