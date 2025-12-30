FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/MangaSensei.Api/MangaSensei.Api.csproj", "src/MangaSensei.Api/"]
COPY ["src/MangaSensei.Core/MangaSensei.Core.csproj", "src/MangaSensei.Core/"]
COPY ["src/MangaSensei.Infrastructure/MangaSensei.Infrastructure.csproj", "src/MangaSensei.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/MangaSensei.Api/MangaSensei.Api.csproj"

# Copy source code
COPY . .

# Build application
WORKDIR "/src/src/MangaSensei.Api"
RUN dotnet build "MangaSensei.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MangaSensei.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published application
COPY --from=publish /app/publish .

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl -f http://localhost/health || exit 1

# Set environment
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "MangaSensei.Api.dll"]