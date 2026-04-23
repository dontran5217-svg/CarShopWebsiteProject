using CarShopWebsiteProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShopWebsite.Pages
{
    public class IndexModel : PageModel
    {
        private readonly CarShopContext _context;

        public IndexModel(CarShopContext context)
        {
            _context = context;
        }

        public int TotalCustomers { get; set; }
        public int TotalVehicles { get; set; }
        public int TotalRepairs { get; set; }
        public int TotalAppointments { get; set; }

        public void OnGet()
        {
            TotalCustomers = _context.Customers.Count();
            TotalVehicles = _context.Vehicles.Count();
            TotalRepairs = _context.Repairs.Count();
            TotalAppointments = _context.Appointments.Count();
        }
    }
}
