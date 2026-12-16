using PreganaPOS.Application.Abstractions;
using PreganaPOS.Domain.Entities;
using PreganaPOS.Domain.Entities.Sales;

namespace PreganaPOS.Application.Features.Sales;

//public sealed record ReturnSaleItemCommand(int ProductId, int Quantity);
//public sealed record ReturnSaleCommand(IReadOnlyCollection<ReturnSaleItemCommand> Items);
//public sealed record SaleReturnDto(int Id, int SaleId, DateTime Date, decimal RefundedAmount, IReadOnlyDictionary<int, int> Items);

//public sealed class SaleQueryService(ISaleRepository sales)
//{
//    public async Task<IReadOnlyCollection<SaleDto>> GetAsync(DateTime? start, DateTime? end, CancellationToken cancellationToken = default)
//        => (await sales.GetBetweenAsync(start ?? DateTime.MinValue, end ?? DateTime.MaxValue, cancellationToken)).Select(ToDto).ToArray();

//    public async Task<SaleDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
//    {
//        var sale = await sales.GetByIdAsync(id, cancellationToken)
//            ?? throw new KeyNotFoundException($"La vente {id} est introuvable.");
//        return ToDto(sale);
//    }

//    internal static SaleDto ToDto(Sale sale) => new(sale.Id, sale.SaleNumber, sale.Date, sale.CustomerId, sale.TotalAmount, sale.PaymentMethod, sale.Status, sale.Items);
//}

//public sealed class ReturnSaleService(
//    ISaleRepository sales,
//    IProductRepository products,
//    IUnitOfWork unitOfWork)
//{
//    public async Task<SaleReturnDto> ExecuteAsync(int saleId, ReturnSaleCommand command, CancellationToken cancellationToken = default)
//    {
//        ArgumentNullException.ThrowIfNull(command);
//        var sale = await sales.GetByIdAsync(saleId, cancellationToken)
//            ?? throw new KeyNotFoundException($"La vente {saleId} est introuvable.");
//        if (command.Items is null || command.Items.Count == 0)
//        {
//            throw new ArgumentException("Le retour doit contenir au moins un article.", nameof(command));
//        }

//        var productList = new List<Product>();
//        foreach (var item in command.Items)
//        {
//            productList.Add(await products.GetByIdAsync(item.ProductId, cancellationToken)
//                ?? throw new KeyNotFoundException($"Le produit {item.ProductId} est introuvable."));
//        }

//        var productById = productList.ToDictionary(product => product.Id);
//        var saleReturn = new SaleReturn(saleId, saleId, DateTime.UtcNow);
//        foreach (var item in command.Items)
//        {
//            saleReturn.AddItem(item.ProductId, item.Quantity);
//        }

//        await unitOfWork.ExecuteAsync(async token =>
//        {
//            saleReturn.Validate(sale, productById.Values);
//            foreach (var product in productById.Values)
//            {
//                await products.UpdateAsync(product, token);
//            }

//            await sales.UpdateAsync(sale, token);
//        }, cancellationToken);

//        return new SaleReturnDto(saleReturn.Id, saleReturn.SaleId, saleReturn.Date, saleReturn.RefundedAmount, saleReturn.Items);
//    }
//}
