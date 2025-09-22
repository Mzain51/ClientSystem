using ClientSystem.Data;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ✅ QuestPDF License must be set before using it
QuestPDF.Settings.License = LicenseType.Community;


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddHostedService<InvoiceGeneratorService>();
builder.Services.AddHostedService<InvoiceBackgroundService>();  

builder.Services.AddRazorPages();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .EnableSensitiveDataLogging()
);

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var invoiceService = scope.ServiceProvider.GetRequiredService<InvoiceService>();
    await invoiceService.GenerateInvoicesForAllActiveClientsAsync(DateTime.Now);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
