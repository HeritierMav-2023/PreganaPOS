namespace PreganaPOS.API.Contracts.Goods;

/// <summary>
/// Represents a request to create a new goods entity.
/// </summary>
public sealed record CreateGoodsRequest(
    string Name,
    decimal Price,
    int CategoryId,
    int Quantity,
    decimal Cost,
    string Type,
    string Barcode,
    decimal Earned,
    string Datex,
    string Datee);

/// <summary>
/// Represents a request to change the price of an existing goods entity.
/// </summary>
public sealed record ChangeGoodsPriceRequest(decimal Price);

/// <summary>
/// Represents a request to change the stock level of an existing goods entity.
/// </summary>
public sealed record ChangeGoodsStockRequest(int Quantity);
