using System.Numerics;

namespace AdventOfCode26.Core.Days.Day08;

public sealed class Day08Solver
{
    public Day08PasswordResult GeneratePassword(
        string seed,
        BigInteger passwordStart,
        int passwordLength)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(seed);
        if (seed.Any(character => !char.IsAsciiLetter(character)))
        {
            throw new ArgumentException("La semilla solo puede contener letras ASCII.", nameof(seed));
        }

        if (passwordStart < BigInteger.One)
        {
            throw new ArgumentOutOfRangeException(nameof(passwordStart), "El inicio de la contraseña debe ser al menos 1.");
        }

        if (passwordLength < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(passwordLength), "La longitud de la contraseña debe ser al menos 1.");
        }

        var requiredLength = passwordStart + passwordLength - 1;
        if (seed.Length == 1 && requiredLength > 2)
        {
            throw new FormatException("La semilla no contiene suficientes letras para completar el paso 2.");
        }

        var step = FindStepContaining(requiredLength, seed.Length);
        var password = new char[passwordLength];
        for (var index = 0; index < password.Length; index++)
        {
            var position = passwordStart - 1 + index;
            password[index] = GetCharacterAt(seed, position, step);
        }

        return new Day08PasswordResult(
            seed,
            passwordStart,
            passwordLength,
            step,
            GetExtendedLength(seed.Length, step),
            new string(password));
    }

    private static BigInteger FindStepContaining(BigInteger requiredLength, int seedLength)
    {
        var lowerBound = BigInteger.Zero;
        var upperBound = BigInteger.One;
        while (GetExtendedLength(seedLength, upperBound) < requiredLength)
        {
            upperBound *= 2;
        }

        while (lowerBound < upperBound)
        {
            var middle = (lowerBound + upperBound) / 2;
            if (GetExtendedLength(seedLength, middle) >= requiredLength)
            {
                upperBound = middle;
            }
            else
            {
                lowerBound = middle + 1;
            }
        }

        return lowerBound;
    }

    private static char GetCharacterAt(string seed, BigInteger position, BigInteger step)
    {
        while (step > BigInteger.Zero)
        {
            var previousLength = GetExtendedLength(seed.Length, step - 1);
            if (position >= previousLength)
            {
                var offset = position - previousLength;
                position = 2 * step - 2 - offset;
                step--;
                continue;
            }

            var matchingStep = FindStepContainingPosition(position, step, seed.Length);
            if (matchingStep.IsZero)
            {
                break;
            }

            step = matchingStep;
        }

        return seed[(int)position];
    }

    private static BigInteger FindStepContainingPosition(
        BigInteger position,
        BigInteger upperBound,
        int seedLength)
    {
        var lowerBound = BigInteger.One;
        var matchingStep = BigInteger.Zero;
        while (lowerBound <= upperBound)
        {
            var middle = (lowerBound + upperBound) / 2;
            if (GetExtendedLength(seedLength, middle - 1) <= position)
            {
                matchingStep = middle;
                lowerBound = middle + 1;
            }
            else
            {
                upperBound = middle - 1;
            }
        }

        return matchingStep;
    }

    private static BigInteger GetExtendedLength(int seedLength, BigInteger steps) =>
        seedLength + steps * (steps + 1) / 2;
}
