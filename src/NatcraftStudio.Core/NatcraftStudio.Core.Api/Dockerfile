# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["NatcraftStudio.Core.Api/NatcraftStudio.Core.Api.csproj", "NatcraftStudio.Core.Api/"]
COPY ["Modules/Catalog/NatcraftStudio.Catalog.Integration/NatcraftStudio.Catalog.Integration.csproj", "Modules/Catalog/NatcraftStudio.Catalog.Integration/"]
COPY ["Modules/Catalog/NatcraftStudio.Catalog.Dal/NatcraftStudio.Catalog.Dal.csproj", "Modules/Catalog/NatcraftStudio.Catalog.Dal/"]
COPY ["Modules/Catalog/NatcraftStudio.Catalog.Application/NatcraftStudio.Catalog.Application.csproj", "Modules/Catalog/NatcraftStudio.Catalog.Application/"]
COPY ["Modules/Catalog/NatcraftStudio.Catalog.Contracts/NatcraftStudio.Catalog.Contracts.csproj", "Modules/Catalog/NatcraftStudio.Catalog.Contracts/"]
COPY ["NatcraftStudio.Core.SharedKernel/NatcraftStudio.Core.SharedKernel.csproj", "NatcraftStudio.Core.SharedKernel/"]
COPY ["Modules/Catalog/NatcraftStudio.Catalog.Domain/NatcraftStudio.Catalog.Domain.csproj", "Modules/Catalog/NatcraftStudio.Catalog.Domain/"]
COPY ["Modules/Catalog/NatcraftStudio.Catalog.Endpoints/NatcraftStudio.Catalog.Endpoints.csproj", "Modules/Catalog/NatcraftStudio.Catalog.Endpoints/"]
COPY ["Modules/Game/NatcraftStudio.Game.Integration/NatcraftStudio.Game.Integration.csproj", "Modules/Game/NatcraftStudio.Game.Integration/"]
COPY ["Modules/Game/NatcraftStudio.Game.Dal/NatcraftStudio.Game.Dal.csproj", "Modules/Game/NatcraftStudio.Game.Dal/"]
COPY ["Modules/Game/NatcraftStudio.Game.Application/NatcraftStudio.Game.Application.csproj", "Modules/Game/NatcraftStudio.Game.Application/"]
COPY ["Modules/Game/NatcraftStudio.Game.Contracts/NatcraftStudio.Game.Contracts.csproj", "Modules/Game/NatcraftStudio.Game.Contracts/"]
COPY ["Modules/Game/NatcraftStudio.Game.Domain/NatcraftStudio.Game.Domain.csproj", "Modules/Game/NatcraftStudio.Game.Domain/"]
COPY ["Modules/Game/NatcraftStudio.Game.Endpoints/NatcraftStudio.Game.Endpoints.csproj", "Modules/Game/NatcraftStudio.Game.Endpoints/"]
COPY ["NatcraftStudio.Core.Infrastructure/NatcraftStudio.Core.Infrastructure.csproj", "NatcraftStudio.Core.Infrastructure/"]
RUN dotnet restore "./NatcraftStudio.Core.Api/NatcraftStudio.Core.Api.csproj"
COPY . .
WORKDIR "/src/NatcraftStudio.Core.Api"
RUN dotnet build "./NatcraftStudio.Core.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./NatcraftStudio.Core.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NatcraftStudio.Core.Api.dll"]