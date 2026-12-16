using PreganaPOS.Application.Features.Goods.Dtos;
using GoodsEntity = PreganaPOS.Domain.Entities.Goods.Goods;

namespace PreganaPOS.API.Contracts.Goods;

/// <summary>
/// Provides extension methods for mapping goods requests and entities to domain entities and data transfer objects.
/// </summary>
public static class GoodsMappings
{
    public static GoodsEntity ToEntity(this CreateGoodsRequest request)
        => GoodsEntity.Create(
            request.Name,
            request.Price,
            request.CategoryId,
            request.Quantity,
            request.Cost,
            request.Type,
            request.Barcode,
            request.Earned,
            request.Datex,
            request.Datee);

    /// <summary>
    /// Converts a goods entity to a goods DTO.
    /// </summary>
    /// <param name="goods">The goods entity to convert.</param>
    /// <returns>A goods DTO containing the entity's mapped values.</returns>
    public static GoodsDto ToDto(this GoodsEntity goods)
        => new(
            goods.Id.Value,
            goods.Name,
            goods.Price.Amount,
            goods.CategoryId,
            goods.Quantity,
            goods.Cost,
            goods.Type,
            goods.Barcode,
            goods.Earned,
            goods.Datex,
            goods.Datee);
}
