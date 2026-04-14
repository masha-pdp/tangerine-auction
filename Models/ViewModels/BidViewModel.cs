using System.ComponentModel.DataAnnotations;
namespace TangerineAuction.Models.ViewModels;

    public class BidViewModel
    {
        public int TangerineLotId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Введенная ставка некорректная.")]
        public int Amount { get; set; }
    }

