using Microsoft.EntityFrameworkCore;
using OutdoorAdventure.Domain.Entities;
using System.Collections.Generic;

using System.Reflection.Emit;

namespace OutdoorAdventure.Infrastructure.Persistence
{
    public class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>().HasKey(u => u.Id);
            b.Entity<User>().HasIndex(u => u.Email).IsUnique();

            b.Entity<Booking>().HasKey(x => x.Id);
            b.Entity<Booking>().OwnsOne(x => x.Location);
            b.Entity<Booking>().HasIndex(x => new { x.UserId, x.Date });
        }
    }
}
