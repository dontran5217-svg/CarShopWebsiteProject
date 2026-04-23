using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using CarShopWebsiteProject.Models;

namespace CarShopWebsiteProject.Pages.Transactions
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
        ViewData["RepairId"] = new SelectList(_context.Repairs, "RepairId", "RepairId");
            return Page();
        }

        [BindProperty]
        public Transaction Transaction { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Transactions.Add(Transaction);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
