using Microsoft.EntityFrameworkCore;
using BookingProject.Models;

namespace BookingProject.Data
{
    public class AppDatabase : DbContext
    {
        public AppDatabase(DbContextOptions<AppDatabase> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed initial rooms for testing
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, Name = "101", Type = "Single", IsAvailable = true },
                new Room { Id = 2, Name = "102", Type = "Double", IsAvailable = true },
                new Room { Id = 3, Name = "201", Type = "Suite", IsAvailable = false }
            );
        }
    }
}