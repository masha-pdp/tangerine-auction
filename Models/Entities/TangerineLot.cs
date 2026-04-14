using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TangerineAuction.Models.Entities;

public class TangerineLot
{
    public int Id { get; set; } //  Indexed by default
    public string Title { get; set; } = "Tangerine";
    public int StartPrice { get; set; }
    public int CurrentPrice { get; set; }
    public DateTime? AuctionStartTime { get; set; }
    public DateTime? AuctionEndTime { get; set; }
    public LotStatus Status { get; set; }
    public List<Bid> Bids { get; set; } = new();
}

internal class TangerineLotConfig : IEntityTypeConfiguration<TangerineLot>
{
  public void Configure(EntityTypeBuilder<TangerineLot> builder)
  {
    builder.HasIndex(t => t.Status);
    builder.HasIndex(t => t.AuctionEndTime);
    //builder.HasIndex(t => new {t.Status, t.AuctionEndTime});  //  complex index
  }
}  
