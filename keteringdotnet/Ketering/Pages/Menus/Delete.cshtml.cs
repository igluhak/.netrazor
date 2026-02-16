using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ketering.Data;
using Ketering.Models;

namespace Ketering.Pages.Menus;

public class DeleteModel : PageModel
{
    private readonly CateringContext _context;
    public Meni? Meni { get; set; }

    public DeleteModel(CateringContext context) => _context = context;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Meni = await _context.Meniji.FindAsync(id);
        
        if (Meni == null)
        {
            return NotFound();
        }
        
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var meni = await _context.Meniji.FindAsync(id);
        
        if (meni != null)
        {
            _context.Meniji.Remove(meni);
            await _context.SaveChangesAsync();
        }
        
        return RedirectToPage("Index");
    }
}
