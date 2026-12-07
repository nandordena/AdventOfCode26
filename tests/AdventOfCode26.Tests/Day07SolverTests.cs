using AdventOfCode26.Core.Days.Day07;

namespace AdventOfCode26.Tests;

public sealed class Day07SolverTests
{
    private readonly Day07Solver solver = new();

    [Fact]
    public void LocateShovel_FollowsOffsetsAndMidpointsThroughUnrelatedInstructions()
    {
        var result = solver.LocateShovel(
            "A is at 10606,13707\n" +
            "B is +17,-161 from A\n" +
            "C is -91,+60 from D\n" +
            "E is at 10379,13888\n" +
            "G is +0,-0 from H\n" +
            "SHOVEL is between F and C\n" +
            "F is at 9960,13817\n" +
            "D is between E and B");

        Assert.Equal("SHOVEL", result.LocationName);
        Assert.Equal("10185,13797", result.Coordinates.ToString());
        Assert.Equal(7, result.ResolvedLocationCount);
        Assert.Equal(8, result.InstructionCount);
    }

    [Fact]
    public void LocateShovel_DerivesMissingLocationsInReverse()
    {
        var result = solver.LocateShovel(
            "M is at 10,10\n" +
            "A is at 4,8\n" +
            "M is between SHOVEL and A\n" +
            "B is at 17,14\n" +
            "B is +1,+2 from SHOVEL");

        Assert.Equal("16,12", result.Coordinates.ToString());
    }

    [Fact]
    public void LocateShovel_PreservesExactFractionalMidpoints()
    {
        var result = solver.LocateShovel(
            "A is at 0,0\n" +
            "B is at 1,1\n" +
            "SHOVEL is between A and B");

        Assert.Equal("1/2,1/2", result.Coordinates.ToString());
    }

    [Fact]
    public void LocateX_UsesTheSameInstructionsAndIgnoresUnrelatedLocations()
    {
        var result = solver.LocateX(
            "A is at 2,4\n" +
            "B is +4,+6 from A\n" +
            "X is between A and B\n" +
            "SHOVEL is at 0,0\n" +
            "UNRELATED is +1,+1 from UNKNOWN");

        Assert.Equal("X", result.LocationName);
        Assert.Equal("4,7", result.Coordinates.ToString());
    }

    [Fact]
    public void LocateX_SolvesCoupledMidpointsThatCannotBeResolvedOneInstructionAtATime()
    {
        var result = solver.LocateX(
            "A is at 6,8\n" +
            "B is between A and C\n" +
            "C is between B and D\n" +
            "D is between A and B\n" +
            "X is between B and C");

        Assert.Equal("6,8", result.Coordinates.ToString());
    }

    [Fact]
    public void LocateX_ReportsWhenTheTargetCannotBeResolved()
    {
        var exception = Assert.Throws<FormatException>(() => solver.LocateX("SHOVEL is at 1,2"));

        Assert.Contains("ubicación de X", exception.Message);
    }

    [Fact]
    public void LocateShovel_RejectsConflictingCoordinates()
    {
        var input = "A is at 0,0\nSHOVEL is +1,+1 from A\nSHOVEL is at 4,4";

        Assert.Throws<FormatException>(() => solver.LocateShovel(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n ")]
    public void LocateShovel_RejectsInputWithoutInstructions(string input)
    {
        Assert.Throws<ArgumentException>(() => solver.LocateShovel(input));
    }

    [Theory]
    [InlineData("a is at 1,2")]
    [InlineData("SHOVEL is around A")]
    public void LocateShovel_RejectsMalformedInstructions(string input)
    {
        Assert.Throws<FormatException>(() => solver.LocateShovel(input));
    }

    [Fact]
    public void LocateShovel_ReportsWhenTheTargetCannotBeResolved()
    {
        var exception = Assert.Throws<FormatException>(() => solver.LocateShovel("A is at 1,2"));

        Assert.Contains("No se pudo determinar", exception.Message);
    }
}
