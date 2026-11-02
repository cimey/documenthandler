FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /

# Copy project files separately for Docker layer caching
COPY ["src/Api/Api.csproj", "src/Api/"]
COPY ["src/Application/Application.csproj", "src/Application/"]
COPY ["src/Infrastructure/Infrastructure.csproj", "src/Infrastructure/"]
COPY ["src/Domain/Domain.csproj", "src/Domain/"]
COPY ["src/Models/Models.csproj", "src/Models/"]
COPY ["src/Shared/Shared.csproj", "src/Shared/"]

RUN dotnet restore "src/Api/Api.csproj"

# Copy the remaining source files
COPY . .

RUN dotnet publish "src/Api/Api.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "Api.dll"]
