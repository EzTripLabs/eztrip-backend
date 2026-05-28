# ---- STAGE 1: Build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 1) Copia as definicoes de solucao e projetos
COPY EzTrip.slnx ./

COPY src/EzTrip.Api/EzTrip.Api.csproj EzTrip.Api/
COPY src/Shared.Kernel/Shared.Kernel.csproj Shared.Kernel/
COPY src/Shared.Kernel.Email/Shared.Kernel.Email.csproj Shared.Kernel.Email/
COPY src/Shared.Observability/Shared.Observability.csproj Shared.Observability/

COPY src/Modules/Trips/Trips.Domain/Trips.Domain.csproj Modules/Trips/Trips.Domain/
COPY src/Modules/Trips/Trips.Application/Trips.Application.csproj Modules/Trips/Trips.Application/
COPY src/Modules/Trips/Trips.Infrastructure/Trips.Infrastructure.csproj Modules/Trips/Trips.Infrastructure/

# 2) Restaura dependencias (somente da API, ele puxa referencias transitivas)
RUN dotnet restore EzTrip.Api/EzTrip.Api.csproj

# 3) Copia todo o codigo e publica
COPY src/. .
WORKDIR /src/EzTrip.Api
RUN dotnet publish -c Release -o /app/publish

# ---- STAGE 2: Runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# 1) Copia os binarios publicados
COPY --from=build /app/publish .

# 2) Expoe a porta padrao
ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

# 3) Ambiente = Production
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "EzTrip.Api.dll"]
