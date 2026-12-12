using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Data
{
    public class GymContext : DbContext
    {
        public GymContext(DbContextOptions<GymContext> options) : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<FitnessClass> FitnessClasses { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Trainer> Trainers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Membership>()
                .Property(m => m.Price)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.MemberId, b.FitnessClassId })
                .IsUnique();

            // Seed data Membership Tiers
            modelBuilder.Entity<Membership>().HasData(
                new Membership
                {
                    MembershipId = 1,
                    Tier = "Bronze",
                    Price = 25.00m
                },
                new Membership
                {
                    MembershipId = 2,
                    Tier = "Silver",
                    Price = 40.00m
                },
                new Membership
                {
                    MembershipId = 3,
                    Tier = "Gold",
                    Price = 60.00m
                }
                );
        }
    }
}
