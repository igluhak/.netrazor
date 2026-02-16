using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ketering.Models;
using Ketering.Data;

namespace Ketering.Pages.Pakets
{
    public class CreateModel : PageModel
    {
        private readonly CateringContext _context;

        public CreateModel(CateringContext context)
        {
            _context = context;
        }

        [BindProperty] // automatski veže podatke iz forme na ovaj property
        public Paket? Paket { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid || Paket == null)
            {
                return Page();
            }

            _context.Paketi.Add(Paket);
            _context.SaveChanges();
            return RedirectToPage("./Index");
        }
    }
}