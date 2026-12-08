using System.Numerics;

namespace AdventOfCode26.Core.Days.Day08;

public sealed record Day08PasswordResult(
    string Seed,
    BigInteger PasswordStart,
    int PasswordLength,
    BigInteger Steps,
    BigInteger ExtendedLength,
    string Password);
