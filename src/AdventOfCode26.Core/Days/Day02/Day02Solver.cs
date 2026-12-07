namespace AdventOfCode26.Core.Days.Day02;

public sealed class Day02Solver
{
    private static readonly IReadOnlyList<RobotWaypoint> Waypoints = Array.AsReadOnly(
    [
        new RobotWaypoint('r', "Rojo"),
        new RobotWaypoint('o', "Naranja"),
        new RobotWaypoint('y', "Amarillo"),
        new RobotWaypoint('g', "Verde"),
        new RobotWaypoint('b', "Azul"),
        new RobotWaypoint('v', "Violeta")
    ]);

    private static readonly IReadOnlyDictionary<char, int> WaypointIndexes = Waypoints
        .Select((waypoint, index) => (waypoint.Code, index))
        .ToDictionary(item => item.Code, item => item.index);

    public static IReadOnlyList<RobotWaypoint> WaypointCycle => Waypoints;

    public Day02ExecutionResult ExecuteProgram(string program)
    {
        ArgumentNullException.ThrowIfNull(program);

        var instructions = program
            .Where(character => !char.IsWhiteSpace(character))
            .ToArray();
        if (instructions.Length == 0)
        {
            throw new ArgumentException("Escribe al menos una instrucción para el robot.", nameof(program));
        }

        var totalMoves = 0L;
        var currentWaypointIndex = 0;
        var steps = new List<Day02ExecutionStep>(instructions.Length);

        for (var instructionIndex = 0; instructionIndex < instructions.Length; instructionIndex++)
        {
            var instruction = char.ToLowerInvariant(instructions[instructionIndex]);
            if (!WaypointIndexes.TryGetValue(instruction, out var targetWaypointIndex))
            {
                throw new FormatException(
                    $"Instrucción «{instructions[instructionIndex]}» no válida en la posición {instructionIndex + 1}. Usa r, o, y, g, b o v.");
            }

            var distance = (targetWaypointIndex - currentWaypointIndex + Waypoints.Count) % Waypoints.Count;
            if (distance == 0)
            {
                distance = Waypoints.Count;
            }

            totalMoves += distance;
            currentWaypointIndex = targetWaypointIndex;
            steps.Add(new Day02ExecutionStep(
                instruction,
                distance,
                currentWaypointIndex,
                totalMoves));
        }

        return new Day02ExecutionResult(
            totalMoves,
            currentWaypointIndex,
            Waypoints[currentWaypointIndex],
            Array.AsReadOnly(steps.ToArray()));
    }
}
