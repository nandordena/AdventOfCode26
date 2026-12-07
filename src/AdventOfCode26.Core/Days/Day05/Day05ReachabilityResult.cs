using System.Numerics;

namespace AdventOfCode26.Core.Days.Day05;

public sealed record Day05ReachabilityResult(
    IReadOnlyList<Day05Button> Buttons,
    IReadOnlyList<BigInteger> ReachableNumbers,
    BigInteger Sum);
