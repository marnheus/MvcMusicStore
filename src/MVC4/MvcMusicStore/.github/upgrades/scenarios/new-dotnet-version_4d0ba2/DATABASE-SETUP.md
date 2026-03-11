# Database Connection Troubleshooting Guide

## Issue Fixed
**Error:** `System.InvalidOperationException: 'The ConnectionString property has not been initialized.'`

**Root Cause:** The parameterless constructor in `MusicStoreEntities` was interfering with dependency injection, causing the DbContext to be instantiated without the connection string from `appsettings.json`.

## Solution Applied

### 1. Removed Parameterless Constructor
The `MusicStoreEntities` class now only has the constructor that accepts `DbContextOptions`:

```csharp
public MusicStoreEntities(DbContextOptions<MusicStoreEntities> options)
    : base(options)
{
}
```

### 2. Created Design-Time DbContext Factory
Added `MusicStoreEntitiesFactory.cs` to support EF Core tools (migrations) without needing a parameterless constructor:

```csharp
public class MusicStoreEntitiesFactory : IDesignTimeDbContextFactory<MusicStoreEntities>
{
    public MusicStoreEntities CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<MusicStoreEntities>();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("MusicStoreEntities"));

        return new MusicStoreEntities(optionsBuilder.Options);
    }
}
```

### 3. Removed OnConfiguring Override
The `OnConfiguring` method has been removed since configuration is now handled through dependency injection in `Program.cs`.

## How to Run the Application

### Option 1: Visual Studio
1. Open the solution in Visual Studio
2. Press **F5** or click **Start Debugging**
3. The browser should open to `https://localhost:5001`

### Option 2: Command Line
```bash
cd C:\Repos\samples\MvcMusicStore\src\MVC4\MvcMusicStore
dotnet run
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### Option 3: Build and Run Separately
```bash
# Build
dotnet build

# Run (without rebuilding)
dotnet run --no-build
```

## Verify Database Connection

### Check if Database Exists
```bash
sqlcmd -S "(localdb)\mssqllocaldb" -Q "SELECT name FROM sys.databases WHERE name = 'MvcMusicStore'"
```

### View Seeded Data
```bash
sqlcmd -S "(localdb)\mssqllocaldb" -d MvcMusicStore -Q "SELECT TOP 5 Title, Price FROM Albums"
```

## Connection String Location

The connection string is defined in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "MusicStoreEntities": "Server=(localdb)\\mssqllocaldb;Database=MvcMusicStore;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

## Common Issues and Solutions

### Issue 1: "Cannot find database 'MvcMusicStore'"
**Solution:** Run migrations to create the database
```bash
dotnet ef database update --context MusicStoreEntities
```

### Issue 2: "LocalDB is not installed"
**Solution:** Install SQL Server LocalDB
- Download from: https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb
- Or use full SQL Server connection string in appsettings.json

### Issue 3: "Cannot create migrations"
**Solution:** Use the DbContextFactory
```bash
dotnet ef migrations add MigrationName --context MusicStoreEntities
```

The `MusicStoreEntitiesFactory` will automatically be used by EF Core tools.

### Issue 4: Still getting connection string error
**Checklist:**
1. ✅ Ensure `appsettings.json` exists in the project root
2. ✅ Verify the file is marked as "Copy if newer" (automatic with SDK projects)
3. ✅ Check that the connection string name matches: "MusicStoreEntities"
4. ✅ Restart the application after making changes
5. ✅ Clear bin/obj folders and rebuild:
   ```bash
   dotnet clean
   dotnet build
   ```

## Testing the Application

### 1. Home Page
Navigate to: `https://localhost:5001`

Should display: Top 6 selling albums

### 2. Browse by Genre
Navigate to: `https://localhost:5001/Store`

Should display: List of all genres

### 3. Album Details
Navigate to: `https://localhost:5001/Store/Browse?genre=Rock`

Should display: Rock albums

### 4. Shopping Cart
Navigate to: `https://localhost:5001/ShoppingCart`

Should display: Empty cart (initially)

## Database Schema

The database contains these tables:

- **Albums** - Album information (Title, Price, AlbumArtUrl)
- **Artists** - Artist names
- **Genres** - Music genres with descriptions
- **Carts** - Shopping cart items
- **Orders** - Customer orders
- **OrderDetails** - Line items for orders

All relationships and foreign keys are properly configured via Entity Framework Core.

## Logging

To see detailed SQL queries and connection information, update `appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information",
      "Microsoft.EntityFrameworkCore.Infrastructure": "Information"
    }
  }
}
```

Then run with:
```bash
dotnet run --environment Development
```

## Next Steps

Now that the connection is working:

1. ✅ Browse albums by genre
2. ✅ View album details
3. ✅ Add items to cart
4. ⚠️ Implement View Components (for cart summary and genre menu)
5. ⚠️ Implement authentication (if needed)

---

**Last Updated:** After fixing connection string initialization issue
**Status:** ✅ Database connected and seeded
**Build:** ✅ Successful
