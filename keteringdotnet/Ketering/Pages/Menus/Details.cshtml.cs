using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ketering.Data;
using Ketering.Models;

namespace Ketering.Pages.Menus;

public class DetailsModel : PageModel
{
    private readonly CateringContext _context;
    public Meni Meni { get; set; }

    public DetailsModel(CateringContext context) => _context = context;

    public async Task OnGetAsync(int id)
    {
        Meni = await _context.Meniji
            .Include(m => m.Paket)
            .FirstOrDefaultAsync(m => m.Id == id);
    }
}
