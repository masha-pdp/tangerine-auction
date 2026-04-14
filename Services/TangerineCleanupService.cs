using Microsoft.EntityFrameworkCore;
using TangerineAuction.Data;
using TangerineAuction.Models.Entities;
namespace TangerineAuction.Services;
public class TangerineCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TangerineCleanupService> _logger;


    public TangerineCleanupService(IServiceProvider serviceProvider, 
                                   ILogger<TangerineCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while(!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            var expiredLots = await db.TangerineLots.Where(t => 
                                            (t.Status == LotStatus.Created || t.Status == LotStatus.Active)
                                         && (t.AuctionEndTime.HasValue && t.AuctionEndTime.Value < DateTime.UtcNow)).ToListAsync();
            foreach(var t in expiredLots)
            {
                if(t.Status == LotStatus.Created)
                {
                    t.Status = LotStatus.Spoiled;
                    _logger.LogInformation($"{t.Id} spoiled"); 
                }
                else if(t.Status == LotStatus.Active)
                {
                    var winnerBid = await db.Bids
                                        .Include(b => b.User)
                                        .Where(b => b.TangerineLotId == t.Id)
                                        .OrderByDescending(b => b.Amount)
                                        .ThenByDescending(b => b.CreatedAt)
                                        .FirstOrDefaultAsync();
                    if (winnerBid != null)
                    {
                        t.Status = LotStatus.Sold;
                        winnerBid.IsWinner = true;
                        var body = $"Поздравляем! Вы выиграли аукцион.\n\n" +
                                   $"Чек:\n" +
                                   $"Лот: {t.Title}\n" +
                                   $"Id лота: {t.Id}\n" +
                                   $"Итоговая ставка: {winnerBid.Amount}\n" +
                                   $"Дата: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";
                        var sub = "Победа в аукционе";
                        _logger.LogInformation($"Lot {t.Id} sold for {winnerBid.Amount}");
                        try
                        {
                            await emailService.SendAsync(
                            winnerBid.User!.Email!,
                            sub, 
                            body, 
                            stoppingToken);
                        _logger.LogInformation($"Sending email {winnerBid.User!.Email!} about victory");
                        }
                        catch(Exception ex)
                        {
                            _logger.LogError(
                            ex,
                            "Failed to send victory email for lot {LotId}",
                            t.Id);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Active lot {Id} has no bids", t.Id);
                    }
                }

            }
            await db.SaveChangesAsync(stoppingToken);
            _logger.LogInformation($"Processed lots count: {expiredLots.Count}");
        }
    }
}
