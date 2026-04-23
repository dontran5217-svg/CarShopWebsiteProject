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
    public class IndexModel : PageModel
    {
        private readonly CarShopWebsiteProject.Models.CarShopContext _context;

        public IndexModel(CarShopWebsiteProject.Models.CarShopContext context)
        {
            _context = context;
        }

        public IList<Vehicle> Vehicle { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Vehicle = await _context.Vehicles
                .Include(v => v.Customer).ToListAsync();
        }
    }
}
