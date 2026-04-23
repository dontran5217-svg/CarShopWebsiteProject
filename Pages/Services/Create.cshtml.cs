using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using CarShopWebsiteProject.Models;

namespace CarShopWebsiteProject.Pages.Services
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
        ViewData["TechnicianId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId");
            return Page();
        }

        [BindProperty]
        public Service Service { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Services.Add(Service);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
