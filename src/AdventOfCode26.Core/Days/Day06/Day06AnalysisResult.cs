namespace AdventOfCode26.Core.Days.Day06;

public sealed record Day06AnalysisResult(
    int GridSize,
    int CenterLightId,
    int ConnectionCount,
    IReadOnlyList<Day06Light> Lights);
