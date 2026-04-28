using Microsoft.EntityFrameworkCore;
using Trail_B.Models;

namespace Trail_B.Context
{
    public class My_Context : DbContext
    {
        public My_Context(DbContextOptions<My_Context> options) : base(options) { }
        public DbSet<User> users { get; set; }
        public DbSet<Driver> drivers { get; set; }
        public DbSet<VehicleType> vehicleTypes { get; set; }
        public DbSet<Ride> rides { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ride>()
                .HasOne(o => o.User)
                .WithMany(o => o.rides)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ride>()
                .HasOne(o => o.Driver)
                .WithMany(o => o.rides)
                .HasForeignKey(o => o.DriverId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ride>()
                .HasOne(o => o.VehicleType)
                .WithMany(o => o.rides)
                .HasForeignKey(o => o.VehicleTypeId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
