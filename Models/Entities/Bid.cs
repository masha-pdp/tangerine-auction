using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace TangerineAuction.Models.Entities;

public class Bid
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public  User User { get; set; } = null!;
    public int Amount {get; set; }
    public int TangerineLotId { get; set; }
    public TangerineLot? Lot { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsWinner { get; set; }
}

internal class BidConfig : IEntityTypeConfiguration<Bid>
{
    public void Configure(EntityTypeBuilder<Bid> builder)
    {
        builder.HasIndex(b => b.TangerineLotId);
    }
}