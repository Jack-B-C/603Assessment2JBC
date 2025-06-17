using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _603Assessment2JBC.Data;
using _603Assessment2JBC.Models;

namespace _603Assessment2JBC.Pages.Stock
{
    public class EditModel : PageModel
    {
        private readonly _603Assessment2JBC.Data.ApplicationDbContext _context;

        public EditModel(_603Assessment2JBC.Data.ApplicationDbContext context)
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
            if (stock == null)
            {
                return NotFound();
            }
            Stock = stock; 
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Stock).State = EntityState.Modified; 

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StockExists(Stock.StockId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool StockExists(Guid id)
        {
            return _context.Stock.Any(e => e.StockId == id);
        }
    }
}
