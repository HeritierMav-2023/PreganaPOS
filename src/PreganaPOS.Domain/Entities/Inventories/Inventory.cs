using PreganaPOS.Domain.Entities;

namespace PreganaPOS.Domain.Entities.Inventories;

/// <summary>
/// Classe Inventaire
/// </summary>
public sealed class Inventory
{
    #region Propriéte

    private readonly List<StockMovement> movements = [];

    public IReadOnlyCollection<StockMovement> Movements => movements.AsReadOnly();

    #endregion

    #region Methode Public

    //public StockMovement RecordEntry(
    //    int id,
    //    Goods.Goods goods,
    //    double quantity,
    //    DateTime date,
    //    string reason)
    //{
    //    ArgumentNullException.ThrowIfNull(goods);

    //    var movement = new StockMovement(
    //        id, goods.Id, 
    //        quantity, StockMovementType.Entry,
    //        date, reason);

    //    goods.IncreaseStock(quantity);

    //    movements.Add(movement);

    //    return movement;
    //}

    //public StockMovement RecordExit(
    //    int id,
    //    Goods.Goods goods,
    //    double quantity,
    //    DateTime date,
    //    string reason)
    //{
    //    ArgumentNullException.ThrowIfNull(goods);

    //    goods.DecreaseStock(quantity);

    //    var movement = new StockMovement(
    //        id, goods.Id, 
    //        quantity, 
    //        StockMovementType.Exit, 
    //        date, reason);

    //    movements.Add(movement);

    //    return movement;
    //}
    #endregion
}
