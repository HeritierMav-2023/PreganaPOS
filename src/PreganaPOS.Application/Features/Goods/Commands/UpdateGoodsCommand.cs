using System;
using System.Collections.Generic;

using System.Threading.Tasks;

namespace PreganaPOS.Application.Features.Goods.Commands
{
    public sealed record UpdateGoodsCommand(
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
    
}
