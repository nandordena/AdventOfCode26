using System.Numerics;

namespace AdventOfCode26.Core.Days.Day01;

public sealed record Day01OrganizationResult(
    IReadOnlyList<IdentifierFrequency> DisplayedIdentifiers,
    int DistinctIdentifierCount,
    BigInteger? ProductOfTopThree);
