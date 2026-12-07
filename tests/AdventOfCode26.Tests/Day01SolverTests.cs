using System.Numerics;
using AdventOfCode26.Core.Days.Day01;

namespace AdventOfCode26.Tests;

public sealed class Day01SolverTests
{
    private readonly Day01Solver solver = new();

    [Fact]
    public void Organize_CountsIdentifiersAndPreservesFirstAppearanceForTies()
    {
        var result = solver.Organize("42\n7 42\t13\r\n7 42 13");

        Assert.Equal(3, result.DistinctIdentifierCount);
        Assert.Collection(
            result.DisplayedIdentifiers,
            first =>
            {
                Assert.Equal(new BigInteger(42), first.Identifier);
                Assert.Equal(3, first.Count);
            },
            second =>
            {
                Assert.Equal(new BigInteger(7), second.Identifier);
                Assert.Equal(2, second.Count);
            },
            third =>
            {
                Assert.Equal(new BigInteger(13), third.Identifier);
                Assert.Equal(2, third.Count);
            });
        Assert.Equal(new BigInteger(3822), result.ProductOfTopThree);
    }

    [Fact]
    public void Organize_DisplaysOnlyTheTenMostFrequentIdentifiers()
    {
        var input = string.Join(
            ' ',
            Enumerable.Range(1, 11).SelectMany(identifier => Enumerable.Repeat(identifier, identifier)));

        var result = solver.Organize(input);

        Assert.Equal(11, result.DistinctIdentifierCount);
        Assert.Equal(10, result.DisplayedIdentifiers.Count);
        Assert.Equal(
            Enumerable.Range(2, 10).Reverse().Select(number => new BigInteger(number)),
            result.DisplayedIdentifiers.Select(identifier => identifier.Identifier));
        Assert.Equal(new BigInteger(990), result.ProductOfTopThree);
    }

    [Fact]
    public void Organize_DoesNotCalculateProductWithFewerThanThreeDistinctIdentifiers()
    {
        var result = solver.Organize("5 2 5 2");

        Assert.Null(result.ProductOfTopThree);
        Assert.Equal(2, result.DisplayedIdentifiers.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \r\n ")]
    public void Organize_RejectsEmptyInput(string input)
    {
        Assert.Throws<ArgumentException>(() => solver.Organize(input));
    }

    [Fact]
    public void Organize_RejectsNonNumericIdentifiers()
    {
        var exception = Assert.Throws<FormatException>(() => solver.Organize("12 nope 4"));

        Assert.Contains("nope", exception.Message);
    }
}
