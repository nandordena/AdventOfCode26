using System.Numerics;
using AdventOfCode26.Core.Days.Day05;

namespace AdventOfCode26.Tests;

public sealed class Day05SolverTests
{
    private readonly Day05Solver solver = new();

    [Fact]
    public void Analyze_SumsEveryDistinctNumberReachableInThreePresses()
    {
        var result = solver.Analyze("[9] [*9] [/2] [1->9] [oct] [bksp]");

        Assert.Equal(new BigInteger(4268), result.Sum);
        Assert.Equal(
            "0,1,2,4,5,8,9,11,13,36,40,49,81,89,99,119,121,143,729,819,891,999",
            string.Join(",", result.ReachableNumbers));
    }

    [Fact]
    public void AnalyzePartTwo_SumsEveryDistinctNumberReachableWithFourDigitLimit()
    {
        var result = solver.AnalyzePartTwo("[9] [*9] [/2] [1->9] [oct] [bksp]");

        Assert.Equal(new BigInteger(35332647), result.Sum);
        Assert.All(result.ReachableNumbers, number => Assert.InRange(number, BigInteger.Zero, new BigInteger(9999)));
    }

    [Fact]
    public void AnalyzePartTwo_LeavesDisplayUnchangedWhenButtonWouldExceedFourDigits()
    {
        var result = solver.AnalyzePartTwo("[4096] [*2]");

        Assert.Equal("0,4096,8192", string.Join(",", result.ReachableNumbers));
        Assert.Equal(new BigInteger(12288), result.Sum);
    }

    [Fact]
    public void Analyze_AppendsAndReplacesMultiDigitValues()
    {
        var result = solver.Analyze("[12] [12->3]");

        Assert.Contains(new BigInteger(12), result.ReachableNumbers);
        Assert.Contains(new BigInteger(1212), result.ReachableNumbers);
        Assert.Contains(new BigInteger(3), result.ReachableNumbers);
    }

    [Fact]
    public void Analyze_ReplacesZeroOnTheInitialDisplay()
    {
        var result = solver.Analyze("[0->8]");

        Assert.Equal(new[] { BigInteger.Zero, new BigInteger(8) }, result.ReachableNumbers);
        Assert.Equal(new BigInteger(8), result.Sum);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   \r\n")]
    public void Analyze_RejectsInputWithoutButtons(string input)
    {
        Assert.Throws<ArgumentException>(() => solver.Analyze(input));
    }

    [Theory]
    [InlineData("9")]
    [InlineData("[/0]")]
    [InlineData("[*x]")]
    [InlineData("[1->]")]
    public void Analyze_RejectsMalformedButtons(string input)
    {
        Assert.Throws<FormatException>(() => solver.Analyze(input));
    }
}
