namespace AdventOfCode26.Core.Days.Day05;

public sealed record Day05Button(
    string Label,
    Day05ButtonOperation Operation,
    string Operand,
    string Replacement);
