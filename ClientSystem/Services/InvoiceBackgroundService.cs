using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;

public class InvoiceBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public InvoiceBackgroundService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;

            // Run only once a day at 9 AM (example)
            if (now.Hour == 9 && now.Minute == 0)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var invoiceService = scope.ServiceProvider.GetRequiredService<InvoiceService>();
                    await invoiceService.GenerateInvoicesForAllActiveClientsAsync(now);
                }

                // wait 1 minute to avoid multiple triggers in the same minute
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }

            // check every 30s
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
