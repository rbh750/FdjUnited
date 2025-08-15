# Simple Dockerfile for Currency Converter API

# Use the official .NET 9 runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

# Use the official .NET 9 SDK for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files in the correct structure for project references
COPY ["Api/Api.csproj", "Api/"]
COPY ["Common/Common.csproj", "Common/"]
COPY ["Services/Services.csproj", "Services/"]
COPY ["Extensions/Extensions.csproj", "Extensions/"]

# Restore dependencies
RUN dotnet restore "Api/Api.csproj"

# ---- Layers that frequently change ----

# Copy all source code maintaining the folder structure
COPY Api/ Api/
COPY Common/ Common/
COPY Services/ Services/
COPY Extensions/ Extensions/

# Build and publish
WORKDIR /src/Api
RUN dotnet publish "Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final runtime image
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

# Override default ASP port.
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "Api.dll"]