using System;
using System.Collections.Generic;


namespace PreganaPOS.Application.Goods.Dtos
{
    #region Goods DTO

    /// <summary>
    /// Data Transfer Object (DTO) representing a goods item
    /// </summary>
    /// <param name="Name"></param>
    /// <param name="Price"></param>
    /// <param name="Category"></param>
    /// <param name="Quantity"></param>
    /// <param name="Cost"></param>
    /// <param name="Type"></param>
    /// <param name="Barcode"></param>
    /// <param name="Earned"></param>
    /// <param name="Datex"></param>
    /// <param name="Datee"></param>
    public sealed record GoodsDto(
        Guid Id,
        string Name,
        decimal Price,
        string Category,
        double Quantity,
        double Cost,
        string Type,
        string Barcode,
        double Earned,
        string Datex,
        string Datee);

    #endregion

}
