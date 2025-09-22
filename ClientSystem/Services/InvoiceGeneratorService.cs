using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using ClientSystem.Data;

public class InvoiceGeneratorService : IHostedService, IDisposable
{
    private Timer? _timer;
    private readonly IServiceProvider _provider;
    private readonly SemaphoreSlim _runLock = new SemaphoreSlim(1, 1);
    private readonly ILogger<InvoiceGeneratorService> _logger;

    public InvoiceGeneratorService(IServiceProvider provider, ILogger<InvoiceGeneratorService> logger)
    {
        _provider = provider;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        // Run immediately, then every 24 hours
        _timer = new Timer(async _ => await DoWorkSafe(), null, TimeSpan.Zero, TimeSpan.FromHours(24));
        _logger.LogInformation("InvoiceGeneratorService started.");
        return Task.CompletedTask;
    }

    private async Task DoWorkSafe()
    {
        if (!await _runLock.WaitAsync(0))
        {
            _logger.LogInformation("Previous invoice run still in progress — skipping.");
            return;
        }

        try
        {
            using var scope = _provider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var invoiceService = scope.ServiceProvider.GetRequiredService<InvoiceService>();

            // --- Timezone handling ---
            TimeZoneInfo tz;
            try { tz = TimeZoneInfo.FindSystemTimeZoneById("Asia/Karachi"); }
            catch { tz = TimeZoneInfo.Local; }

            var today = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;
            _logger.LogInformation("Running invoice generation for {Date}", today);

            // --- Call service to generate invoices for all active clients ---
            await invoiceService.GenerateInvoicesForAllActiveClientsAsync(today, force: false);

            _logger.LogInformation("Invoice generation completed successfully for {Date}", today);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Invoice generation failed.");
        }
        finally
        {
            _runLock.Release();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer?.Change(Timeout.Infinite, 0);
        _logger.LogInformation("InvoiceGeneratorService stopped.");
        return Task.CompletedTask;
    }

    public void Dispose() => _timer?.Dispose();
}
