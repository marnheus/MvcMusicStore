using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace MvcMusicStore.Models
{
    public class MusicStoreEntitiesFactory : IDesignTimeDbContextFactory<MusicStoreEntities>
    {
        public MusicStoreEntities CreateDbContext(string[] args)
        {
            // Build configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Create options builder
            var optionsBuilder = new DbContextOptionsBuilder<MusicStoreEntities>();
            var connectionString = configuration.GetConnectionString("MusicStoreEntities");
            
            optionsBuilder.UseSqlServer(connectionString);

            return new MusicStoreEntities(optionsBuilder.Options);
        }
    }
}
