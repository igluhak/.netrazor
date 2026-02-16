using Ketering.Models;

namespace Ketering.Data;

public static class DbInitializer
{
    public static void Seed(CateringContext context)
    {
        if (context.Paketi.Any()) return;

        var paketi = new[]
        {
            new Paket { Naziv="Basic", Opis="Osnovni catering", BrojMenija=2, DodatneUsluge="Bez dekoracije" },
            new Paket { Naziv="Premium", Opis="Premium događaji", BrojMenija=4, DodatneUsluge="Dekoracija, osoblje" }
        };

        context.Paketi.AddRange(paketi);
        context.SaveChanges();

        context.Meniji.AddRange(
            new Meni {
                Naziv="Classic Menu",
                Opis="Tradicionalni meni",
                CijenaPoOsobi=25,
                MinimalniBrojOsoba=20,
                Predjelo="Juha",
                GlavnoJelo="Pečenje",
                Desert="Kolač",
                Pice="Sok",
                PaketId=paketi[0].Id
            },
            new Meni {
                Naziv="Luxury Menu",
                Opis="Luksuzni meni",
                CijenaPoOsobi=60,
                MinimalniBrojOsoba=30,
                Predjelo="Losos",
                GlavnoJelo="Biftek",
                Desert="Cheesecake",
                Pice="Vino",
                PaketId=paketi[1].Id
            }
        );

        context.SaveChanges();
    }
}
