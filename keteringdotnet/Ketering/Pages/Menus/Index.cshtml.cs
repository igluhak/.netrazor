using Microsoft.AspNetCore.Mvc.RazorPages;
using Ketering.Data;
using Ketering.Models;
using System.Collections.Generic;
using System.Linq;

namespace Ketering.Pages.Menus
{
    public class IndexModel : PageModel
    {
        private readonly CateringContext _context;
        public IList<Meni> Meniji { get; set; } = new List<Meni>();

        public IndexModel(CateringContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            Meniji = _context.Meniji.ToList();
        }
    }
}
