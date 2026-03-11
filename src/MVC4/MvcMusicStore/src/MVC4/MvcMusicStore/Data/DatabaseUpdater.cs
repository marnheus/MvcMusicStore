using System.Linq;
using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Models;

namespace MvcMusicStore.Data
{
    public static class DatabaseUpdater
    {
        public static void UpdateAlbumImagePaths(MusicStoreEntities context)
        {
            var albums = context.Albums.ToList();
            
            foreach (var album in albums)
            {
                if (!string.IsNullOrEmpty(album.AlbumArtUrl))
                {
                    // Update old paths to new wwwroot paths
                    album.AlbumArtUrl = album.AlbumArtUrl
                        .Replace("/Content/Images/", "/images/")
                        .Replace("/Images/", "/images/");
                }
            }
            
            context.SaveChanges();
        }
    }
}
