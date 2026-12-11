# Fase 1: bouwen met de .NET SDK (groot image, alleen nodig om te compileren)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Eerst alleen het projectbestand: zolang dat niet verandert, hergebruikt Docker de restore-laag.
COPY PortfolioApi/PortfolioApi.csproj PortfolioApi/
RUN dotnet restore PortfolioApi/PortfolioApi.csproj

# Daarna de rest van de API-code (het testproject wordt bewust NIET gekopieerd).
COPY PortfolioApi/ PortfolioApi/
RUN dotnet publish PortfolioApi/PortfolioApi.csproj -c Release -o /app/publish --no-restore

# Fase 2: draaien met alleen de ASP.NET-runtime (klein image, geen SDK, geen broncode)
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# De container luistert op poort 8080 en draait niet als root.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "PortfolioApi.dll"]