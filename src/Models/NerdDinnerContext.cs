using Microsoft.EntityFrameworkCore;

namespace NerdDinner.Models;

public class NerdDinnerContext : DbContext
{
    public NerdDinnerContext(DbContextOptions<NerdDinnerContext> options) : base(options) { }

    public DbSet<Dinner> Dinners => Set<Dinner>();
    public DbSet<RSVP> RSVPs => Set<RSVP>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dinner>()
            .HasMany(d => d.RSVPs)
            .WithOne(r => r.Dinner)
            .HasForeignKey(r => r.DinnerID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
