using Microsoft.EntityFrameworkCore;
using DSW_3P_PR01.Models;

namespace DSW_3P_PR01.Data;

public class PostgreSQLDbContext : DbContext
{
    public PostgreSQLDbContext(
        DbContextOptions<PostgreSQLDbContext> options
    ) : base(options)
    { 
    }

    public DbSet<Mision> Misiones => Set<Mision>(); 
}
