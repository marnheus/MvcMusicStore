# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY ["src/MVC4/MvcMusicStore/MvcMusicStore.csproj", "MvcMusicStore/"]
RUN dotnet restore "MvcMusicStore/MvcMusicStore.csproj"

# Copy all source files
COPY src/MVC4/MvcMusicStore/. MvcMusicStore/

# Build the application
WORKDIR "/src/MvcMusicStore"
RUN dotnet build "MvcMusicStore.csproj" -c Release -o /app/build

# Publish Stage
FROM build AS publish
RUN dotnet publish "MvcMusicStore.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Install SQL Server tools for migrations (optional)
# RUN apt-get update && apt-get install -y curl apt-transport-https \
#     && curl https://packages.microsoft.com/keys/microsoft.asc | apt-key add - \
#     && curl https://packages.microsoft.com/config/debian/11/prod.list > /etc/apt/sources.list.d/mssql-release.list \
#     && apt-get update \
#     && ACCEPT_EULA=Y apt-get install -y mssql-tools unixodbc-dev \
#     && rm -rf /var/lib/apt/lists/*

# Copy published files
COPY --from=publish /app/publish .

# Expose ports
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Entry point
ENTRYPOINT ["dotnet", "MvcMusicStore.dll"]
