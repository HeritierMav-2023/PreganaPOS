using PreganaPOS.Domain.Entities.Goods;

namespace PreganaPOS.Domain.Entities.Inventories;

/// <summary>
/// Classe Gerer Stock
/// </summary>
public sealed class StockMovement
{
    #region Constructeurs
    private StockMovement()
    {
        Reason = string.Empty;
    }

    public StockMovement(
        GoodsId goodsId,
        double quantity,
        StockMovementType type,
        DateTime date,
        string reason)
        : this(0, goodsId, quantity, type, date, reason)
    {
    }

    public StockMovement(
        int id,
        GoodsId goodsId,
        double quantity,
        StockMovementType type,
        DateTime date,
        string reason)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity), 
                "La quantité doit être supérieure à zéro.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException(
                "La raison est obligatoire.", 
                nameof(reason));
        }

        Id = id;
        GoodsId = goodsId;
        Quantity = quantity;
        Type = type;
        Date = date;
        Reason = reason.Trim();
    }

    #endregion

    #region Propriétes
    public int Id { get; private set; }
    public GoodsId GoodsId { get; private set; }
    public double Quantity { get; private set; }
    public StockMovementType Type { get; private set; }
    public DateTime Date { get; private set; }
    public string Reason { get; private set; }

    #endregion
}

#region Enumération

public enum StockMovementType
{
    Entry,
    Exit
}
#endregion