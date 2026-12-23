using ApplicationLayer.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace InfrastructureLayer.BackgroundJobs
{
    public class InvoiceDueDateJob(ISalesInvoicesService salesInvoicesService, ILogger<InvoiceDueDateJob> logger)
    {
        private readonly ISalesInvoicesService _salesInvoicesService = salesInvoicesService;
        private readonly ILogger<InvoiceDueDateJob> _logger = logger;

        public async Task Execute()
        {
            _logger.LogInformation($"Invoice due date job started at: {DateTime.Now}");

            await _salesInvoicesService.CheckInvoicesDueDate();
        }
    }
}
