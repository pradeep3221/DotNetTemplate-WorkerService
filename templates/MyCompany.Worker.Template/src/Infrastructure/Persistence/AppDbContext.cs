#if (UseDatabase)
using Microsoft.EntityFrameworkCore;
using WorkerService.Domain.Models;

namespace WorkerService.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<MyEntity> Entities => Set<MyEntity>();
}
#endif
