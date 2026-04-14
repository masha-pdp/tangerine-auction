using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TangerineAuction.Models.Entities;

namespace TangerineAuction.Data;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Bid> Bids { get; set; } = null!;
    public DbSet<TangerineLot> TangerineLots { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    base.OnModelCreating(modelBuilder);

    modelBuilder
        .ApplyConfiguration(new TangerineLotConfig());

        modelBuilder
        .ApplyConfiguration(new BidConfig());
    }
}
