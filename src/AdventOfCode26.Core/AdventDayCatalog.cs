namespace AdventOfCode26.Core;

public sealed class AdventDayCatalog : IAdventDayCatalog
{
    private static readonly IReadOnlyList<AdventDay> Days = Array.AsReadOnly(
        Enumerable.Range(1, 25)
            .Select(number => number switch
            {
                1 => new AdventDay(number, $"Día {number:00}", "Organizador interactivo de identificadores."),
                2 => new AdventDay(number, $"Día {number:00}", "Simulador de recorrido para un robot."),
                3 => new AdventDay(number, $"Día {number:00}", "Analizador visual de cuadrados formados por árboles."),
                4 => new AdventDay(number, $"Día {number:00}", "Reparador de códigos de barras con instrucciones mínimas."),
                5 => new AdventDay(number, $"Día {number:00}", "Explorador de tiempos alcanzables en un microondas."),
                6 => new AdventDay(number, $"Día {number:00}", "Analizador de conexiones para localizar la luz central del aeródromo."),
                7 => new AdventDay(number, $"Día {number:00}", "Localizador de la pala entre instrucciones de coordenadas del volcán."),
                8 => new AdventDay(number, $"Día {number:00}", "Generador de contraseñas a partir de una semilla y los parámetros del paso."),
                _ => new AdventDay(number, $"Día {number:00}")
            })
            .ToArray());

    public IReadOnlyList<AdventDay> GetAll() => Days;

    public AdventDay? GetByNumber(int number) =>
        Days.FirstOrDefault(day => day.Number == number);
}
