namespace AdventOfCode26.Core.Days.Day07;

public sealed record Day07Coordinate(Day07Rational X, Day07Rational Y)
{
    public override string ToString() => $"{X},{Y}";
}
