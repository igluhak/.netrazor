using Microsoft.EntityFrameworkCore;
using Ketering.Models;

namespace Ketering.Data;

public class CateringContext : DbContext
{
    public CateringContext(DbContextOptions<CateringContext> options)
        : base(options) { }

    public DbSet<Meni> Meniji { get; set; }
    public DbSet<Paket> Paketi { get; set; }
}
