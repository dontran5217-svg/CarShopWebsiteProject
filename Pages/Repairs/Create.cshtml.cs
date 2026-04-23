using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using CarShopWebsiteProject.Models;

namespace CarShopWebsiteProject.Pages.Repairs
{
    public class CreateModel : PageModel
    {
        private readonly CarShopWebsiteProject.Models.CarShopContext _context;

        public CreateModel(CarShopWebsiteProject.Models.CarShopContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId");
        ViewData["ServiceId"] = new SelectList(_context.Services, "ServiceId", "ServiceId");
        ViewData["VehicleId"] = new SelectList(_context.Vehicles, "VehicleId", "VehicleId");
            return Page();
        }

        [BindProperty]
        public Repair Repair { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Repairs.Add(Repair);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
