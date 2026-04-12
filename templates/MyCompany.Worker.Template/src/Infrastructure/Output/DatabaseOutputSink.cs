#if (UseDatabaseOutput)
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;
using WorkerService.Infrastructure.Persistence;

namespace WorkerService.Infrastructure.Output;

/// <summary>
/// Updates processed entities in SQL Server via Entity Framework Core.
/// </summary>
public class DatabaseOutputSink : IOutputSink<MyEntity>
{
    private readonly AppDbContext _context;

    public DatabaseOutputSink(AppDbContext context)
    {
        _context = context;
    }

    public async Task WriteAsync(MyEntity item, CancellationToken cancellationToken)
    {
        var entity = await _context.Entities.FindAsync(new object[] { item.Id }, cancellationToken);
        if (entity is not null)
        {
            entity.IsProcessed = true;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
#endif
