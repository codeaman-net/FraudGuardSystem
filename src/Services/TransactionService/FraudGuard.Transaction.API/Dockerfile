FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ENV ASPNETCORE_URLS=http://+:80

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG configuration=Release
WORKDIR /src

COPY ["src/Services/TransactionService/FraudGuard.Transaction.API/FraudGuard.Transaction.API.csproj", "Services/TransactionService/FraudGuard.Transaction.API/"]
COPY ["src/Services/TransactionService/FraudGuard.Transaction.Application/FraudGuard.Transaction.Application.csproj", "Services/TransactionService/FraudGuard.Transaction.Application/"]
COPY ["src/Services/TransactionService/FraudGuard.Transaction.Domain/FraudGuard.Transaction.Domain.csproj", "Services/TransactionService/FraudGuard.Transaction.Domain/"]
COPY ["src/Services/TransactionService/FraudGuard.Transaction.Infrastructure/FraudGuard.Transaction.Infrastructure.csproj", "Services/TransactionService/FraudGuard.Transaction.Infrastructure/"]


RUN dotnet restore "Services/TransactionService/FraudGuard.Transaction.API/FraudGuard.Transaction.API.csproj"

COPY . .

WORKDIR "/src/src/Services/TransactionService/FraudGuard.Transaction.API"
RUN dotnet build "FraudGuard.Transaction.API.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "FraudGuard.Transaction.API.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FraudGuard.Transaction.API.dll"]
