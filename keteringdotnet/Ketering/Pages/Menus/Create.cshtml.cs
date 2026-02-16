using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ketering.Models;
using Ketering.Data;
using System.Linq;
using System.Collections.Generic;

namespace Ketering.Pages.Menus
{
    public class CreateModel : PageModel
    {
        private readonly CateringContext _context;

        public CreateModel(CateringContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Meni Meni { get; set; }
        public List<SelectListItem> Paketi { get; set; }

        public void OnGet()
        {
            Paketi = _context.Paketi.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Naziv
            }).ToList();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Paketi = _context.Paketi.Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Naziv
                }).ToList();
                return Page();
            }
            _context.Meniji.Add(Meni);
            _context.SaveChanges();
            return RedirectToPage("/Menus/Index");
        }
    }
}
