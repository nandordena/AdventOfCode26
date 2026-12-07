namespace AdventOfCode26.Core.Days.Day04;

public sealed record Day04ReprintResult(
    IReadOnlyList<Day04BarcodeResult> Barcodes,
    long TotalInstructions);
