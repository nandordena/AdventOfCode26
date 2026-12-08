# Advent of Code 2026

Cada año me propongo regalarme un nuevo lenguaje de programación aceptando el reto de Advent of Code. En este repositorio dejo mis respuestas a esos desafíos para compartirlas.

Este año, los experimentos y soluciones están hechos en .NET. El sitio Blazor permite recorrer los 25 días, consultar sus resultados y ver el código de cada solución. 

![Vista del programa](https://i.ibb.co/yBF9JpZK/image.png)

## Ver el proyecto online

Abre [adventofcode26.onrender.com](https://adventofcode26.onrender.com/) para explorar el calendario, consultar los desafíos y ver las soluciones disponibles. Puedes compartir ese mismo enlace con otras personas; no necesitan instalar nada.

La aplicación está alojada en el plan gratuito de Render. Si nadie la visita durante un tiempo, Render la suspende temporalmente y la reactiva cuando llega una nueva visita. Por eso, la primera carga después de un periodo sin actividad puede tardar alrededor de un minuto. El enlace público sigue siendo el mismo.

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

## Publicar con Docker

El `Dockerfile` de la raíz compila y ejecuta la aplicación con .NET 10. Para desplegarla en Render, crea un **Web Service** conectado a este repositorio, selecciona **Docker** y el plan **Free**. El contenedor escucha en el puerto `10000`.

## Estructura

- `src\AdventOfCode26.Web`: interfaz Blazor Server, calendario y páginas de cada día.
- `src\AdventOfCode26.Core`: modelo y catálogo de desafíos/soluciones, independientes de la interfaz.
- `tests\AdventOfCode26.Tests`: pruebas unitarias con xUnit.

El catálogo muestra los 25 días y marca como pendientes aquellos que todavía no tienen solución. Al añadir una, registra su descripción, resultados y código en `AdventOfCode26.Core`; la interfaz refleja automáticamente los días disponibles.

Los días 1 a 8 cuentan con soluciones interactivas: organización de identificadores, simulación de un robot, análisis de mapas de árboles, reparación de códigos de barras, exploración del microondas, localización de la luz central del aeródromo, búsqueda de la pala en el volcán y generación de contraseñas para el paso.