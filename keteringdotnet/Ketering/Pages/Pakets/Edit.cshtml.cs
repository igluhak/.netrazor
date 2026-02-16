using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ketering.Data;
using Ketering.Models;

namespace Ketering.Pages.Pakets
{
    public class EditModel : PageModel
    {
        private readonly CateringContext _context;

        [BindProperty]
        public Paket? Paket { get; set; }

        public EditModel(CateringContext context) => _context = context;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Paket = await _context.Paketi.FindAsync(id);
            if (Paket == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || Paket == null)
            {
                return Page();
            }

            _context.Attach(Paket).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}