FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
# the uploaded files are written to wwwroot/files; a volume is mounted on this folder (see compose.yaml).
# The folder is created and handed to the app user before switching to it, so the app can write into it
RUN mkdir -p /app/wwwroot/files && chown $APP_UID /app/wwwroot/files
USER $APP_UID
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# the referenced project files are copied before the restore step too
COPY ["File.API/File.API.csproj", "File.API/"]
COPY ["MicroService.Bus/MicroService.Bus.csproj", "MicroService.Bus/"]
COPY ["MicroService.Shared/MicroService.Shared.csproj", "MicroService.Shared/"]
RUN dotnet restore "File.API/File.API.csproj"
COPY . .
WORKDIR "/src/File.API"
RUN dotnet build "./File.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./File.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "File.API.dll"]
