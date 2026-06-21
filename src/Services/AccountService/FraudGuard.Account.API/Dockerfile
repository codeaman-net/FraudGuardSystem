FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ENV ASPNETCORE_URLS=http://+:80

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG configuration=Release
WORKDIR /src

COPY ["src/Services/AccountService/FraudGuard.Account.API/FraudGuard.Account.API.csproj", "Services/AccountService/FraudGuard.Account.API/"]
COPY ["src/Services/AccountService/FraudGuard.Account.Application/FraudGuard.Account.Application.csproj", "Services/AccountService/FraudGuard.Account.Application/"]
COPY ["src/Services/AccountService/FraudGuard.Account.Domain/FraudGuard.Account.Domain.csproj", "Services/AccountService/FraudGuard.Account.Domain/"]
COPY ["src/Services/AccountService/FraudGuard.Account.Infrastructure/FraudGuard.Account.Infrastructure.csproj", "Services/AccountService/FraudGuard.Account.Infrastructure/"]

RUN dotnet restore "Services/AccountService/FraudGuard.Account.API/FraudGuard.Account.API.csproj"

COPY . .
WORKDIR "/src/src/Services/AccountService/FraudGuard.Account.API"

RUN dotnet build "FraudGuard.Account.API.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "FraudGuard.Account.API.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FraudGuard.Account.API.dll"]
