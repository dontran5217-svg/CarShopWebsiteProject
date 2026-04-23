using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarShopWebsiteProject.Models;

namespace CarShopWebsiteProject.Pages.Services
{
    public class IndexModel : PageModel
    {
        private readonly CarShopWebsiteProject.Models.CarShopContext _context;

        public IndexModel(CarShopWebsiteProject.Models.CarShopContext context)
        {
            _context = context;
        }

        public IList<Service> Service { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Service = await _context.Services
                .Include(s => s.Technician).ToListAsync();
        }
    }
}
