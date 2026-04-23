using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarShopWebsiteProject.Models;

namespace CarShopWebsiteProject.Pages.Transactions
{
    public class DetailsModel : PageModel
    {
        private readonly CarShopWebsiteProject.Models.CarShopContext _context;

        public DetailsModel(CarShopWebsiteProject.Models.CarShopContext context)
        {
            _context = context;
        }

        public Transaction Transaction { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions.FirstOrDefaultAsync(m => m.TransactionId == id);

            if (transaction is not null)
            {
                Transaction = transaction;

                return Page();
            }

            return NotFound();
        }
    }
}
