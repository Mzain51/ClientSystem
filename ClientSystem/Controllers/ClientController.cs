using Microsoft.AspNetCore.Mvc;
using ClientSystem.Data;  
using ClientSystem.Models; 
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ClientSystem.Controllers
{
    public class ClientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // ✅ Get all clients
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _context.Clients.ToListAsync();
            return Json(clients);
        }

        // ✅ Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Client client)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid client data." });

            client.Id = 0; // make sure EF treats it as new
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Client added successfully." });
        }

        // ✅ Update
        [HttpPost]
        public async Task<IActionResult> Update([FromBody] Client client)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid client data." });

            var existing = await _context.Clients.FindAsync(client.Id);
            if (existing == null)
                return Json(new { success = false, message = "Client not found!" });

            // safer update
            existing.Salesperson = client.Salesperson;
            existing.ClientName = client.ClientName;
            existing.Status = client.Status;
            existing.StartDate = client.StartDate;
            existing.EndDate = client.EndDate;
            existing.DayOfMonth = client.DayOfMonth;

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Client updated successfully!" });
        }

        // ✅ Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id) // removed [FromBody]
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return Json(new { success = false, message = "Client not found!" });

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Client deleted successfully!" });
        }
    }
}
