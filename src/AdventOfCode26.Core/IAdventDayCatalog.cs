namespace AdventOfCode26.Core;

public interface IAdventDayCatalog
{
    IReadOnlyList<AdventDay> GetAll();

    AdventDay? GetByNumber(int number);
}
