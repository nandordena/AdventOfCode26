FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/AdventOfCode26.Web/AdventOfCode26.Web.csproj", "src/AdventOfCode26.Web/"]
COPY ["src/AdventOfCode26.Core/AdventOfCode26.Core.csproj", "src/AdventOfCode26.Core/"]
RUN dotnet restore "src/AdventOfCode26.Web/AdventOfCode26.Web.csproj"

COPY . .
WORKDIR /src/src/AdventOfCode26.Web
RUN dotnet publish "AdventOfCode26.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=10000
ENTRYPOINT ["dotnet", "AdventOfCode26.Web.dll"]
