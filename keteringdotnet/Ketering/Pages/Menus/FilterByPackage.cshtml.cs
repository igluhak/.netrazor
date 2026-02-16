using Microsoft.AspNetCore.Mvc.RazorPages;
using Ketering.Data;
using Ketering.Models;
using Microsoft.EntityFrameworkCore;

namespace Ketering.Pages.Menus;

public class FilterByPackageModel : PageModel
{
    private readonly CateringContext _context;
    public IList<Meni> Meniji { get; set; } = new List<Meni>();
    public IList<Paket> Paketi { get; set; } = new List<Paket>();
    public int? SelectedPaketId { get; set; }

    public FilterByPackageModel(CateringContext context) => _context = context;

    public void OnGet(int? paketId)
    {
        Paketi = _context.Paketi.ToList();
        
        if (paketId.HasValue)
        {
            SelectedPaketId = paketId;
            Meniji = _context.Meniji
                .Include(m => m.Paket)
                .Where(m => m.PaketId == paketId)
                .ToList();
        }
    }
}
