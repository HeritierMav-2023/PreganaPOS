using PreganaPOS.Domain.Entities.Goods;
using System;


namespace PreganaPOS.Application.Features.Goods.Dtos
{
    #region Goods DTO

    /// <summary>
    /// Data Transfer Object (DTO) representing a goods item
    /// </summary>
    public sealed record GoodsDto(
        Guid Id,
        string Name,
         decimal Price,
        int CategoryId,
        double Quantity,
        decimal Cost,
        string Type,
        string Barcode,
        decimal Earned,
        string Datex,
        string Datee);


    /// <summary>
    /// Data Transfer Object (DTO) representing a goods item in a list
    /// </summary>
    public sealed record GoodsListItemDto(
        GoodsId Id,
        string Name,
        int CategoryId,
        string CategoryName,
        decimal Price,
        double Quantity,
        bool IsActive);

    #endregion

}
