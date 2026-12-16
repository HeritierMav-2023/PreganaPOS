using PreganaPOS.Domain.Entities.Goods;
namespace PreganaPOS.Domain.Entities.Purchases;


/// <summary>
/// Classe Achat 
/// </summary>
public sealed class Purchase
{
    #region Propriétes

    private readonly List<PurchaseItem> items = [];

    public int Id { get; private set; }
    public string? SupplierName { get; private set; }
    public DateTime Date { get; private set; }
    public decimal TotalAmount => items.Sum(item => item.Total);
    public IReadOnlyCollection<PurchaseItem> Items => items.AsReadOnly();
    public bool IsValidated { get; private set; }

    private Purchase()
    {
    }

    #endregion

    #region Constructeurs

    public Purchase(int id, DateTime date, string? supplierName = null)
    {
        Id = id;
        Date = date;
        SupplierName = supplierName;
    }

    #endregion

    #region Methodes

    public void AddItem(GoodsId goodsId , double quantity, decimal unitCost)
    {
        EnsureNotValidated();
        items.Add(new PurchaseItem(goodsId, quantity, unitCost));
    }

    /// <summary>/// Valide l'achat et met à jour le stock des produits/// </summary>
    public void Validate(IEnumerable<Goods.Goods> goods)
    {
        ArgumentNullException.ThrowIfNull(goods);
        EnsureNotValidated();

        //if (items.Count == 0)
        //{
        //    throw new InvalidOperationException(
        //        "Un achat doit contenir au moins un produit.");
        //}

        //var goodsById = goods.ToDictionary(item => item.Id);
        //foreach (var item in items)
        //{
        //    if (!goodsById.TryGetValue(item.GoodsId, out var good))
        //    {
        //        throw new InvalidOperationException(
        //            $"Le produit {item.GoodsId} est introuvable.");
        //    }
        //    goodsById[item.GoodsId].IncreaseStock(item.Quantity);
        //}


        IsValidated = true;
    }

    private void EnsureNotValidated()
    {
        if (IsValidated)
        {
            throw new InvalidOperationException("Un achat validé ne peut plus être modifié.");
        }
    }

    #endregion
}
