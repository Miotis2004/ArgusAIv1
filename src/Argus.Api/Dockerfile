# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore
COPY ["src/Argus.Api/Argus.Api.csproj", "Argus.Api/"]
COPY ["src/Argus.Core/Argus.Core.csproj", "Argus.Core/"]
COPY ["src/Argus.Infrastructure/Argus.Infrastructure.csproj", "Argus.Infrastructure/"]
RUN dotnet restore "Argus.Api/Argus.Api.csproj"

# Copy everything else
COPY src/ .
WORKDIR "/src/Argus.Api"
RUN dotnet build "Argus.Api.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "Argus.Api.csproj" -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Argus.Api.dll"]
