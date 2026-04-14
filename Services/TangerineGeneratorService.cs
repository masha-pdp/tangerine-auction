using TangerineAuction.Data;
using TangerineAuction.Models.Entities;
namespace TangerineAuction.Services;
public class TangerineGeneratorService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TangerineGeneratorService> _logger;
    private readonly Random _random = new();

    public TangerineGeneratorService(IServiceProvider serviceProvider, ILogger<TangerineGeneratorService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }


//  CancellationSOURCE -> CancellationToken
//  кнопка -> лампочка
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Tangerine generator service started");

        try
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                //stoppingToken.ThrowIfCancellationRequested();

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();            
                var price = _random.Next(100, 501);
                var lot = new TangerineLot
                {
                    StartPrice = price,
                    CurrentPrice = price,
                    AuctionStartTime = DateTime.UtcNow,
                    AuctionEndTime = DateTime.UtcNow.AddMinutes(3),
                    Status = LotStatus.Created
                };
                db.TangerineLots.Add(lot);
                await db.SaveChangesAsync(stoppingToken);
                _logger.LogInformation("New lot created with price {Price}", price);
            }
        }
        catch(OperationCanceledException ex)    //  исключение на CancellationToken cancellation requested
        {
            _logger.LogInformation("Background service stopped: {Message}", ex.Message);
        }
        catch(Exception ex) //  все остальные исключения
        {
            _logger.LogError(ex, "Tangerine generator service error");
        }

        _logger.LogInformation("Tangerine generator service stopped");
    }
}