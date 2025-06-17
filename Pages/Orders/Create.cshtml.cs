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

namespace _603Assessment2JBC.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly _603Assessment2JBC.Data.ApplicationDbContext _context;

        public CreateModel(_603Assessment2JBC.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        public SelectList CustomerList { get; set; } = new SelectList(Enumerable.Empty<SelectListItem>());
        public SelectList StockList { get; set; } = new SelectList(Enumerable.Empty<SelectListItem>());
        public SelectList StaffList { get; set; } = new SelectList(Enumerable.Empty<SelectListItem>());

        public async Task<IActionResult> OnGetAsync()
        {
            Order = new Order();

            CustomerList = new SelectList(await _context.Customer.ToListAsync(), "CustomerId", "Name");
            StockList = new SelectList(await _context.Stock.ToListAsync(), "StockId", "ProductName");
            StaffList = new SelectList(await _context.Staff.ToListAsync(), "StaffId", "Name");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Re-initialize dropdowns to prevent null reference on re-render
                CustomerList = new SelectList(await _context.Customer.ToListAsync(), "CustomerId", "Name");
                StockList = new SelectList(await _context.Stock.ToListAsync(), "StockId", "ProductName");
                StaffList = new SelectList(await _context.Staff.ToListAsync(), "StaffId", "Name");

                return Page();
            }

            _context.Order.Add(Order);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
