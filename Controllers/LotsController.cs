using Microsoft.AspNetCore.Mvc;
using TangerineAuction.Data;
using TangerineAuction.Models.Entities;
using Microsoft.EntityFrameworkCore;
using TangerineAuction.Models.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using TangerineAuction.Mappers;
using TangerineAuction.Services;


namespace TangerineAuction.Controllers;

public class LotsController : Controller
{
    private readonly ILogger<LotsController> _logger;
    private readonly ApplicationDbContext  _db;
    private readonly  IEmailService  _emailService;

    public LotsController(ILogger<LotsController> logger, 
                        ApplicationDbContext  db,
                        IEmailService  emailService)
    {
        _logger = logger;
        _db = db;
        _emailService = emailService;
    }

    public IActionResult Index()
    {
        var lots = _db.TangerineLots
                .Where(t => t.Status != LotStatus.Sold && t.Status != LotStatus.Spoiled)
                .ToList();
            return View(lots);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> CreateBid(int id)
    {
        var lot = await _db.TangerineLots
                .FirstOrDefaultAsync(l => l.Id == id);

        if(lot == null)
        {
            return NotFound();
        }
        return View(lot);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateBid(BidViewModel bid, CancellationToken cancellationToken)
    {
        var lot = await _db.TangerineLots
                .FirstOrDefaultAsync(l => l.Id == bid.TangerineLotId);
        if(lot == null)
        {
            return NotFound();
        }
        if(!ModelState.IsValid)
        {
            return View(lot);
        }

        if(bid.Amount <= lot.CurrentPrice)
        {
            ModelState.AddModelError("", "Ставка должна быть больше текущей цены.");
            return View(lot);
        }
        if (lot.Status == LotStatus.Sold || lot.Status == LotStatus.Spoiled)
        {
            ModelState.AddModelError("", "Ставка на этот лот недоступна.");
            return View(lot);
        }
        if (lot.AuctionEndTime.HasValue && lot.AuctionEndTime.Value <= DateTime.UtcNow)
        {
            ModelState.AddModelError("", "Аукцион уже завершен.");
            return View(lot);
        }
        
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }
        var previousBid = await _db.Bids
                        .Include(b => b.User)
                        .Include(b => b.Lot)
                        .Where(b => b.TangerineLotId == bid.TangerineLotId)
                        .OrderByDescending(b => b.Amount)
                        .ThenByDescending(b => b.CreatedAt)
                        .FirstOrDefaultAsync();

        var newBid = bid.ToEntity(userId, DateTime.UtcNow);
        _db.Bids.Add(newBid);
        lot.CurrentPrice = bid.Amount;
        lot.Status = LotStatus.Active;
        await _db.SaveChangesAsync();
        if (previousBid != null &&
            previousBid.User != null &&
            previousBid.Lot != null)
        {
        var subject = "Вашу ставку перебили";
        var body =
                "Здравствуйте!\n\n" +
                "К сожалению, вашу ставку перебили.\n\n" +
                $"Лот: {previousBid.Lot.Title}\n" +
                $"Id лота: {previousBid.Lot.Id}\n" +
                $"Ваша ставка: {previousBid.Amount}\n" +
                $"Текущая цена: {newBid.Amount}\n\n" +
                "Вы можете вернуться в аукцион и сделать новую ставку.\n\n" +
                "С уважением,\n" +
                "Tangerine Auction 🍊";
            try
            {
            await _emailService.SendAsync(previousBid.User!.Email!, 
                    subject, 
                    body, 
                    CancellationToken.None);
            _logger.LogInformation($"Sending email {previousBid.User!.Email!} about new bid");      
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Failed to send outbid email for lot {LotId}", lot.Id);
            }
        }
        return RedirectToAction("Index"); 
    }
}
