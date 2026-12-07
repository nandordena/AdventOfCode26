# Advent of Code 2026

Cada año me propongo regalarme un nuevo lenguaje de programación aceptando el reto de Advent of Code. En este repositorio dejo mis respuestas a esos desafíos para compartirlas.

Este año, los experimentos y soluciones están hechos en .NET. El sitio Blazor permite recorrer los 25 días, consultar sus resultados y ver el código de cada solución. El Día 1 incluye un organizador interactivo para contar los identificadores pegados, visualizar sus repeticiones y calcular el producto de los tres más frecuentes. El Día 2 simula un robot que recorre el ciclo de luces según el programa introducido.

## Requisitos

- .NET 10 SDK

El archivo `global.json` selecciona un SDK compatible de .NET 10.
En VS Code, abre una terminal nueva para que use el SDK instalado en tu perfil.

## Ejecutar

Desde la raíz del repositorio:

```powershell
dotnet restore AdventOfCode26.slnx
dotnet run --project src\AdventOfCode26.Web\AdventOfCode26.Web.csproj
```

Abre la URL local que muestra la consola. Para ejecutar las pruebas:

```powershell
dotnet test AdventOfCode26.slnx
```

## Estructura

- `src\AdventOfCode26.Web`: interfaz Blazor Server, calendario y páginas de cada día.
- `src\AdventOfCode26.Core`: modelo y catálogo de desafíos/soluciones, independientes de la interfaz.
- `tests\AdventOfCode26.Tests`: pruebas unitarias con xUnit.

El catálogo inicial muestra los 25 días como pendientes. Al añadir cada solución, registra su descripción, resultados y código en `AdventOfCode26.Core`; la interfaz refleja automáticamente los días disponibles.