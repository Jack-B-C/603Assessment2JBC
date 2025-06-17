using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _603Assessment2JBC.Data;
using _603Assessment2JBC.Models;

namespace _603Assessment2JBC.Pages.Stock
{
    public class DeleteModel : PageModel
    {
        private readonly _603Assessment2JBC.Data.ApplicationDbContext _context;

        public DeleteModel(_603Assessment2JBC.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public _603Assessment2JBC.Models.Stock Stock { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stock = await _context.Stock.FirstOrDefaultAsync(m => m.StockId == id);

            if (stock is not null)
            {
                Stock = stock;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stock = await _context.Stock.FindAsync(id);
            if (stock != null)
            {
                Stock = stock;
                _context.Stock.Remove(Stock);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
