FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
RUN apt update && apt install -y libgssapi-krb5-2
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/Reporter/Reporter.csproj", "src/Reporter/"]
COPY ["src/Domain/Reporter.Domain/Reporter.Domain.csproj", "src/Domain/Reporter.Domain/"]
COPY ["src/Application/Reporter.Application.Contracts/Reporter.Application.Contracts.csproj", "src/Application/Reporter.Application.Contracts/"]
COPY ["src/Application/Reporter.Application.Abstractions/Reporter.Application.Abstractions.csproj", "src/Application/Reporter.Application.Abstractions/"]
COPY ["src/Application/Reporter.Application/Reporter.Application.csproj", "src/Application/Reporter.Application/"]
COPY ["src/Infrastructure/Reporter.Infrastructure.Kafka/Reporter.Infrastructure.Kafka.csproj", "src/Infrastructure/Reporter.Infrastructure.Kafka/"]
COPY ["src/Infrastructure/Reporter.Infrastructure.Redis/Reporter.Infrastructure.Redis.csproj", "src/Infrastructure/Reporter.Infrastructure.Redis/"]
COPY ["src/Infrastructure/Reporter.Infrastructure.Processer/Reporter.Infrastructure.Processer.csproj", "src/Infrastructure/Reporter.Infrastructure.Processer/"]
COPY ["src/Infrastructure/Reporter.Infrastructure.CancellationCollector/Reporter.Infrastructure.CancellationCollector.csproj", "src/Infrastructure/Reporter.Infrastructure.CancellationCollector/"]
COPY ["src/Infrastructure/Reporter.Infrastructure.Npgsql/Reporter.Infrastructure.Npgsql.csproj", "src/Infrastructure/Reporter.Infrastructure.Npgsql/"]
COPY ["src/Presentation/Reporter.Presentation.Grpc/Reporter.Presentation.Grpc.csproj", "src/Presentation/Reporter.Presentation.Grpc/"]
COPY ["src/Presentation/Reporter.Presentation.Rest/Reporter.Presentation.Rest.csproj", "src/Presentation/Reporter.Presentation.Rest/"]

RUN dotnet restore "src/Reporter/Reporter.csproj"
COPY . .
WORKDIR "/src/src/Reporter"
RUN dotnet build "./Reporter.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Reporter.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Reporter.dll"]
