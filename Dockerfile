# ---- Build ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["BookDiary/BookDiary.csproj", "BookDiary/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Infraestructure/Infraestructure.csproj", "Infraestructure/"]
COPY ["Persistence/Persistence.csproj", "Persistence/"]
RUN dotnet restore "BookDiary/BookDiary.csproj"

COPY . .
WORKDIR /src/BookDiary
RUN dotnet publish "BookDiary.csproj" -c Release -o /app/publish \
    --no-restore /p:UseAppHost=false

# ---- Runtime: Ubuntu 24.04 "chiseled-extra" (distroless + ICU/tzdata, necesarios para es-ES): sin shell ni gestor de paquetes, usuario no-root ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0-noble-chiseled-extra AS final
WORKDIR /app

ENV ASPNETCORE_HTTPS_PORTS=8443 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_EnableDiagnostics=0 \
    DOTNET_gcServer=0 \
    LANG=C.UTF-8 LC_ALL=C.UTF-8

COPY --from=build --chown=app:app /app/publish .

# Usuario "app" (UID 1654) sin privilegios, incluido en la imagen chiseled
USER 1654
EXPOSE 8443
ENTRYPOINT ["dotnet", "BookDiary.dll"]
