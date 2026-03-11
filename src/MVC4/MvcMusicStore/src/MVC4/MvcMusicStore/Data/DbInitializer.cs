using System.Linq;
using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Models;

namespace MvcMusicStore.Data
{
    public static class DbInitializer
    {
        public static void Initialize(MusicStoreEntities context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if already seeded
            if (context.Genres.Any())
            {
                return; // DB has been seeded
            }

            // Seed Genres
            var genres = new Genre[]
            {
                new Genre { Name = "Rock", Description = "Rock music" },
                new Genre { Name = "Jazz", Description = "Jazz music" },
                new Genre { Name = "Metal", Description = "Metal music" },
                new Genre { Name = "Alternative", Description = "Alternative music" },
                new Genre { Name = "Disco", Description = "Disco music" },
                new Genre { Name = "Blues", Description = "Blues music" },
                new Genre { Name = "Latin", Description = "Latin music" },
                new Genre { Name = "Reggae", Description = "Reggae music" },
                new Genre { Name = "Pop", Description = "Pop music" },
                new Genre { Name = "Classical", Description = "Classical music" }
            };
            context.Genres.AddRange(genres);
            context.SaveChanges();

            // Seed Artists
            var artists = new Artist[]
            {
                new Artist { Name = "AC/DC" },
                new Artist { Name = "Accept" },
                new Artist { Name = "Aerosmith" },
                new Artist { Name = "Alanis Morissette" },
                new Artist { Name = "Alice In Chains" },
                new Artist { Name = "Audioslave" },
                new Artist { Name = "BackBeat" },
                new Artist { Name = "Billy Cobham" },
                new Artist { Name = "Black Label Society" },
                new Artist { Name = "Black Sabbath" },
                new Artist { Name = "Body Count" },
                new Artist { Name = "Bruce Dickinson" },
                new Artist { Name = "Buddy Guy" },
                new Artist { Name = "Caetano Veloso" },
                new Artist { Name = "Chico Buarque" },
                new Artist { Name = "Deep Purple" },
                new Artist { Name = "Def Leppard" },
                new Artist { Name = "Eric Clapton" },
                new Artist { Name = "Faith No More" },
                new Artist { Name = "Foo Fighters" }
            };
            context.Artists.AddRange(artists);
            context.SaveChanges();

            // Seed Albums
            var albums = new Album[]
            {
                new Album
                {
                    Title = "For Those About To Rock We Salute You",
                    GenreId = genres.Single(g => g.Name == "Rock").GenreId,
                    ArtistId = artists.Single(a => a.Name == "AC/DC").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                },
                new Album
                {
                    Title = "Let There Be Rock",
                    GenreId = genres.Single(g => g.Name == "Rock").GenreId,
                    ArtistId = artists.Single(a => a.Name == "AC/DC").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                },
                new Album
                {
                    Title = "Balls to the Wall",
                    GenreId = genres.Single(g => g.Name == "Rock").GenreId,
                    ArtistId = artists.Single(a => a.Name == "Accept").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                },
                new Album
                {
                    Title = "Big Ones",
                    GenreId = genres.Single(g => g.Name == "Rock").GenreId,
                    ArtistId = artists.Single(a => a.Name == "Aerosmith").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                },
                new Album
                {
                    Title = "Jagged Little Pill",
                    GenreId = genres.Single(g => g.Name == "Alternative").GenreId,
                    ArtistId = artists.Single(a => a.Name == "Alanis Morissette").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                },
                new Album
                {
                    Title = "Facelift",
                    GenreId = genres.Single(g => g.Name == "Alternative").GenreId,
                    ArtistId = artists.Single(a => a.Name == "Alice In Chains").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                },
                new Album
                {
                    Title = "Audioslave",
                    GenreId = genres.Single(g => g.Name == "Alternative").GenreId,
                    ArtistId = artists.Single(a => a.Name == "Audioslave").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                },
                new Album
                {
                    Title = "In Step",
                    GenreId = genres.Single(g => g.Name == "Blues").GenreId,
                    ArtistId = artists.Single(a => a.Name == "Eric Clapton").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                },
                new Album
                {
                    Title = "Black Sabbath",
                    GenreId = genres.Single(g => g.Name == "Metal").GenreId,
                    ArtistId = artists.Single(a => a.Name == "Black Sabbath").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                },
                new Album
                {
                    Title = "The Colour And The Shape",
                    GenreId = genres.Single(g => g.Name == "Rock").GenreId,
                    ArtistId = artists.Single(a => a.Name == "Foo Fighters").ArtistId,
                    Price = 8.99M,
                    AlbumArtUrl = "/Content/Images/placeholder.png"
                }
            };
            context.Albums.AddRange(albums);
            context.SaveChanges();
        }
    }
}
