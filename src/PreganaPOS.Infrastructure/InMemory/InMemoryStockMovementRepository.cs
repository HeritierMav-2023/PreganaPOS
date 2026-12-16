using PreganaPOS.Application.Abstractions;
using PreganaPOS.Domain.Entities.Inventories;

namespace PreganaPOS.Infrastructure.InMemory;

public sealed class InMemoryStockMovementRepository : IStockMovementRepository
{
    private readonly List<StockMovement> movements = [];

    public IReadOnlyCollection<StockMovement> GetBetween(DateTime? start, DateTime? end) => movements
        .Where(movement => !start.HasValue || movement.Date >= start.Value)
        .Where(movement => !end.HasValue || movement.Date <= end.Value)
        .ToArray();
    public void Add(StockMovement movement) => movements.Add(movement);
}
