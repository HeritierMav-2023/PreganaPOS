using PreganaPOS.Application.Abstractions;
using PreganaPOS.Domain.Entities;

namespace PreganaPOS.Infrastructure.InMemory;

public sealed class InMemoryStockMovementRepository : IStockMovementRepository
{
    private readonly List<StockMovement> movements = [];
    private int nextId = 1;

    public int NextId() => nextId++;
    public IReadOnlyCollection<StockMovement> GetBetween(DateTime? start, DateTime? end) => movements
        .Where(movement => !start.HasValue || movement.Date >= start.Value)
        .Where(movement => !end.HasValue || movement.Date <= end.Value)
        .ToArray();
    public void Add(StockMovement movement) => movements.Add(movement);
}
