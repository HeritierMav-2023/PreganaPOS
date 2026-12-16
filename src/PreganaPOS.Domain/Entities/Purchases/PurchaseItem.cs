using PreganaPOS.Domain.Entities.Goods;

namespace PreganaPOS.Domain.Entities.Purchases;

/// <summary>
/// Classe Article Acheter
/// </summary>
public sealed class PurchaseItem
{
    
    #region Constructeur
    private PurchaseItem()
    {
    }

    public PurchaseItem(GoodsId goodsId, double quantity, decimal unitCost)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity), 
                "La quantité achetée doit être supérieure à zéro.");
        }

        if (unitCost < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(unitCost), 
                "Le coût unitaire ne peut pas être négatif.");
        }

        GoodsId = goodsId;
        Quantity = quantity;
        UnitCost = unitCost;
    }
    #endregion

    #region Propriétes
    public GoodsId GoodsId { get; private set; }
    public double Quantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public decimal Total => (decimal)Quantity * UnitCost;

    #endregion
}
