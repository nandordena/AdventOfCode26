namespace AdventOfCode26.Core.Days.Day04;

public sealed record Day04BarcodeResult(
    string Barcode,
    string Instructions,
    string PrintedBarcode)
{
    public int InstructionCount => Instructions.Length;
}
