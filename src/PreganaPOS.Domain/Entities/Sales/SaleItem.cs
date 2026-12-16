using PreganaPOS.Domain.Entities.Goods;

namespace PreganaPOS.Domain.Entities.Sales;
/// <summary>
/// Classe Article en Solde
/// </summary>
public sealed class SaleItem
{
    
    #region Constructeur

    private SaleItem()
    {
        GoodsName = string.Empty;
    }

    public SaleItem(GoodsId goodsId, string goodsName, double quantity, decimal unitPrice, decimal discount = 0)
    {
        if (string.IsNullOrWhiteSpace(goodsName))
        {
            throw new ArgumentException("Le nom du produit est obligatoire.", nameof(goodsName));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "La quantité doit être supérieure à zéro.");
        }

        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Le prix unitaire ne peut pas être négatif.");
        }

        if (discount < 0 || discount > (decimal)quantity * unitPrice)
        {
            throw new ArgumentOutOfRangeException(nameof(discount), "La remise est invalide.");
        }

        GoodsId = goodsId;
        GoodsName = goodsName.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
        Discount = discount;
    }
    #endregion

    #region Propriétes

    public GoodsId GoodsId { get; private set; }
    public string GoodsName { get; private set; }
    public double Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Total => (decimal)Quantity * UnitPrice - Discount;

    #endregion
}
