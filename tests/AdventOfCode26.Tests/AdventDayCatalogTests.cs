using AdventOfCode26.Core;

namespace AdventOfCode26.Tests;

public sealed class AdventDayCatalogTests
{
    private readonly AdventDayCatalog catalog = new();

    [Fact]
    public void GetAll_ReturnsTwentyFiveDaysInOrder()
    {
        var days = catalog.GetAll();

        Assert.Equal(25, days.Count);
        Assert.Equal(Enumerable.Range(1, 25), days.Select(day => day.Number));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(25)]
    public void GetByNumber_ReturnsTheRequestedDay(int number)
    {
        var day = catalog.GetByNumber(number);

        Assert.NotNull(day);
        Assert.Equal(number, day.Number);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(26)]
    public void GetByNumber_ReturnsNullForAnInvalidDay(int number)
    {
        Assert.Null(catalog.GetByNumber(number));
    }

    [Fact]
    public void DayOneOrganizer_IsAvailable()
    {
        var day = Assert.IsType<AdventDay>(catalog.GetByNumber(1));

        Assert.True(day.IsAvailable);
    }

    [Fact]
    public void DayTwoRobotSimulator_IsAvailable()
    {
        var day = Assert.IsType<AdventDay>(catalog.GetByNumber(2));

        Assert.True(day.IsAvailable);
    }

    [Fact]
    public void DayThreeTreeAnalyzer_IsAvailable()
    {
        var day = Assert.IsType<AdventDay>(catalog.GetByNumber(3));

        Assert.True(day.IsAvailable);
    }

    [Fact]
    public void DayFourBarcodeRepair_IsAvailable()
    {
        var day = Assert.IsType<AdventDay>(catalog.GetByNumber(4));

        Assert.True(day.IsAvailable);
    }

    [Fact]
    public void DayFiveMicrowave_IsAvailable()
    {
        var day = Assert.IsType<AdventDay>(catalog.GetByNumber(5));

        Assert.True(day.IsAvailable);
    }

    [Fact]
    public void DaySixAirfieldAnalyzer_IsAvailable()
    {
        var day = Assert.IsType<AdventDay>(catalog.GetByNumber(6));

        Assert.True(day.IsAvailable);
    }

    [Fact]
    public void DaySevenVolcanoLocator_IsAvailable()
    {
        var day = Assert.IsType<AdventDay>(catalog.GetByNumber(7));

        Assert.True(day.IsAvailable);
    }

    [Fact]
    public void DayEightWordPassGenerator_IsAvailable()
    {
        var day = Assert.IsType<AdventDay>(catalog.GetByNumber(8));

        Assert.True(day.IsAvailable);
    }

    [Fact]
    public void PendingDay_IsNotAvailable()
    {
        var day = Assert.IsType<AdventDay>(catalog.GetByNumber(9));

        Assert.False(day.IsAvailable);
    }

    [Theory]
    [InlineData("description", null, null, null)]
    [InlineData(null, "part one", null, null)]
    [InlineData(null, null, "part two", null)]
    [InlineData(null, null, null, "source code")]
    public void DayWithContent_IsAvailable(
        string? description,
        string? partOneAnswer,
        string? partTwoAnswer,
        string? sourceCode)
    {
        var day = new AdventDay(1, "Día 01", description, partOneAnswer, partTwoAnswer, sourceCode);

        Assert.True(day.IsAvailable);
    }
}
