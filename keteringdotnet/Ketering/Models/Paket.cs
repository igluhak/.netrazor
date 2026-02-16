using System.Collections.Generic;

namespace Ketering.Models;

public class Paket
{
    public int Id { get; set; }
    public string? Naziv { get; set; }
    public string? Opis { get; set; }
    public int BrojMenija { get; set; }
    public string? DodatneUsluge { get; set; }

    public ICollection<Meni>? Meniji { get; set; } = new List<Meni>();
}
