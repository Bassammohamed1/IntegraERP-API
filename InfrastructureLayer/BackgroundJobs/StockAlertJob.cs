using ApplicationLayer.Features.StockAlerts;
using Microsoft.Extensions.Logging;

namespace InfrastructureLayer.BackgroundJobs
{
    public class StockAlertJob(CheckStockAlerts checkStockAlerts,ILogger<StockAlertJob> logger)
    {
        private readonly CheckStockAlerts _checkStockAlerts = checkStockAlerts;
        private readonly ILogger<StockAlertJob> _logger = logger;

        public async Task Execute()
        {
            _logger.LogInformation($"Stock alert job started at: {DateTime.Now}");

            await _checkStockAlerts.CheckItemsStock();
        }
    }
}
