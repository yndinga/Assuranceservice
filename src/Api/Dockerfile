# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ReferentielService/src/Contracts/ReferentielService.Contracts.csproj", "ReferentielService/src/Contracts/"]
COPY ["AssuranceService/src/Domain/AssuranceService.Domain.csproj", "AssuranceService/src/Domain/"]
COPY ["AssuranceService/src/Application/AssuranceService.Application.csproj", "AssuranceService/src/Application/"]
COPY ["AssuranceService/src/Infrastructure/AssuranceService.Infrastructure.csproj", "AssuranceService/src/Infrastructure/"]
COPY ["AssuranceService/src/Api/AssuranceService.Api.csproj", "AssuranceService/src/Api/"]

WORKDIR /src/AssuranceService/src/Api
RUN dotnet restore "AssuranceService.Api.csproj"

WORKDIR /src
COPY ReferentielService/src/Contracts/ ReferentielService/src/Contracts/
COPY AssuranceService/src/ AssuranceService/src/

WORKDIR /src/AssuranceService/src/Api
RUN dotnet publish "AssuranceService.Api.csproj" -c Release -o /app --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "AssuranceService.Api.dll"]
