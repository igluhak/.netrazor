using Microsoft.AspNetCore.Mvc.RazorPages;
using Ketering.Data;
using Ketering.Models;
using Microsoft.EntityFrameworkCore;

namespace Ketering.Pages.Menus;

public class SortedByPriceModel : PageModel
{
    private readonly CateringContext _context;
    public IList<Meni> Meniji { get; set; } = new List<Meni>();

    public SortedByPriceModel(CateringContext context) => _context = context;

    public void OnGet()
    {
        Meniji = _context.Meniji
            .Include(m => m.Paket)
            .OrderBy(m => m.CijenaPoOsobi)
            .ToList();
    }
}
