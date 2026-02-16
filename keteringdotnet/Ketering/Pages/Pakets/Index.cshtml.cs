using Microsoft.AspNetCore.Mvc.RazorPages;
using Ketering.Data;
using Ketering.Models;

namespace Ketering.Pages.Pakets;

public class IndexModel : PageModel
{
    private readonly CateringContext _context;
    public IList<Paket> Paketi { get; set; }

    public IndexModel(CateringContext context) => _context = context;

    public void OnGet()
    {
        Paketi = _context.Paketi.ToList();
    }
}
