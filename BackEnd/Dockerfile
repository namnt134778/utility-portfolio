FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# copy solution and projects
COPY ["PortfolioBuilder.sln", "./"]
COPY ["src/PortfolioBuilder.API/PortfolioBuilder.API.csproj", "src/PortfolioBuilder.API/"]
COPY ["src/PortfolioBuilder.Application/PortfolioBuilder.Application.csproj", "src/PortfolioBuilder.Application/"]
COPY ["src/PortfolioBuilder.Domain/PortfolioBuilder.Domain.csproj", "src/PortfolioBuilder.Domain/"]
COPY ["src/PortfolioBuilder.Infrastructure/PortfolioBuilder.Infrastructure.csproj", "src/PortfolioBuilder.Infrastructure/"]

RUN dotnet restore "PortfolioBuilder.sln"

COPY . .
WORKDIR "/src/src/PortfolioBuilder.API"
RUN dotnet build "PortfolioBuilder.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "PortfolioBuilder.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PortfolioBuilder.API.dll"]