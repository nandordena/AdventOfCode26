using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCode26.Core.Days.Day05;

public sealed class Day05Solver
{
    private const int MaximumPresses = 3;
    private const int MaximumDisplayValue = 9_999;
    private static readonly Regex ButtonPattern = new(
        @"\[(?<label>[^\[\]]+)\]",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public Day05ReachabilityResult Analyze(string puzzleInput)
    {
        ArgumentNullException.ThrowIfNull(puzzleInput);
        var buttons = ParseButtons(puzzleInput);
        var reachableNumbers = new HashSet<BigInteger> { BigInteger.Zero };
        var currentNumbers = new HashSet<BigInteger> { BigInteger.Zero };

        for (var press = 0; press < MaximumPresses; press++)
        {
            var nextNumbers = new HashSet<BigInteger>();
            foreach (var number in currentNumbers)
            {
                foreach (var button in buttons)
                {
                    nextNumbers.Add(PressButton(number, button));
                }
            }

            reachableNumbers.UnionWith(nextNumbers);
            currentNumbers = nextNumbers;
        }

        return CreateResult(buttons, reachableNumbers);
    }

    public Day05ReachabilityResult AnalyzePartTwo(string puzzleInput)
    {
        ArgumentNullException.ThrowIfNull(puzzleInput);
        var buttons = ParseButtons(puzzleInput);
        var reachableNumbers = new HashSet<BigInteger> { BigInteger.Zero };
        var numbersToExplore = new Queue<BigInteger>();
        numbersToExplore.Enqueue(BigInteger.Zero);

        while (numbersToExplore.TryDequeue(out var number))
        {
            foreach (var button in buttons)
            {
                var nextNumber = PressButton(number, button);
                if (nextNumber > MaximumDisplayValue)
                {
                    nextNumber = number;
                }

                if (reachableNumbers.Add(nextNumber))
                {
                    numbersToExplore.Enqueue(nextNumber);
                }
            }
        }

        return CreateResult(buttons, reachableNumbers);
    }

    private static Day05ReachabilityResult CreateResult(
        List<Day05Button> buttons,
        HashSet<BigInteger> reachableNumbers)
    {
        var orderedNumbers = reachableNumbers
            .OrderBy(number => number)
            .ToArray();
        var sum = orderedNumbers.Aggregate(BigInteger.Zero, (total, number) => total + number);

        return new Day05ReachabilityResult(
            Array.AsReadOnly(buttons.ToArray()),
            Array.AsReadOnly(orderedNumbers),
            sum);
    }

    private static List<Day05Button> ParseButtons(string puzzleInput)
    {
        var buttons = new List<Day05Button>();
        var parsedThrough = 0;

        foreach (Match match in ButtonPattern.Matches(puzzleInput))
        {
            if (!string.IsNullOrWhiteSpace(puzzleInput[parsedThrough..match.Index]))
            {
                throw new FormatException("La entrada debe contener botones entre corchetes, por ejemplo [9] o [*9].");
            }

            buttons.Add(ParseButton(match.Groups["label"].Value));
            parsedThrough = match.Index + match.Length;
        }

        if (!string.IsNullOrWhiteSpace(puzzleInput[parsedThrough..]))
        {
            throw new FormatException("La entrada debe contener botones entre corchetes, por ejemplo [9] o [*9].");
        }

        if (buttons.Count == 0)
        {
            throw new ArgumentException("Pega al menos un botón de la microonda.", nameof(puzzleInput));
        }

        return buttons;
    }

    private static Day05Button ParseButton(string rawLabel)
    {
        var label = rawLabel.Trim();
        var normalizedLabel = label.ToLowerInvariant();

        if (normalizedLabel == "oct")
        {
            return new Day05Button($"[{label}]", Day05ButtonOperation.Octal, string.Empty, string.Empty);
        }

        if (normalizedLabel == "bksp")
        {
            return new Day05Button($"[{label}]", Day05ButtonOperation.Backspace, string.Empty, string.Empty);
        }

        if (IsDigits(label))
        {
            return new Day05Button($"[{label}]", Day05ButtonOperation.Append, label, string.Empty);
        }

        if (label.StartsWith('*') && IsDigits(label[1..]))
        {
            return new Day05Button($"[{label}]", Day05ButtonOperation.Multiply, label[1..], string.Empty);
        }

        if (label.StartsWith('/') && IsDigits(label[1..]) &&
            BigInteger.Parse(label[1..], CultureInfo.InvariantCulture) > BigInteger.Zero)
        {
            return new Day05Button($"[{label}]", Day05ButtonOperation.Divide, label[1..], string.Empty);
        }

        var replacementSeparator = label.IndexOf("->", StringComparison.Ordinal);
        if (replacementSeparator > 0 &&
            replacementSeparator + 2 < label.Length &&
            label.IndexOf("->", replacementSeparator + 2, StringComparison.Ordinal) < 0)
        {
            var source = label[..replacementSeparator];
            var replacement = label[(replacementSeparator + 2)..];
            if (IsDigits(source) && IsDigits(replacement))
            {
                return new Day05Button($"[{label}]", Day05ButtonOperation.Replace, source, replacement);
            }
        }

        throw new FormatException(
            $"El botón «[{label}]» no es válido. Usa un número, [*A], [/A], [A->B], [oct] o [bksp].");
    }

    private static BigInteger PressButton(BigInteger number, Day05Button button) =>
        button.Operation switch
        {
            Day05ButtonOperation.Append => Append(number, button.Operand),
            Day05ButtonOperation.Multiply =>
                number * BigInteger.Parse(button.Operand, CultureInfo.InvariantCulture),
            Day05ButtonOperation.Divide =>
                number / BigInteger.Parse(button.Operand, CultureInfo.InvariantCulture),
            Day05ButtonOperation.Replace => Replace(number, button.Operand, button.Replacement),
            Day05ButtonOperation.Octal => ConvertToOctalDigits(number),
            Day05ButtonOperation.Backspace => number / 10,
            _ => throw new ArgumentOutOfRangeException(nameof(button), button.Operation, "Operación no válida.")
        };

    private static BigInteger Append(BigInteger number, string digits)
    {
        var currentDigits = number.IsZero
            ? string.Empty
            : number.ToString(CultureInfo.InvariantCulture);
        return BigInteger.Parse(currentDigits + digits, CultureInfo.InvariantCulture);
    }

    private static BigInteger Replace(BigInteger number, string source, string replacement)
    {
        var digits = number.ToString(CultureInfo.InvariantCulture);
        var replacedDigits = digits.Replace(source, replacement, StringComparison.Ordinal);
        return BigInteger.Parse(replacedDigits, CultureInfo.InvariantCulture);
    }

    private static BigInteger ConvertToOctalDigits(BigInteger number)
    {
        if (number.IsZero)
        {
            return BigInteger.Zero;
        }

        var octalDigits = new List<char>();
        while (number > BigInteger.Zero)
        {
            var digit = (int)(number % 8);
            octalDigits.Add((char)('0' + digit));
            number /= 8;
        }

        octalDigits.Reverse();
        return BigInteger.Parse(new string(octalDigits.ToArray()), CultureInfo.InvariantCulture);
    }

    private static bool IsDigits(string value) =>
        value.Length > 0 && value.All(character => character is >= '0' and <= '9');
}
