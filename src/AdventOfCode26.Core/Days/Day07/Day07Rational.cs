using System.Globalization;
using System.Numerics;

namespace AdventOfCode26.Core.Days.Day07;

public readonly record struct Day07Rational
{
    public Day07Rational(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
        {
            throw new DivideByZeroException("El denominador de una coordenada no puede ser cero.");
        }

        if (denominator.Sign < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        var greatestCommonDivisor = BigInteger.GreatestCommonDivisor(BigInteger.Abs(numerator), denominator);
        Numerator = numerator / greatestCommonDivisor;
        Denominator = denominator / greatestCommonDivisor;
    }

    public BigInteger Numerator { get; }
    public BigInteger Denominator { get; }

    public static Day07Rational FromInteger(BigInteger value) =>
        new(value, BigInteger.One);

    public static Day07Rational operator +(Day07Rational left, Day07Rational right) =>
        new(
            left.Numerator * right.Denominator + right.Numerator * left.Denominator,
            left.Denominator * right.Denominator);

    public static Day07Rational operator -(Day07Rational left, Day07Rational right) =>
        new(
            left.Numerator * right.Denominator - right.Numerator * left.Denominator,
            left.Denominator * right.Denominator);

    public static Day07Rational operator *(Day07Rational left, Day07Rational right) =>
        new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

    public static Day07Rational operator /(Day07Rational value, int divisor) =>
        new(value.Numerator, value.Denominator * divisor);

    public static Day07Rational operator /(Day07Rational left, Day07Rational right) =>
        new(left.Numerator * right.Denominator, left.Denominator * right.Numerator);

    public override string ToString()
    {
        var numerator = Numerator.ToString(CultureInfo.InvariantCulture);
        return Denominator.IsOne
            ? numerator
            : $"{numerator}/{Denominator.ToString(CultureInfo.InvariantCulture)}";
    }
}
