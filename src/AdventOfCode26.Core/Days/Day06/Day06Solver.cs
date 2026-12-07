using System.Globalization;

namespace AdventOfCode26.Core.Days.Day06;

public sealed class Day06Solver
{
    public Day06AnalysisResult Analyze(string puzzleInput)
    {
        ArgumentNullException.ThrowIfNull(puzzleInput);

        var connections = ParseConnections(puzzleInput);
        var gridSize = (int)Math.Sqrt(connections.Count);
        if (gridSize * gridSize != connections.Count)
        {
            throw new FormatException(
                $"La cuadrícula debe contener un número cuadrado de luces; se encontraron {connections.Count}.");
        }

        if (gridSize % 2 == 0)
        {
            throw new FormatException("La cuadrícula debe tener un lado impar para que exista una única luz central.");
        }

        if (gridSize == 1)
        {
            var onlyLight = connections.Keys.Single();
            return new Day06AnalysisResult(
                1,
                onlyLight,
                0,
                Array.AsReadOnly(new[] { new Day06Light(onlyLight, 0, 0) }));
        }

        var corners = connections
            .Where(light => light.Value.Count == 2)
            .Select(light => light.Key)
            .OrderBy(id => id)
            .ToArray();
        if (corners.Length != 4)
        {
            throw new FormatException("Las conexiones no describen las cuatro esquinas de una cuadrícula.");
        }

        var firstCorner = corners[0];
        var distancesFromFirstCorner = GetDistances(connections, firstCorner);
        if (distancesFromFirstCorner.Count != connections.Count)
        {
            throw new FormatException("Todas las luces deben pertenecer a una única cuadrícula conectada.");
        }

        var adjacentCorners = corners
            .Where(id => id != firstCorner && distancesFromFirstCorner[id] == gridSize - 1)
            .ToArray();
        if (adjacentCorners.Length != 2)
        {
            throw new FormatException("No se pudieron orientar las conexiones como una cuadrícula.");
        }

        var secondCorner = adjacentCorners[0];
        var distancesFromSecondCorner = GetDistances(connections, secondCorner);
        var coordinatesByLight = new Dictionary<int, (int Row, int Column)>();
        var lightsByPosition = new Dictionary<(int Row, int Column), int>();
        var maximumCoordinate = gridSize - 1;

        foreach (var lightId in connections.Keys)
        {
            var fromFirst = distancesFromFirstCorner[lightId];
            var fromSecond = distancesFromSecondCorner[lightId];
            var rowNumerator = fromFirst + fromSecond - maximumCoordinate;
            var columnNumerator = fromFirst - fromSecond + maximumCoordinate;
            if (rowNumerator % 2 != 0 || columnNumerator % 2 != 0)
            {
                throw new FormatException("Las distancias entre luces no forman una cuadrícula regular.");
            }

            var row = rowNumerator / 2;
            var column = columnNumerator / 2;
            if (row < 0 || row >= gridSize ||
                column < 0 || column >= gridSize ||
                !lightsByPosition.TryAdd((row, column), lightId))
            {
                throw new FormatException("Las conexiones asignan más de una luz a una misma posición.");
            }

            coordinatesByLight.Add(lightId, (row, column));
        }

        ValidateGridConnections(connections, coordinatesByLight, lightsByPosition, gridSize);

        var lights = connections.Keys
            .Select(id =>
            {
                var (row, column) = coordinatesByLight[id];
                return new Day06Light(id, row, column);
            })
            .OrderBy(light => light.Row)
            .ThenBy(light => light.Column)
            .ToArray();
        var centerLightId = lightsByPosition[(gridSize / 2, gridSize / 2)];
        var connectionCount = connections.Values.Sum(neighbors => neighbors.Count) / 2;

        return new Day06AnalysisResult(
            gridSize,
            centerLightId,
            connectionCount,
            Array.AsReadOnly(lights));
    }

    private static Dictionary<int, HashSet<int>> ParseConnections(string puzzleInput)
    {
        var connections = new Dictionary<int, HashSet<int>>();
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

            var separator = line.IndexOf('-');
            if (separator <= 0 || separator != line.LastIndexOf('-') ||
                !TryParseId(line[..separator], out var lightId))
            {
                throw InvalidLine(lineNumber);
            }

            EnsureLightExists(connections, lightId);
            var neighbors = line[(separator + 1)..].Trim();
            if (neighbors.Length == 0)
            {
                continue;
            }

            foreach (var rawNeighbor in neighbors.Split(','))
            {
                if (!TryParseId(rawNeighbor.Trim(), out var neighborId) || neighborId == lightId)
                {
                    throw InvalidLine(lineNumber);
                }

                EnsureLightExists(connections, neighborId);
                connections[lightId].Add(neighborId);
                connections[neighborId].Add(lightId);
            }
        }

        if (connections.Count == 0)
        {
            throw new ArgumentException("Pega al menos una línea de conexiones de luces.", nameof(puzzleInput));
        }

        return connections;
    }

    private static Dictionary<int, int> GetDistances(
        IReadOnlyDictionary<int, HashSet<int>> connections,
        int startLight)
    {
        var distances = new Dictionary<int, int> { [startLight] = 0 };
        var queue = new Queue<int>();
        queue.Enqueue(startLight);

        while (queue.TryDequeue(out var currentLight))
        {
            foreach (var neighbor in connections[currentLight])
            {
                if (distances.TryAdd(neighbor, distances[currentLight] + 1))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        return distances;
    }

    private static void ValidateGridConnections(
        IReadOnlyDictionary<int, HashSet<int>> connections,
        IReadOnlyDictionary<int, (int Row, int Column)> coordinatesByLight,
        IReadOnlyDictionary<(int Row, int Column), int> lightsByPosition,
        int gridSize)
    {
        if (lightsByPosition.Count != connections.Count)
        {
            throw new FormatException("La cuadrícula contiene posiciones de luz vacías.");
        }

        foreach (var (lightId, neighbors) in connections)
        {
            var (row, column) = coordinatesByLight[lightId];
            foreach (var neighborId in neighbors)
            {
                var (neighborRow, neighborColumn) = coordinatesByLight[neighborId];
                if (Math.Abs(row - neighborRow) + Math.Abs(column - neighborColumn) != 1)
                {
                    throw new FormatException("Cada cable debe conectar luces ortogonalmente adyacentes.");
                }
            }

            if (row > 0 && !neighbors.Contains(lightsByPosition[(row - 1, column)]) ||
                row < gridSize - 1 && !neighbors.Contains(lightsByPosition[(row + 1, column)]) ||
                column > 0 && !neighbors.Contains(lightsByPosition[(row, column - 1)]) ||
                column < gridSize - 1 && !neighbors.Contains(lightsByPosition[(row, column + 1)])
               )
            {
                throw new FormatException("Falta una conexión entre luces ortogonalmente adyacentes.");
            }
        }
    }

    private static void EnsureLightExists(IDictionary<int, HashSet<int>> connections, int lightId)
    {
        if (!connections.ContainsKey(lightId))
        {
            connections.Add(lightId, []);
        }
    }

    private static bool TryParseId(string value, out int lightId) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out lightId);

    private static FormatException InvalidLine(int lineNumber) =>
        new($"La línea {lineNumber} no tiene el formato «ID-vecino,vecino».");
}
