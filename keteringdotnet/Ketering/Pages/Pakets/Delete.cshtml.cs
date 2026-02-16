using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ketering.Data;
using Ketering.Models;

namespace Ketering.Pages.Pakets
{
    public class DeleteModel : PageModel
    {
        private readonly CateringContext _context;
        
        [BindProperty]
        public Paket? Paket { get; set; }
        
        public int RelatedMenuCount { get; set; }

        public DeleteModel(CateringContext context) => _context = context;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Paket = await _context.Paketi
                .Include(p => p.Meniji)
                .FirstOrDefaultAsync(p => p.Id == id);
                
            if (Paket == null)
            {
                return NotFound();
            }
            
            RelatedMenuCount = Paket.Meniji?.Count ?? 0;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var paket = await _context.Paketi
                .Include(p => p.Meniji)
                .FirstOrDefaultAsync(p => p.Id == id);
                
            if (paket != null)
            {
                // Ukloni referencu na paket iz svih povezanih menija
                if (paket.Meniji != null)
                {
                    foreach (var meni in paket.Meniji)
                    {
                        meni.PaketId = null;
                    }
                }
                
                _context.Paketi.Remove(paket);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("./Index");
        }
    }
}