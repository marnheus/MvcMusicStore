# 🐳 MVC Music Store - Docker Deployment Guide

This guide explains how to run the MVC Music Store application using Docker containers.

## 📋 Prerequisites

- **Docker Desktop** (Windows/Mac) or **Docker Engine** (Linux)
- **Docker Compose** (included with Docker Desktop)
- **Minimum 4GB RAM** allocated to Docker

## 🚀 Quick Start

### Option 1: Using Docker Compose (Recommended)

This will run both the application and SQL Server in containers:

```bash
# Start the application and database
docker-compose up -d

# View logs
docker-compose logs -f web

# Stop the application
docker-compose down
```

Access the application at: **http://localhost:5000**

### Option 2: Build and Run Manually

```bash
# Build the Docker image
docker build -t mvcmusicstore:latest .

# Run SQL Server container
docker run -d \
  --name mvcmusicstore-sql \
  -e "ACCEPT_EULA=Y" \
  -e "SA_PASSWORD=YourStrong@Passw0rd" \
  -p 1433:1433 \
  mcr.microsoft.com/mssql/server:2022-latest

# Run the application
docker run -d \
  --name mvcmusicstore-web \
  -p 5000:8080 \
  -e "ConnectionStrings__MusicStoreEntities=Server=host.docker.internal;Database=MvcMusicStore;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True" \
  mvcmusicstore:latest
```

## 📦 What's Included

The Docker setup includes:

- **Web Application**: ASP.NET Core 10 MVC Music Store
- **SQL Server 2022**: Database server
- **Automatic Migrations**: Database schema created on startup
- **Sample Data**: Pre-seeded with albums, genres, and artists
- **Health Checks**: Ensures SQL Server is ready before starting the app

## 🔧 Configuration

### Environment Variables

You can customize the application using environment variables:

```yaml
environment:
  - ASPNETCORE_ENVIRONMENT=Development  # or Production
  - ASPNETCORE_URLS=http://+:8080
  - ConnectionStrings__MusicStoreEntities=Server=sqlserver;Database=MvcMusicStore;...
```

### Connection String

The default connection string in `docker-compose.yml`:

```
Server=sqlserver;Database=MvcMusicStore;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true
```

**⚠️ Security Note**: Change the SA password in production!

### Ports

- **Application**: `localhost:5000` → Container port `8080`
- **SQL Server**: `localhost:1433` → Container port `1433`

## 🗄️ Database Management

### Access SQL Server

```bash
# Using sqlcmd in the container
docker exec -it mvcmusicstore-sql /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P "YourStrong@Passw0rd"
```

### View Database Data

```sql
USE MvcMusicStore;
SELECT * FROM Albums;
SELECT * FROM Genres;
SELECT * FROM Artists;
```

### Reset Database

```bash
# Stop containers
docker-compose down

# Remove volume (deletes database)
docker volume rm mvcmusicstore_sqlserver-data

# Restart (fresh database)
docker-compose up -d
```

## 📊 Monitoring

### View Application Logs

```bash
# Follow logs in real-time
docker-compose logs -f web

# View last 100 lines
docker-compose logs --tail=100 web
```

### View SQL Server Logs

```bash
docker-compose logs -f sqlserver
```

### Check Container Status

```bash
docker-compose ps
```

## 🔄 Development Workflow

### Rebuild After Code Changes

```bash
# Rebuild and restart
docker-compose up -d --build

# Or manually
docker build -t mvcmusicstore:latest .
docker-compose up -d
```

### Debug in Container

```bash
# Access container shell
docker exec -it mvcmusicstore-web bash

# View environment variables
docker exec mvcmusicstore-web env

# View running processes
docker exec mvcmusicstore-web ps aux
```

## 🚢 Production Deployment

### Build Production Image

```bash
docker build -t mvcmusicstore:1.0.0 .
```

### Tag for Registry

```bash
# Docker Hub
docker tag mvcmusicstore:1.0.0 yourusername/mvcmusicstore:1.0.0
docker push yourusername/mvcmusicstore:1.0.0

# Azure Container Registry
docker tag mvcmusicstore:1.0.0 yourregistry.azurecr.io/mvcmusicstore:1.0.0
docker push yourregistry.azurecr.io/mvcmusicstore:1.0.0
```

### Production Considerations

1. **Use External Database**: Don't run SQL Server in container for production
2. **Use Secrets**: Store passwords in Docker secrets or Azure Key Vault
3. **Use HTTPS**: Configure SSL certificates
4. **Use Health Checks**: Monitor application health
5. **Set Resource Limits**: Configure CPU and memory limits

### Production docker-compose.yml

```yaml
version: '3.8'
services:
  web:
    image: mvcmusicstore:1.0.0
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=https://+:443;http://+:80
    ports:
      - "80:80"
      - "443:443"
    deploy:
      resources:
        limits:
          cpus: '1'
          memory: 512M
        reservations:
          cpus: '0.5'
          memory: 256M
      restart_policy:
        condition: on-failure
        max_attempts: 3
```

## 🐛 Troubleshooting

### Application Won't Start

```bash
# Check logs
docker-compose logs web

# Check if SQL Server is healthy
docker-compose ps sqlserver

# Restart services
docker-compose restart
```

### Database Connection Errors

```bash
# Test SQL Server connection
docker exec mvcmusicstore-sql /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P "YourStrong@Passw0rd" -Q "SELECT 1"

# Check network
docker network inspect mvcmusicstore_musicstore-network
```

### Port Already in Use

```bash
# Change ports in docker-compose.yml
ports:
  - "5001:8080"  # Use different host port
```

### Out of Memory

```bash
# Increase Docker Desktop memory allocation
# Settings → Resources → Memory (increase to 4GB+)
```

## 📝 Common Commands

```bash
# Start containers
docker-compose up -d

# Stop containers
docker-compose down

# View logs
docker-compose logs -f

# Rebuild
docker-compose up -d --build

# Remove everything (including volumes)
docker-compose down -v

# Scale web service (multiple instances)
docker-compose up -d --scale web=3
```

## 🎯 Next Steps

- Deploy to **Azure Container Instances**
- Deploy to **Azure App Service**
- Deploy to **Kubernetes (AKS)**
- Set up **CI/CD Pipeline** with GitHub Actions
- Configure **HTTPS** with Let's Encrypt
- Add **Application Insights** monitoring

## 📚 Additional Resources

- [Docker Documentation](https://docs.docker.com/)
- [ASP.NET Core in Docker](https://docs.microsoft.com/aspnet/core/host-and-deploy/docker/)
- [SQL Server on Linux](https://docs.microsoft.com/sql/linux/)

---

**Built with .NET 10 and containerized for modern deployment** 🐳
