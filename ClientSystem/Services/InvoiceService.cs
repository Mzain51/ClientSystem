using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using ClientSystem.Data;
using ClientSystem.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class InvoiceService
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public InvoiceService(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // Returns created Invoice or null if skipped (already exists / inactive / not matching day)
    public async Task<Invoice?> CreateInvoiceForClientAsync(Client client, DateTime targetDateLocal, bool force = false)
    {
        var targetDate = targetDateLocal.Date;

        if (!force)
        {
            // Only generate for clients with explicit "Active" status
            if (string.IsNullOrWhiteSpace(client.Status) || !client.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                return null;

            if (client.DayOfMonth.HasValue && client.DayOfMonth.Value > 0 && client.DayOfMonth.Value != targetDate.Day)
                return null;

            if (client.StartDate.HasValue && targetDate < client.StartDate.Value.Date)
                return null;

            if (client.EndDate.HasValue && targetDate > client.EndDate.Value.Date)
                return null;
        }

        int periodMonth = targetDate.Month;
        int periodYear = targetDate.Year;

        // check duplicate
        var exists = await _db.Invoices.AnyAsync(i =>
            i.ClientId == client.Id && i.PeriodMonth == periodMonth && i.PeriodYear == periodYear);

        if (exists)
            return null;

        // invoice number & seq
        var seq = await _db.Invoices.CountAsync(i => i.PeriodMonth == periodMonth && i.PeriodYear == periodYear) + 1;
        var invoiceNumber = $"INV-{periodYear}{periodMonth:D2}-{seq:D4}";

        var invoice = new Invoice
        {
            ClientId = client.Id,
            GeneratedOn = DateTime.UtcNow,
            PeriodMonth = periodMonth,
            PeriodYear = periodYear,
            InvoiceNumber = invoiceNumber,
            DetailsJson = "{}"
        };

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync(); // get invoice.Id

        // generate PDF bytes using QuestPDF
        byte[] pdfBytes = GenerateInvoicePdf(invoice, client);

        // ensure /wwwroot/invoices exists
        var folder = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "invoices");
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var fileName = $"Invoice_{client.Id}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
        var filePath = Path.Combine(folder, fileName);

        // save PDF here
        await File.WriteAllBytesAsync(filePath, pdfBytes);

        // Save relative path in DB
        invoice.PdfPath = $"/invoices/{fileName}";
        await _db.SaveChangesAsync();

        return invoice;
    }

    public async Task<List<Invoice>> GenerateInvoicesForAllActiveClientsAsync(DateTime targetDateLocal, bool force = false)
    {
        var targetDate = targetDateLocal.Date;

        // get all active clients (make sure query is EF-translatable!)
        var clients = await _db.Clients
            .Where(c => !string.IsNullOrEmpty(c.Status) && c.Status.ToLower() == "active")
            .ToListAsync();

        var generated = new List<Invoice>();

        foreach (var client in clients)
        {
            var invoice = await CreateInvoiceForClientAsync(client, targetDate, force);
            if (invoice != null)
                generated.Add(invoice);
        }

        return generated;
    }

    private byte[] GenerateInvoicePdf(Invoice invoice, Client client)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Text($"Invoice {invoice.InvoiceNumber}")
                    .Bold().FontSize(18);

                page.Content().Column(col =>
                {
                    col.Item().Text($"Client: {client.ClientName}");
                    col.Item().Text($"Salesperson: {client.Salesperson}");
                    col.Item().Text($"Generated On: {invoice.GeneratedOn:dd MMM yyyy}");
                    col.Item().Text($"Period: {invoice.PeriodMonth}/{invoice.PeriodYear}");
                    col.Item().LineHorizontal(1);

                    col.Item().Text("Items:");
                    col.Item().Text("- Service A - $100");
                    col.Item().Text("- Service B - $200");
                    col.Item().Text("Total: $300").SemiBold();
                });

                page.Footer()
                    .AlignCenter()
                    .Text(x => x.Span("Thank you for your business"));
            });
        });

        return doc.GeneratePdf();
    }
}
