# 1) BUILD: compile the code
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Core_Layer/Core_Layer.csproj                     Core_Layer/
COPY Application_Layer/Application_Layer.csproj       Application_Layer/
COPY Infrastructure_Layer/Infrastructure_Layer.csproj Infrastructure_Layer/
COPY ChatXWebApp/ChatXWebApp.csproj                   ChatXWebApp/
RUN dotnet restore ChatXWebApp/ChatXWebApp.csproj

COPY . .
RUN dotnet publish ChatXWebApp/ChatXWebApp.csproj -c Release -o /app/publish --no-restore

# 2) RUN: small image that only runs the app
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-10000} dotnet ChatXWebApp.dll"]