#if (UseDatabaseInput)
using Microsoft.EntityFrameworkCore;
using WorkerService.Application.Interfaces;
using WorkerService.Domain.Models;
using WorkerService.Infrastructure.Persistence;

namespace WorkerService.Infrastructure.Input;

/// <summary>
/// Reads pending entities from SQL Server via Entity Framework Core.
/// </summary>
public class DatabaseInputSource : IInputSource<MyEntity>
{
    private readonly AppDbContext _context;

    public DatabaseInputSource(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MyEntity>> ReadBatchAsync(int batchSize, CancellationToken cancellationToken)
    {
        return await _context.Entities
            .Where(e => !e.IsProcessed)
            .OrderBy(e => e.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }
}
#endif
