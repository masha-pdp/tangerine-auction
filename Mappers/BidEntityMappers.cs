using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TangerineAuction.Models.Entities;
using TangerineAuction.Models.ViewModels;

namespace TangerineAuction.Mappers
{
    static class BidEntityMappers
    {
        public static Bid ToEntity(this BidViewModel viewModel, string userId, DateTime dateTime)
            => new Bid
            {
                UserId = userId,
                Amount = viewModel.Amount,
                TangerineLotId = viewModel.TangerineLotId, 
                CreatedAt = dateTime,
            };

        //  обратно во вью-модель, если понадобится
        //public static BidViewModel ToViewModel(this Bid bid)
        //=> ...
    }
}