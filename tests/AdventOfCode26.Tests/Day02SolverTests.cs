using AdventOfCode26.Core.Days.Day02;

namespace AdventOfCode26.Tests;

public sealed class Day02SolverTests
{
    private readonly Day02Solver solver = new();

    [Fact]
    public void ExecuteProgram_MovesOneStepFromRedToOrange()
    {
        var result = solver.ExecuteProgram("o");

        Assert.Equal(1, result.TotalMoves);
        Assert.Equal('o', result.FinalWaypoint.Code);
        Assert.Equal("Naranja", result.FinalWaypoint.Name);
    }

    [Fact]
    public void ExecuteProgram_MovesSixStepsToTheNextRedWaypoint()
    {
        var result = solver.ExecuteProgram("r");

        Assert.Equal(6, result.TotalMoves);
        Assert.Equal('r', result.FinalWaypoint.Code);
    }

    [Fact]
    public void ExecuteProgram_ContinuesFromTheLastReachedWaypoint()
    {
        var result = solver.ExecuteProgram("or");

        Assert.Equal(6, result.TotalMoves);
        Assert.Equal('r', result.FinalWaypoint.Code);
    }

    [Fact]
    public void ExecuteProgram_ProvidesEachCommandDistanceAndRunningMoveCount()
    {
        var result = solver.ExecuteProgram("or");

        Assert.Collection(
            result.Steps,
            first =>
            {
                Assert.Equal('o', first.Instruction);
                Assert.Equal(1, first.Distance);
                Assert.Equal(1, first.MovesAfterInstruction);
            },
            second =>
            {
                Assert.Equal('r', second.Instruction);
                Assert.Equal(5, second.Distance);
                Assert.Equal(6, second.MovesAfterInstruction);
            });
    }

    [Fact]
    public void ExecuteProgram_VisitsTheNextWaypointWhenInstructionMatchesCurrentColor()
    {
        var result = solver.ExecuteProgram("oo");

        Assert.Equal(7, result.TotalMoves);
        Assert.Equal('o', result.FinalWaypoint.Code);
    }

    [Fact]
    public void ExecuteProgram_IgnoresWhitespaceAndAcceptsUppercase()
    {
        var result = solver.ExecuteProgram(" O\nr ");

        Assert.Equal(6, result.TotalMoves);
        Assert.Equal('r', result.FinalWaypoint.Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \r\n ")]
    public void ExecuteProgram_RejectsAnEmptyProgram(string program)
    {
        Assert.Throws<ArgumentException>(() => solver.ExecuteProgram(program));
    }

    [Fact]
    public void ExecuteProgram_RejectsAnUnknownColorInstruction()
    {
        var exception = Assert.Throws<FormatException>(() => solver.ExecuteProgram("rx"));

        Assert.Contains("posición 2", exception.Message);
    }
}
