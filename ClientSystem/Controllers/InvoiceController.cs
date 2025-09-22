using Microsoft.AspNetCore.Mvc;
using ClientSystem.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

[Route("[controller]")]
public class InvoiceController : Controller
{
    private readonly InvoiceService _invoiceService;
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public InvoiceController(InvoiceService invoiceService, ApplicationDbContext db, IWebHostEnvironment env)
    {
        _invoiceService = invoiceService;
        _db = db;
        _env = env;
    }

    [HttpPost("Generate")]
    public async Task<IActionResult> Generate(int clientId)
    {
        Console.WriteLine("🔥 Generate called with clientId=" + clientId);

        if (clientId == 0) 
            return Json(new { success = false, message = "ClientId missing!" });

        var client = await _db.Clients.FindAsync(clientId);
        if (client == null)
            return Json(new { success = false, message = "Client not found!" });

        // ✅ create invoice
        var today = DateTime.UtcNow.Date;
        var invoice = await _invoiceService.CreateInvoiceForClientAsync(client, today, force: true);

        if (invoice == null)
            return Json(new { success = false, message = "Invoice could not be created (maybe already exists)." });

        // ✅ success response
        return Json(new
        {
            success = true,
            invoiceId = invoice.Id,
            pdfUrl = invoice.PdfPath
        });
    }

    // Download PDF
    [HttpGet("Download/{id}")]
    public async Task<IActionResult> Download(int id)
    {
        var inv = await _db.Invoices.FindAsync(id);
        if (inv == null) return NotFound();

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var file = Path.Combine(webRoot, inv.PdfPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (!System.IO.File.Exists(file)) return NotFound();

        var bytes = await System.IO.File.ReadAllBytesAsync(file);
        return File(bytes, "application/pdf", Path.GetFileName(file));
    }


    [HttpGet("TodayGenerated")]
    public async Task<IActionResult> TodayGenerated()
    {
        TimeZoneInfo tz;
        try { tz = TimeZoneInfo.FindSystemTimeZoneById("Asia/Karachi"); }
        catch { tz = TimeZoneInfo.Local; }

        var today = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;

        var invoices = await _db.Invoices
            .Where(i => i.GeneratedOn.Date == today && !string.IsNullOrEmpty(i.PdfPath))
            .Select(i => new { i.Id, i.InvoiceNumber, i.PdfPath })
            .ToListAsync();

        return Json(new { success = true, invoices });
    }


}