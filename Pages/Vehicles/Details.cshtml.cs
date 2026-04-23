using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarShopWebsiteProject.Models;

namespace CarShopWebsiteProject.Pages.Vehicles
{
    public class DetailsModel : PageModel
    {
        private readonly CarShopWebsiteProject.Models.CarShopContext _context;

        public DetailsModel(CarShopWebsiteProject.Models.CarShopContext context)
        {
            _context = context;
        }

        public Vehicle Vehicle { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles.FirstOrDefaultAsync(m => m.VehicleId == id);

            if (vehicle is not null)
            {
                Vehicle = vehicle;

                return Page();
            }

            return NotFound();
        }
    }
}
