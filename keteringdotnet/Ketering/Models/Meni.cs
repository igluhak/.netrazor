namespace Ketering.Models;

public class Meni
{
    public int Id { get; set; }
    public string? Naziv { get; set; }
    public string? Opis { get; set; }
    public decimal CijenaPoOsobi { get; set; }
    public int MinimalniBrojOsoba { get; set; }
    public string? Predjelo { get; set; }
    public string? GlavnoJelo { get; set; }
    public string? Desert { get; set; }
    public string? Pice { get; set; }

    public int? PaketId { get; set; }  
    public Paket? Paket { get; set; }
}
