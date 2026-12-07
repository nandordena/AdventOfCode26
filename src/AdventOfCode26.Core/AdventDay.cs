namespace AdventOfCode26.Core;

public sealed record AdventDay(
    int Number,
    string Title,
    string? Description = null,
    string? PartOneAnswer = null,
    string? PartTwoAnswer = null,
    string? SourceCode = null)
{
    public bool IsAvailable =>
        !string.IsNullOrWhiteSpace(Description) ||
        !string.IsNullOrWhiteSpace(PartOneAnswer) ||
        !string.IsNullOrWhiteSpace(PartTwoAnswer) ||
        !string.IsNullOrWhiteSpace(SourceCode);
}
