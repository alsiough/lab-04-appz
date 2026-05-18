using Microsoft.EntityFrameworkCore;
using PlacesApp.DAL.Entities;

namespace PlacesApp.DAL.Context
{
    public class PlacesDbContext : DbContext
    {
        public PlacesDbContext(DbContextOptions<PlacesDbContext> options) : base(options) { }

        public DbSet<Place> Places { get; set; }
        public DbSet<PlaceQuestion> Questions { get; set; }
        public DbSet<User> Users { get; set; }
    }
}