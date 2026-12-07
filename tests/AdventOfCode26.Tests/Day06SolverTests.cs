using AdventOfCode26.Core.Days.Day06;

namespace AdventOfCode26.Tests;

public sealed class Day06SolverTests
{
    private readonly Day06Solver solver = new();

    [Fact]
    public void Analyze_FindsTheLightInTheMiddleOfTheExampleGrid()
    {
        var result = solver.Analyze(
            "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3");

        Assert.Equal(6, result.CenterLightId);
        Assert.Equal(3, result.GridSize);
        Assert.Equal(12, result.ConnectionCount);
        Assert.Equal(9, result.Lights.Count);

        var centerLight = Assert.Single(result.Lights, light => light.Id == 6);
        Assert.Equal((1, 1), (centerLight.Row, centerLight.Column));
    }

    [Fact]
    public void Analyze_SupportsASingleLightGrid()
    {
        var result = solver.Analyze("42-");

        Assert.Equal(42, result.CenterLightId);
        Assert.Equal(1, result.GridSize);
        Assert.Equal(0, result.ConnectionCount);
        Assert.Equal((0, 0), (result.Lights[0].Row, result.Lights[0].Column));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n ")]
    public void Analyze_RejectsInputWithoutConnections(string input)
    {
        Assert.Throws<ArgumentException>(() => solver.Analyze(input));
    }

    [Theory]
    [InlineData("1=2")]
    [InlineData("1-2")]
    [InlineData("1-2,")]
    public void Analyze_RejectsMalformedOrNonSquareConnections(string input)
    {
        Assert.Throws<FormatException>(() => solver.Analyze(input));
    }

    [Fact]
    public void Analyze_RejectsAGridWithoutAUniqueCenter()
    {
        var input = "1-2,3\n2-4\n3-4\n4-";

        var exception = Assert.Throws<FormatException>(() => solver.Analyze(input));

        Assert.Contains("lado impar", exception.Message);
    }
}
