using Microsoft.EntityFrameworkCore;
using PSSMS.Models;

namespace PSSMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Subscription> Subscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Subscription>()
                .HasIndex(s => s.SubscriptionId)
                .IsUnique();

            builder.Entity<Subscription>()
                .HasIndex(s => s.UserEmail);

            builder.Entity<Subscription>()
                .HasIndex(s => s.Status);
        }
    }
}
