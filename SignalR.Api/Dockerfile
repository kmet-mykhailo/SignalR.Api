# 1. Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy csproj and restore
COPY *.csproj ./
RUN dotnet restore

# Copy all files and build the project in 
COPY . ./
RUN dotnet build -c Release -o build-folder

# Create publish for the project
RUN dotnet publish -c Release -o publish-folder

# 2. Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish-folder .

# Expose port and set entrypoint
EXPOSE 8080
ENTRYPOINT ["dotnet", "SignalR.Api.dll"]