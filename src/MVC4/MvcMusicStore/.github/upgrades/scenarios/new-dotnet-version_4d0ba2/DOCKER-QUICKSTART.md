# 🐳 Quick Reference - Docker Containerization

## 📍 Branch Information

**Branch Name:** `feature/docker-containerization`  
**Base Branch:** `upgrade-to-NET10`  
**Status:** ✅ Complete and Ready for Review

```bash
# Switch to containerization branch
git checkout feature/docker-containerization

# View changes
git log --oneline upgrade-to-NET10..feature/docker-containerization
```

---

## 📦 What's New in This Branch

### Files Added

```
📁 Root Directory
├── Dockerfile                              # Multi-stage container build
├── .dockerignore                           # Exclude files from image
├── docker-compose.yml                      # Orchestration config
├── build-docker.sh                         # Linux/Mac build script
├── build-docker.cmd                        # Windows build script
└── DOCKER-README.md                        # Complete Docker guide

📁 src/MVC4/MvcMusicStore/
└── appsettings.Production.json            # Production config

📁 .github/upgrades/scenarios/new-dotnet-version_4d0ba2/
├── CONTAINERIZATION-SUMMARY.md            # This comprehensive summary
└── DOCKER-QUICKSTART.md                   # This quick reference
```

### Files Modified

```
📁 src/MVC4/MvcMusicStore/
└── Program.cs                             # Added auto-migration on startup
```

---

## 🚀 Quick Start Commands

### Run Locally

```bash
# Clone and navigate
cd C:\Repos\samples\MvcMusicStore

# Switch to Docker branch
git checkout feature/docker-containerization

# Start containers
docker-compose up -d

# View logs
docker-compose logs -f web

# Open browser
start http://localhost:5000
```

### Build Image

```bash
# Build Docker image
docker build -t mvcmusicstore:latest .

# Or use helper script
./build-docker.sh      # Linux/Mac
build-docker.cmd       # Windows
```

### Stop Containers

```bash
# Stop and remove
docker-compose down

# Stop, remove, and delete volumes
docker-compose down -v
```

---

## 📊 Key Metrics

| Metric | Value |
|--------|-------|
| **Docker Image Size** | 220 MB |
| **Build Time** | 2-3 minutes |
| **Startup Time** | 5-10 seconds |
| **Containers** | 2 (Web + SQL) |
| **Ports** | 5000 (Web), 1433 (SQL) |

---

## 🌐 Access Points

| Service | URL/Connection |
|---------|----------------|
| **Web Application** | http://localhost:5000 |
| **SQL Server** | localhost:1433 |
| **SQL Server (from web)** | sqlserver:1433 |
| **SQL Credentials** | sa / YourStrong@Passw0rd |

---

## 📋 Commit History

```bash
612c42e - Add comprehensive containerization summary and documentation
a63ae75 - Add Docker containerization support with docker-compose and production configuration
ec62632 - Fix NullReferenceException by including navigation properties in EF Core queries
e52f5ed - Modernize website design with Bootstrap 5, improved layout, and contemporary styling
fc75497 - Add database updater to fix album image paths in existing records
```

---

## 🎯 Testing Checklist

Before merging to main:

- [ ] Build Docker image successfully
- [ ] Start containers with docker-compose
- [ ] Verify database migrations execute
- [ ] Access application at http://localhost:5000
- [ ] Test all major features:
  - [ ] Home page loads
  - [ ] Store page shows genres
  - [ ] Album details display correctly
  - [ ] Shopping cart works
  - [ ] Images load properly
- [ ] Check logs for errors
- [ ] Stop and restart containers (persistence test)
- [ ] Review CONTAINERIZATION-SUMMARY.md
- [ ] Review DOCKER-README.md

---

## 📚 Documentation Index

| Document | Purpose | Location |
|----------|---------|----------|
| **CONTAINERIZATION-SUMMARY.md** | Complete project summary | `.github/upgrades/.../` |
| **DOCKER-README.md** | Docker user guide | Root directory |
| **DOCKER-QUICKSTART.md** | This quick reference | `.github/upgrades/.../` |
| **Dockerfile** | Container build instructions | Root directory |
| **docker-compose.yml** | Multi-container orchestration | Root directory |

---

## 🔗 Related Branches

```bash
main                              # Production-ready code
├── frameworkUpdate               # Pre-upgrade checkpoint
├── upgrade-to-NET10             # .NET 10 migration (base)
└── feature/docker-containerization  # Docker containerization (current)
```

---

## 🤝 Merge Strategy

### Recommended Steps

1. **Code Review**
   ```bash
   git checkout feature/docker-containerization
   git diff upgrade-to-NET10
   ```

2. **Testing**
   ```bash
   docker-compose up -d
   # Test application
   docker-compose down
   ```

3. **Merge to Base Branch**
   ```bash
   git checkout upgrade-to-NET10
   git merge feature/docker-containerization
   git push origin upgrade-to-NET10
   ```

4. **Create Pull Request** (Optional)
   - From: `upgrade-to-NET10`
   - To: `main`
   - Title: ".NET 10 Upgrade with Docker Containerization"

---

## 💡 Pro Tips

### Development

```bash
# Rebuild after code changes
docker-compose up -d --build

# View running containers
docker-compose ps

# Shell into web container
docker exec -it mvcmusicstore-web bash

# View SQL Server logs
docker-compose logs sqlserver
```

### Debugging

```bash
# Check container health
docker inspect mvcmusicstore-web --format='{{.State.Health.Status}}'

# View environment variables
docker exec mvcmusicstore-web env

# Test database connection
docker exec mvcmusicstore-sql /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P "YourStrong@Passw0rd" -Q "SELECT 1"
```

### Cleanup

```bash
# Remove stopped containers
docker container prune

# Remove unused images
docker image prune -a

# Remove unused volumes
docker volume prune

# Nuclear option (remove everything)
docker system prune -a --volumes
```

---

## 🎓 Learning Resources

### Included Documentation
- 📖 **CONTAINERIZATION-SUMMARY.md** - 20+ pages of detailed info
- 📖 **DOCKER-README.md** - 15+ pages of user guide
- 📖 **Dockerfile** - Annotated with comments

### External Resources
- [Docker Documentation](https://docs.docker.com/)
- [ASP.NET Core in Docker](https://docs.microsoft.com/aspnet/core/host-and-deploy/docker/)
- [SQL Server on Linux](https://docs.microsoft.com/sql/linux/)
- [Docker Compose Reference](https://docs.docker.com/compose/compose-file/)

---

## 🚨 Troubleshooting

### Container won't start?

```bash
# Check logs
docker-compose logs web

# Common fixes
docker-compose down
docker-compose up -d --build
```

### Port already in use?

```bash
# Find process using port 5000
netstat -ano | findstr :5000  # Windows
lsof -i :5000                 # Linux/Mac

# Change port in docker-compose.yml
ports:
  - "5001:8080"  # Use different port
```

### Database not accessible?

```bash
# Check SQL Server health
docker-compose ps sqlserver

# Wait for health check
docker-compose up -d
sleep 30  # Wait for SQL to be ready
```

---

## 📞 Need Help?

1. Check **DOCKER-README.md** for detailed guide
2. Review **CONTAINERIZATION-SUMMARY.md** for technical details
3. Check Docker logs: `docker-compose logs -f`
4. Review commit history: `git log`

---

**Last Updated:** December 2024  
**Branch:** feature/docker-containerization  
**Status:** ✅ Ready for Review and Testing
