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
    public class DetailsModel : PageModel
    {
        private readonly CarShopWebsiteProject.Models.CarShopContext _context;

        public DetailsModel(CarShopWebsiteProject.Models.CarShopContext context)
        {
            _context = context;
        }

        public Repair Repair { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var repair = await _context.Repairs.FirstOrDefaultAsync(m => m.RepairId == id);

            if (repair is not null)
            {
                Repair = repair;

                return Page();
            }

            return NotFound();
        }
    }
}
