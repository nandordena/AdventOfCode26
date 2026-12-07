using System.Globalization;
using System.Numerics;

namespace AdventOfCode26.Core.Days.Day01;

public sealed class Day01Solver
{
    public Day01OrganizationResult Organize(string puzzleInput)
    {
        ArgumentNullException.ThrowIfNull(puzzleInput);

        var identifiers = puzzleInput.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (identifiers.Length == 0)
        {
            throw new ArgumentException("Pega al menos un identificador.", nameof(puzzleInput));
        }

        var counts = new Dictionary<BigInteger, (int Count, int FirstAppearance)>();
        for (var index = 0; index < identifiers.Length; index++)
        {
            if (!BigInteger.TryParse(
                    identifiers[index],
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var identifier))
            {
                throw new FormatException($"«{identifiers[index]}» no es un identificador entero válido.");
            }

            if (counts.TryGetValue(identifier, out var existing))
            {
                counts[identifier] = (existing.Count + 1, existing.FirstAppearance);
            }
            else
            {
                counts.Add(identifier, (1, index));
            }
        }

        var rankedIdentifiers = counts
            .Select(entry => new
            {
                Identifier = entry.Key,
                entry.Value.Count,
                entry.Value.FirstAppearance
            })
            .OrderByDescending(entry => entry.Count)
            .ThenBy(entry => entry.FirstAppearance)
            .ToArray();

        var displayedIdentifiers = rankedIdentifiers
            .Take(10)
            .Select(entry => new IdentifierFrequency(entry.Identifier, entry.Count))
            .ToArray();

        BigInteger? productOfTopThree = rankedIdentifiers.Length < 3
            ? null
            : rankedIdentifiers
                .Take(3)
                .Aggregate(BigInteger.One, (product, entry) => product * entry.Identifier);

        return new Day01OrganizationResult(
            Array.AsReadOnly(displayedIdentifiers),
            rankedIdentifiers.Length,
            productOfTopThree);
    }
}
