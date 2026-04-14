using Microsoft.AspNetCore.Identity;


namespace TangerineAuction.Models.Entities;
    public class User : IdentityUser
    {
        public List<Bid> Bids { get; set; } = new();
    }