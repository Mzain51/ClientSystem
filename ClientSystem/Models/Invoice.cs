// ClientSystem/Models/Invoice.cs
using ClientSystem.Models;

public class Invoice
{
    public int Id { get; set; }

    // FK to Client
    public int ClientId { get; set; }
    public Client Client { get; set; }

    public DateTime GeneratedOn { get; set; }
    public int PeriodMonth { get; set; }
    public int PeriodYear { get; set; }
    public string InvoiceNumber { get; set; }
    public string DetailsJson { get; set; }

    // Where generated PDF is stored (web-relative or absolute)
    public string PdfPath { get; set; }
}
