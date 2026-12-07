using AdventOfCode26.Core.Days.Day04;

namespace AdventOfCode26.Tests;

public sealed class Day04SolverTests
{
    private readonly Day04Solver solver = new();

    [Fact]
    public void Repair_CalculatesTheExampleTotalAndReprintsEveryBarcode()
    {
        var result = solver.Repair(
            "rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???");

        Assert.Equal(16L, result.TotalInstructions);
        Assert.Equal(
            new[] { "rgb", "vr", "oryvr", "rvbg", "b", "r" },
            result.Barcodes.Select(barcode => barcode.Instructions));
        Assert.Equal(
            new[] { "rgbrgbrgbr", "vrv", "oryvrory", "rvbgrvbg", "bbbbbbbb", "rrr" },
            result.Barcodes.Select(barcode => barcode.PrintedBarcode));
    }

    [Fact]
    public void Repair_UsesOneInstructionForAnEntirelyIllegibleBarcode()
    {
        var result = solver.Repair("???");

        Assert.Equal(1L, result.TotalInstructions);
        Assert.Equal("r", result.Barcodes[0].Instructions);
        Assert.Equal("rrr", result.Barcodes[0].PrintedBarcode);
    }

    [Fact]
    public void Repair_IgnoresBlankLinesAndAcceptsUppercaseColors()
    {
        var result = solver.Repair("\nRGB\n\n");

        Assert.Equal(3L, result.TotalInstructions);
        Assert.Equal("rgb", result.Barcodes[0].Barcode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n ")]
    public void Repair_RejectsInputWithoutBarcodes(string input)
    {
        Assert.Throws<ArgumentException>(() => solver.Repair(input));
    }

    [Fact]
    public void Repair_RejectsCharactersOutsideTheBarcodeAlphabet()
    {
        var exception = Assert.Throws<FormatException>(() => solver.Repair("r?x"));

        Assert.Contains("fila 1, columna 3", exception.Message);
    }
}
