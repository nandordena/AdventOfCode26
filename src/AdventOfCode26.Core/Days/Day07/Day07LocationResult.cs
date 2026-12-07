namespace AdventOfCode26.Core.Days.Day07;

public sealed record Day07LocationResult(
    string LocationName,
    Day07Coordinate Coordinates,
    int ResolvedLocationCount,
    int InstructionCount);
