using PreganaPOS.Application.Abstractions;
using PreganaPOS.Domain.Entities;
using PreganaPOS.Domain.Entities.Inventories;

namespace PreganaPOS.Application.Features.Inventory;

//public sealed record InventoryItemDto(int ProductId, string Code, string Name, int QuantityInStock, int CategoryId, bool IsActive);
//public sealed record StockMovementDto(int Id, int ProductId, int Quantity, StockMovementType Type, DateTime Date, string Reason);

//public sealed class InventoryService(
//    IProductRepository products,
//    IStockMovementRepository movements,
//    IUnitOfWork unitOfWork)
//{
//    public async Task<IReadOnlyCollection<InventoryItemDto>> GetAsync(CancellationToken cancellationToken = default)
//        => (await products.SearchAsync(null, null, null, true, cancellationToken)).Select(ToDto).ToArray();

//    public async Task<IReadOnlyCollection<InventoryItemDto>> GetLowStockAsync(int threshold = 5, CancellationToken cancellationToken = default)
//    {
//        if (threshold < 0)
//        {
//            throw new ArgumentOutOfRangeException(nameof(threshold));
//        }

//        return (await products.SearchAsync(null, null, null, false, cancellationToken))
//            .Where(product => product.QuantityInStock <= threshold)
//            .Select(ToDto)
//            .ToArray();
//    }

//    public async Task<StockMovementDto> RecordEntryAsync(int productId, int quantity, string reason, CancellationToken cancellationToken = default)
//        => await RecordAsync(productId, quantity, StockMovementType.Entry, reason, cancellationToken);

//    public async Task<StockMovementDto> RecordOutputAsync(int productId, int quantity, string reason, CancellationToken cancellationToken = default)
//        => await RecordAsync(productId, quantity, StockMovementType.Exit, reason, cancellationToken);

//    public Task<IReadOnlyCollection<StockMovementDto>> GetMovementsAsync(DateTime? start, DateTime? end, CancellationToken cancellationToken = default)
//        => GetMovementsCoreAsync(start, end, cancellationToken);

//    private async Task<StockMovementDto> RecordAsync(int productId, int quantity, StockMovementType type, string reason, CancellationToken cancellationToken)
//    {
//        var product = await products.GetByIdAsync(productId, cancellationToken)
//            ?? throw new KeyNotFoundException($"Le produit {productId} est introuvable.");
//        var movement = new StockMovement(productId, quantity, type, DateTime.UtcNow, reason);

//        await unitOfWork.ExecuteAsync(async token =>
//        {
//            if (type == StockMovementType.Entry)
//            {
//                product.IncreaseStock(quantity);
//            }
//            else
//            {
//                product.DecreaseStock(quantity);
//            }

//            await products.UpdateAsync(product, token);
//            await movements.AddAsync(movement, token);
//        }, cancellationToken);

//        return ToDto(movement);
//    }

//    private async Task<IReadOnlyCollection<StockMovementDto>> GetMovementsCoreAsync(DateTime? start, DateTime? end, CancellationToken cancellationToken)
//        => (await movements.GetBetweenAsync(start, end, cancellationToken)).Select(ToDto).ToArray();

//    private static InventoryItemDto ToDto(Product product) => new(product.Id, product.Code, product.Name, product.QuantityInStock, product.CategoryId, product.IsActive);
//    private static StockMovementDto ToDto(StockMovement movement) => new(movement.Id, movement.ProductId, movement.Quantity, movement.Type, movement.Date, movement.Reason);
//}
