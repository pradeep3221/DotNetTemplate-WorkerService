using WorkerService.Domain.Models;

namespace WorkerService.Tests.Fixtures;

public static class TestDataBuilder
{
    public static MyEntity CreateEntity(int id = 1, string name = "TestJob", bool isProcessed = false)
    {
        return new MyEntity
        {
            Id = id,
            Name = name,
            IsProcessed = isProcessed
        };
    }

    public static List<MyEntity> CreateEntities(int count = 3)
    {
        return Enumerable.Range(1, count)
            .Select(i => CreateEntity(id: i, name: $"Job{i}"))
            .ToList();
    }
}
