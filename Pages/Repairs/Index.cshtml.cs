using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarShopWebsiteProject.Models;

namespace CarShopWebsiteProject.Pages.Repairs
{
    public class IndexModel : PageModel
    {
        private readonly CarShopWebsiteProject.Models.CarShopContext _context;

        public IndexModel(CarShopWebsiteProject.Models.CarShopContext context)
        {
            _context = context;
        }

        public IList<Repair> Repair { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Repair = await _context.Repairs
                .Include(r => r.Employee)
                .Include(r => r.Service)
                .Include(r => r.Vehicle).ToListAsync();
        }
    }
}
