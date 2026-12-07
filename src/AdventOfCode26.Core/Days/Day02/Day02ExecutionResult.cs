namespace AdventOfCode26.Core.Days.Day02;

public sealed record Day02ExecutionResult(
    long TotalMoves,
    int FinalWaypointIndex,
    RobotWaypoint FinalWaypoint,
    IReadOnlyList<Day02ExecutionStep> Steps);
