using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _603Assessment2JBC.Data;
using _603Assessment2JBC.Models;

namespace _603Assessment2JBC.Pages.Staff
{
    public class IndexModel : PageModel
    {
        private readonly _603Assessment2JBC.Data.ApplicationDbContext _context;

        public IndexModel(_603Assessment2JBC.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<_603Assessment2JBC.Models.Staff> Staff { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Staff = await _context.Staff.ToListAsync();
        }
    }
}
