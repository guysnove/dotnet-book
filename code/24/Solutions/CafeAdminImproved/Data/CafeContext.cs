using CafeAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeAdmin.Data;

public class CafeContext : DbContext
{
    public CafeContext(DbContextOptions<CafeContext> options) : base(options)
    {
    }

    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
}
