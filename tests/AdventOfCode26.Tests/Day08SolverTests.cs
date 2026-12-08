using System.Numerics;
using AdventOfCode26.Core.Days.Day08;

namespace AdventOfCode26.Tests;

public sealed class Day08SolverTests
{
    private readonly Day08Solver solver = new();

    [Fact]
    public void GeneratePassword_MatchesTheExample()
    {
        var result = solver.GeneratePassword("abcde", 60, 8);

        Assert.Equal("dceacbed", result.Password);
        Assert.Equal(new BigInteger(11), result.Steps);
        Assert.Equal(new BigInteger(71), result.ExtendedLength);
    }

    [Fact]
    public void GeneratePassword_AppliesThePartTwoOffsetWithoutBuildingTheFullWord()
    {
        var result = solver.GeneratePassword("abcde", 100_000_000_000_060L, 8);

        Assert.Equal("edebcaac", result.Password);
        Assert.Equal(new BigInteger(100_000_000_000_060L), result.PasswordStart);
        Assert.True(result.ExtendedLength > result.PasswordStart);
    }

    [Fact]
    public void GeneratePassword_ReadsFromTheFirstLetterAndStopsAtTheRequestedLength()
    {
        var result = solver.GeneratePassword("abcde", 1, 3);

        Assert.Equal("abc", result.Password);
        Assert.Equal(BigInteger.Zero, result.Steps);
        Assert.Equal(new BigInteger(5), result.ExtendedLength);
    }

    [Theory]
    [InlineData("", 1, 1)]
    [InlineData("abc", 0, 1)]
    [InlineData("abc", 1, 0)]
    [InlineData("ab1", 1, 1)]
    public void GeneratePassword_RejectsInvalidParameters(string seed, int start, int length)
    {
        Assert.Throws<ArgumentException>(() => solver.GeneratePassword(seed, start, length));
    }

    [Fact]
    public void GeneratePassword_ReportsWhenTheSeedCannotSupplyANeededStep()
    {
        var exception = Assert.Throws<FormatException>(() => solver.GeneratePassword("a", 3, 1));

        Assert.Contains("paso 2", exception.Message);
    }
}
