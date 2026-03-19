#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG NuGetPackageSourceCredentials_PhyrosGitHub
RUN echo "Added authentication token for PhyrosCorpFeed nuget source"

ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Phyros.Configuration.Api/Phyros.Configuration.Api.csproj", "Phyros.Configuration.Api/"]
COPY ["Phyros.Configuration.ApplicationCore/Phyros.Configuration.ApplicationCore.csproj", "Phyros.Configuration.ApplicationCore/"]
COPY ["Phyros.Configuration.Engines.Default/Phyros.Configuration.Engines.Default.csproj", "Phyros.Configuration.Engines.Default/"]
COPY ["Phyros.Configuration.Engines/Phyros.Configuration.Engines.csproj", "Phyros.Configuration.Engines/"]
COPY ["Phyros.Configuration.Models/Phyros.Configuration.Models.csproj", "Phyros.Configuration.Models/"]
COPY ["Phyros.Configuration.Infrastructure.Mssql/Phyros.Configuration.Infrastructure.Mssql.csproj", "Phyros.Configuration.Infrastructure.Mssql/"]
COPY ["Phyros.Configuration.Infrastructure/Phyros.Configuration.Infrastructure.csproj", "Phyros.Configuration.Infrastructure/"]
COPY ["Phyros.Configuration.Managers.Default/Phyros.Configuration.Managers.Default.csproj", "Phyros.Configuration.Managers.Default/"]
COPY ["Phyros.Configuration.Managers/Phyros.Configuration.Managers.csproj", "Phyros.Configuration.Managers/"]
COPY . .

RUN dotnet restore "./Phyros.Configuration.Api/./Phyros.Configuration.Api.csproj"

WORKDIR "/src/Phyros.Configuration.Api"
RUN dotnet build "./Phyros.Configuration.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish

ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Phyros.Configuration.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Phyros.Configuration.Api.dll"]