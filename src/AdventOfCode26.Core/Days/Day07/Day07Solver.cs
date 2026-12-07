using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCode26.Core.Days.Day07;

public sealed class Day07Solver
{
    private const string ShovelLocation = "SHOVEL";
    private const string XLocation = "X";
    private static readonly Regex AbsolutePattern = new(
        @"\A(?<location>[A-Z]+)\s+is\s+at\s+(?<x>[+-]?\d+)\s*,\s*(?<y>[+-]?\d+)\z",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex OffsetPattern = new(
        @"\A(?<location>[A-Z]+)\s+is\s+(?<x>[+-]?\d+)\s*,\s*(?<y>[+-]?\d+)\s+from\s+(?<reference>[A-Z]+)\z",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex MidpointPattern = new(
        @"\A(?<location>[A-Z]+)\s+is\s+between\s+(?<first>[A-Z]+)\s+and\s+(?<second>[A-Z]+)\z",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public Day07LocationResult LocateShovel(string puzzleInput) =>
        LocateLocation(puzzleInput, ShovelLocation);

    public Day07LocationResult LocateX(string puzzleInput) =>
        LocateLocation(puzzleInput, XLocation);

    private static Day07LocationResult LocateLocation(string puzzleInput, string targetLocation)
    {
        ArgumentNullException.ThrowIfNull(puzzleInput);

        var instructions = ParseInstructions(puzzleInput);
        var knownCoordinates = new Dictionary<string, Day07Coordinate>(StringComparer.Ordinal);
        var dependentsByLocation = new Dictionary<string, List<LocationInstruction>>(StringComparer.Ordinal);
        var pendingInstructions = new Queue<LocationInstruction>();

        foreach (var instruction in instructions.OfType<OffsetInstruction>())
        {
            RegisterDependency(instruction.Location, instruction);
            RegisterDependency(instruction.Reference, instruction);
        }

        foreach (var instruction in instructions.OfType<MidpointInstruction>())
        {
            RegisterDependency(instruction.Location, instruction);
            RegisterDependency(instruction.First, instruction);
            RegisterDependency(instruction.Second, instruction);
        }

        foreach (var instruction in instructions.OfType<AbsoluteInstruction>())
        {
            AssignCoordinate(instruction.Location, instruction.Coordinates);
        }

        while (pendingInstructions.TryDequeue(out var instruction))
        {
            switch (instruction)
            {
                case OffsetInstruction offset:
                    ApplyOffset(offset);
                    break;
                case MidpointInstruction midpoint:
                    ApplyMidpoint(midpoint);
                    break;
            }
        }

        if (!knownCoordinates.TryGetValue(targetLocation, out var targetCoordinates))
        {
            var determinedCoordinates = SolveDeterminedCoordinates(instructions);
            foreach (var knownCoordinate in knownCoordinates)
            {
                if (determinedCoordinates.TryGetValue(knownCoordinate.Key, out var solvedCoordinate) &&
                    solvedCoordinate != knownCoordinate.Value)
                {
                    throw new FormatException($"Las instrucciones asignan coordenadas incompatibles a «{knownCoordinate.Key}».");
                }

                determinedCoordinates.TryAdd(knownCoordinate.Key, knownCoordinate.Value);
            }

            if (!determinedCoordinates.TryGetValue(targetLocation, out targetCoordinates))
            {
                throw new FormatException($"No se pudo determinar la ubicación de {targetLocation} con las instrucciones proporcionadas.");
            }

            knownCoordinates = determinedCoordinates;
        }

        return new Day07LocationResult(
            targetLocation,
            targetCoordinates,
            knownCoordinates.Count,
            instructions.Count);

        void RegisterDependency(string location, LocationInstruction dependentInstruction)
        {
            if (!dependentsByLocation.TryGetValue(location, out var dependents))
            {
                dependents = [];
                dependentsByLocation.Add(location, dependents);
            }

            if (!dependents.Contains(dependentInstruction))
            {
                dependents.Add(dependentInstruction);
            }
        }

        void AssignCoordinate(string location, Day07Coordinate coordinates)
        {
            if (knownCoordinates.TryGetValue(location, out var existingCoordinates))
            {
                if (existingCoordinates != coordinates)
                {
                    throw new FormatException($"Las instrucciones asignan coordenadas incompatibles a «{location}».");
                }

                return;
            }

            knownCoordinates.Add(location, coordinates);
            if (dependentsByLocation.TryGetValue(location, out var dependents))
            {
                foreach (var dependent in dependents)
                {
                    pendingInstructions.Enqueue(dependent);
                }
            }
        }

        void ApplyOffset(OffsetInstruction offset)
        {
            var hasLocation = knownCoordinates.TryGetValue(offset.Location, out var locationCoordinates);
            var hasReference = knownCoordinates.TryGetValue(offset.Reference, out var referenceCoordinates);

            if (hasLocation && locationCoordinates is not null &&
                hasReference && referenceCoordinates is not null)
            {
                if (locationCoordinates != Add(referenceCoordinates, offset.Offset))
                {
                    throw new FormatException($"La instrucción de desplazamiento de «{offset.Location}» es incompatible.");
                }
            }
            else if (hasReference && referenceCoordinates is not null)
            {
                AssignCoordinate(offset.Location, Add(referenceCoordinates, offset.Offset));
            }
            else if (hasLocation && locationCoordinates is not null)
            {
                AssignCoordinate(offset.Reference, Subtract(locationCoordinates, offset.Offset));
            }
        }

        void ApplyMidpoint(MidpointInstruction midpoint)
        {
            var hasLocation = knownCoordinates.TryGetValue(midpoint.Location, out var locationCoordinates);
            var hasFirst = knownCoordinates.TryGetValue(midpoint.First, out var firstCoordinates);
            var hasSecond = knownCoordinates.TryGetValue(midpoint.Second, out var secondCoordinates);

            if (hasLocation && locationCoordinates is not null &&
                hasFirst && firstCoordinates is not null &&
                hasSecond && secondCoordinates is not null)
            {
                if (locationCoordinates != Midpoint(firstCoordinates, secondCoordinates))
                {
                    throw new FormatException($"La instrucción de punto medio para «{midpoint.Location}» es incompatible.");
                }
            }
            else if (hasFirst && firstCoordinates is not null &&
                hasSecond && secondCoordinates is not null)
            {
                AssignCoordinate(midpoint.Location, Midpoint(firstCoordinates, secondCoordinates));
            }
            else if (hasLocation && locationCoordinates is not null &&
                hasFirst && firstCoordinates is not null)
            {
                AssignCoordinate(midpoint.Second, Subtract(Scale(locationCoordinates, 2), firstCoordinates));
            }
            else if (hasLocation && locationCoordinates is not null &&
                hasSecond && secondCoordinates is not null)
            {
                AssignCoordinate(midpoint.First, Subtract(Scale(locationCoordinates, 2), secondCoordinates));
            }
        }
    }

    private static Dictionary<string, Day07Coordinate> SolveDeterminedCoordinates(
        IReadOnlyList<LocationInstruction> instructions)
    {
        var locationIndices = new Dictionary<string, int>(StringComparer.Ordinal);
        var locations = new List<string>();

        void RegisterLocation(string location)
        {
            if (locationIndices.ContainsKey(location))
            {
                return;
            }

            locationIndices.Add(location, locations.Count);
            locations.Add(location);
        }

        foreach (var instruction in instructions)
        {
            switch (instruction)
            {
                case AbsoluteInstruction absolute:
                    RegisterLocation(absolute.Location);
                    break;
                case OffsetInstruction offset:
                    RegisterLocation(offset.Location);
                    RegisterLocation(offset.Reference);
                    break;
                case MidpointInstruction midpoint:
                    RegisterLocation(midpoint.Location);
                    RegisterLocation(midpoint.First);
                    RegisterLocation(midpoint.Second);
                    break;
            }
        }

        var equations = new List<LinearEquation>(instructions.Count);
        foreach (var instruction in instructions)
        {
            var equation = new LinearEquation();
            switch (instruction)
            {
                case AbsoluteInstruction absolute:
                    AddCoefficient(equation.Coefficients, locationIndices[absolute.Location], Day07Rational.FromInteger(1));
                    equation.RightX = absolute.Coordinates.X;
                    equation.RightY = absolute.Coordinates.Y;
                    break;
                case OffsetInstruction offset:
                    AddCoefficient(equation.Coefficients, locationIndices[offset.Location], Day07Rational.FromInteger(1));
                    AddCoefficient(equation.Coefficients, locationIndices[offset.Reference], Day07Rational.FromInteger(-1));
                    equation.RightX = offset.Offset.X;
                    equation.RightY = offset.Offset.Y;
                    break;
                case MidpointInstruction midpoint:
                    AddCoefficient(equation.Coefficients, locationIndices[midpoint.Location], Day07Rational.FromInteger(2));
                    AddCoefficient(equation.Coefficients, locationIndices[midpoint.First], Day07Rational.FromInteger(-1));
                    AddCoefficient(equation.Coefficients, locationIndices[midpoint.Second], Day07Rational.FromInteger(-1));
                    break;
            }

            equations.Add(equation);
        }

        var pivotColumns = new List<int>();
        var pivotRows = new Dictionary<int, int>();
        var pivotIndex = 0;
        while (pivotIndex < equations.Count)
        {
            var columnCounts = new Dictionary<int, int>();
            for (var rowIndex = pivotIndex; rowIndex < equations.Count; rowIndex++)
            {
                foreach (var column in equations[rowIndex].Coefficients.Keys)
                {
                    columnCounts.TryGetValue(column, out var count);
                    columnCounts[column] = count + 1;
                }
            }

            var pivotColumn = -1;
            var smallestColumnCount = int.MaxValue;
            foreach (var columnCount in columnCounts)
            {
                if (columnCount.Value < smallestColumnCount)
                {
                    pivotColumn = columnCount.Key;
                    smallestColumnCount = columnCount.Value;
                }
            }

            if (pivotColumn < 0)
            {
                break;
            }

            var selectedRow = -1;
            var smallestRowSize = int.MaxValue;
            for (var rowIndex = pivotIndex; rowIndex < equations.Count; rowIndex++)
            {
                var row = equations[rowIndex];
                if (row.Coefficients.ContainsKey(pivotColumn) && row.Coefficients.Count < smallestRowSize)
                {
                    selectedRow = rowIndex;
                    smallestRowSize = row.Coefficients.Count;
                }
            }

            (equations[pivotIndex], equations[selectedRow]) = (equations[selectedRow], equations[pivotIndex]);
            var pivotRow = equations[pivotIndex];
            var pivotValue = pivotRow.Coefficients[pivotColumn];
            foreach (var column in pivotRow.Coefficients.Keys.ToArray())
            {
                pivotRow.Coefficients[column] /= pivotValue;
            }

            pivotRow.RightX /= pivotValue;
            pivotRow.RightY /= pivotValue;

            for (var rowIndex = 0; rowIndex < equations.Count; rowIndex++)
            {
                if (rowIndex == pivotIndex)
                {
                    continue;
                }

                var row = equations[rowIndex];
                if (!row.Coefficients.TryGetValue(pivotColumn, out var factor))
                {
                    continue;
                }

                foreach (var (column, coefficient) in pivotRow.Coefficients)
                {
                    var value = GetCoefficient(row.Coefficients, column) - factor * coefficient;
                    if (value.Numerator.IsZero)
                    {
                        row.Coefficients.Remove(column);
                    }
                    else
                    {
                        row.Coefficients[column] = value;
                    }
                }

                row.RightX -= factor * pivotRow.RightX;
                row.RightY -= factor * pivotRow.RightY;
            }

            pivotColumns.Add(pivotColumn);
            pivotRows.Add(pivotColumn, pivotIndex);
            pivotIndex++;
        }

        for (var rowIndex = pivotIndex; rowIndex < equations.Count; rowIndex++)
        {
            var row = equations[rowIndex];
            if (row.Coefficients.Count == 0 &&
                (!row.RightX.Numerator.IsZero || !row.RightY.Numerator.IsZero))
            {
                throw new FormatException("Las instrucciones contienen coordenadas incompatibles.");
            }
        }

        var pivotColumnSet = pivotColumns.ToHashSet();
        var determinedCoordinates = new Dictionary<string, Day07Coordinate>(StringComparer.Ordinal);
        foreach (var (column, rowIndex) in pivotRows)
        {
            var row = equations[rowIndex];
            if (row.Coefficients.Keys.Any(otherColumn =>
                    otherColumn != column && !pivotColumnSet.Contains(otherColumn)))
            {
                continue;
            }

            determinedCoordinates.Add(
                locations[column],
                new Day07Coordinate(row.RightX, row.RightY));
        }

        return determinedCoordinates;
    }

    private static void AddCoefficient(
        Dictionary<int, Day07Rational> coefficients,
        int column,
        Day07Rational value)
    {
        if (coefficients.TryGetValue(column, out var existingValue))
        {
            value += existingValue;
        }

        if (value.Numerator.IsZero)
        {
            coefficients.Remove(column);
        }
        else
        {
            coefficients[column] = value;
        }
    }

    private static Day07Rational GetCoefficient(Dictionary<int, Day07Rational> coefficients, int column) =>
        coefficients.TryGetValue(column, out var value)
            ? value
            : Day07Rational.FromInteger(0);

    private static List<LocationInstruction> ParseInstructions(string puzzleInput)
    {
        var instructions = new List<LocationInstruction>();
        using var reader = new StringReader(puzzleInput);
        string? rawLine;
        var lineNumber = 0;

        while ((rawLine = reader.ReadLine()) is not null)
        {
            lineNumber++;
            var line = rawLine.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            var match = AbsolutePattern.Match(line);
            if (match.Success)
            {
                instructions.Add(new AbsoluteInstruction(
                    match.Groups["location"].Value,
                    CreateCoordinate(match.Groups["x"].Value, match.Groups["y"].Value)));
                continue;
            }

            match = OffsetPattern.Match(line);
            if (match.Success)
            {
                instructions.Add(new OffsetInstruction(
                    match.Groups["location"].Value,
                    match.Groups["reference"].Value,
                    CreateCoordinate(match.Groups["x"].Value, match.Groups["y"].Value)));
                continue;
            }

            match = MidpointPattern.Match(line);
            if (match.Success)
            {
                instructions.Add(new MidpointInstruction(
                    match.Groups["location"].Value,
                    match.Groups["first"].Value,
                    match.Groups["second"].Value));
                continue;
            }

            throw new FormatException($"La línea {lineNumber} no tiene un formato de ubicación válido.");
        }

        if (instructions.Count == 0)
        {
            throw new ArgumentException("Pega al menos una instrucción de ubicación.", nameof(puzzleInput));
        }

        return instructions;
    }

    private static Day07Coordinate CreateCoordinate(string x, string y) =>
        new(
            Day07Rational.FromInteger(BigInteger.Parse(x, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture)),
            Day07Rational.FromInteger(BigInteger.Parse(y, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture)));

    private static Day07Coordinate Add(Day07Coordinate left, Day07Coordinate right) =>
        new(left.X + right.X, left.Y + right.Y);

    private static Day07Coordinate Subtract(Day07Coordinate left, Day07Coordinate right) =>
        new(left.X - right.X, left.Y - right.Y);

    private static Day07Coordinate Scale(Day07Coordinate coordinates, int factor) =>
        new(coordinates.X * Day07Rational.FromInteger(factor), coordinates.Y * Day07Rational.FromInteger(factor));

    private static Day07Coordinate Midpoint(Day07Coordinate first, Day07Coordinate second) =>
        new((first.X + second.X) / 2, (first.Y + second.Y) / 2);

    private abstract record LocationInstruction;
    private sealed record AbsoluteInstruction(string Location, Day07Coordinate Coordinates) : LocationInstruction;
    private sealed record OffsetInstruction(string Location, string Reference, Day07Coordinate Offset) : LocationInstruction;
    private sealed record MidpointInstruction(string Location, string First, string Second) : LocationInstruction;

    private sealed class LinearEquation
    {
        public Dictionary<int, Day07Rational> Coefficients { get; } = [];
        public Day07Rational RightX { get; set; } = Day07Rational.FromInteger(0);
        public Day07Rational RightY { get; set; } = Day07Rational.FromInteger(0);
    }
}
