using AdventOfCode26.Core.Days.Day03;

namespace AdventOfCode26.Tests;

public sealed class Day03SolverTests
{
    private readonly Day03Solver solver = new();

    [Fact]
    public void Analyze_CountsAllSquaresFormedByTreeCorners()
    {
        var result = solver.Analyze("###\n###\n###");

        Assert.Equal(3, result.Width);
        Assert.Equal(3, result.Height);
        Assert.Equal(9, result.TreeCount);
        Assert.Equal(5, result.SquareCount);
    }

    [Fact]
    public void Analyze_CountsLargerSquaresUsingTheMatchingDiagonalCorner()
    {
        var result = solver.Analyze("#.#\n...\n#.#");

        Assert.Equal(1, result.SquareCount);
    }

    [Fact]
    public void Analyze_RejectsMarkdownCodeFences()
    {
        var exception = Assert.Throws<FormatException>(
            () => solver.Analyze("```\n#.#\n...\n#.#\n```"));

        Assert.Contains("no es válido", exception.Message);
    }

    [Fact]
    public void Analyze_DoesNotCountWhenAnyRequiredCornerIsMissing()
    {
        var result = solver.Analyze("#.\n.#");

        Assert.Equal(0, result.SquareCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n ")]
    public void Analyze_RejectsAnEmptyMap(string input)
    {
        Assert.Throws<ArgumentException>(() => solver.Analyze(input));
    }

    [Fact]
    public void Analyze_RejectsRowsWithDifferentWidths()
    {
        var exception = Assert.Throws<FormatException>(() => solver.Analyze("#.\n###"));

        Assert.Contains("rectangular", exception.Message);
    }

    [Fact]
    public void Analyze_RejectsCharactersOtherThanTreesAndGround()
    {
        var exception = Assert.Throws<FormatException>(() => solver.Analyze("#x"));

        Assert.Contains("fila 1, columna 2", exception.Message);
    }
}
