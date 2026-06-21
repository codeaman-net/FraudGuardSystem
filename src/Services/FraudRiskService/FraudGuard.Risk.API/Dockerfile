FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ENV ASPNETCORE_URLS=http://+:80

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG configuration=Release
WORKDIR /src

COPY ["src/Services/FraudRiskService/FraudGuard.Risk.API/FraudGuard.Risk.API.csproj", "Services/FraudRiskService/FraudGuard.Risk.API/"]
COPY ["src/Services/FraudRiskService/FraudGuard.Risk.Application/FraudGuard.Risk.Application.csproj", "Services/FraudRiskService/FraudGuard.Risk.Application/"]
COPY ["src/Services/FraudRiskService/FraudGuard.Risk.Domain/FraudGuard.Risk.Domain.csproj", "Services/FraudRiskService/FraudGuard.Risk.Domain/"]
COPY ["src/Services/FraudRiskService/FraudGuard.Risk.Infrastructure/FraudGuard.Risk.Infrastructure.csproj", "Services/FraudRiskService/FraudGuard.Risk.Infrastructure/"]

RUN dotnet restore "Services/FraudRiskService/FraudGuard.Risk.API/FraudGuard.Risk.API.csproj"

COPY . .
WORKDIR "/src/src/Services/FraudRiskService/FraudGuard.Risk.API"

RUN dotnet build "FraudGuard.Risk.API.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "FraudGuard.Risk.API.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FraudGuard.Risk.API.dll"]
