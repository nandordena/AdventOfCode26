namespace AdventOfCode26.Core.Days.Day02;

public sealed record Day02ExecutionStep(
    char Instruction,
    int Distance,
    int WaypointIndex,
    long MovesAfterInstruction);
