using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ketering.Data;
using Ketering.Models;

namespace Ketering.Pages.Menus;

public class EditModel : PageModel
{
    private readonly CateringContext _context;

    [BindProperty]
    public Meni Meni { get; set; }

    public EditModel(CateringContext context) => _context = context;

    public async Task OnGetAsync(int id)
    {
        Meni = await _context.Meniji.FindAsync(id);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        _context.Attach(Meni).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
