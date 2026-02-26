# Étape 1 : Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copier csproj et restaurer les dépendances
COPY *.csproj ./
RUN dotnet restore

# Copier tout le projet et publier
COPY . ./
RUN dotnet publish -c Release -o out

# Étape 2 : Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .

# Expose le port pour Render
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Commande pour lancer l'API
ENTRYPOINT ["dotnet", "DailyPuzzleAPI.dll"]