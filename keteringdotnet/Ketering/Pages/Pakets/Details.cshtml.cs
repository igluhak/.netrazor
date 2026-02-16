using Microsoft.AspNetCore.Mvc.RazorPages;
using Ketering.Data;
using Ketering.Models;

namespace Ketering.Pages.Pakets
{
    public class DetailsModel : PageModel
    {
        private readonly CateringContext _context;
        public Paket? Paket { get; set; }

        public DetailsModel(CateringContext context) => _context = context;

        public async Task OnGetAsync(int id)
        {
            Paket = await _context.Paketi.FindAsync(id);
        }
    }
}