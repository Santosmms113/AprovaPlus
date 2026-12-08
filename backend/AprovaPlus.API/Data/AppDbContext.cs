
using Microsoft.EntityFrameworkCore;

namespace AprovaPlus.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
