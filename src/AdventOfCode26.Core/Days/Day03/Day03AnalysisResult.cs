namespace AdventOfCode26.Core.Days.Day03;

public sealed record Day03AnalysisResult(
    IReadOnlyList<string> MapRows,
    int TreeCount,
    long SquareCount)
{
    public int Width => MapRows[0].Length;

    public int Height => MapRows.Count;
}
