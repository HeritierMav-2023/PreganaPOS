using PreganaPOS.Domain.Entities.Goods;

namespace PreganaPOS.Domain.Entities.Sales;

#region Enumération

public enum PaymentMethod
{
    Cash,
    Card,
    MobileMoney
}

public enum SaleStatus
{
    Draft,
    Validated,
    Returned
}
#endregion

/// <summary>
/// Classe Vente
/// </summary>
public sealed class Sale
{
    

    #region Constructeurs

    private Sale()
    {
        SaleNumber = string.Empty;
    }

    public Sale(
        string saleNumber,
        DateTime date,
        int? customerId,
        PaymentMethod paymentMethod)
        : this(0, saleNumber, date, customerId, paymentMethod)
    {
    }

    public Sale(
        int id,
        string saleNumber,
        DateTime date,
        int? customerId,
        PaymentMethod paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(saleNumber))
        {
            throw new ArgumentException("Le numéro de vente est obligatoire.", nameof(saleNumber));
        }

        Id = id;
        SaleNumber = saleNumber.Trim();
        Date = date;
        CustomerId = customerId;
        PaymentMethod = paymentMethod;
        Status = SaleStatus.Draft;
    }

    #endregion

    #region Propriétes

    public int Id { get; private set; }
    public string SaleNumber { get; private set; }
    public DateTime Date { get; private set; }
    public int? CustomerId { get; private set; }
    public decimal TotalAmount => items.Sum(item => item.Total);
    public PaymentMethod PaymentMethod { get; private set; }
    public SaleStatus Status { get; private set; }
    public IReadOnlyCollection<SaleItem> Items => items.AsReadOnly();

    #endregion

    #region Proprites private

    private readonly List<SaleItem> items = [];
    private readonly Dictionary<int, int> returnedQuantities = [];
    #endregion

    #region Methodes Public

    /// <summary>
    /// Ajouter élement
    /// </summary>
    /// <param name="goods"></param>
    /// <param name="quantity"></param>
    /// <param name="discount"></param>
    public void AddItem(
        Goods.Goods goods, 
        double quantity, 
        decimal discount = 0)
    {
        ArgumentNullException.ThrowIfNull(goods);
        EnsureDraft();

        items.Add(
            new SaleItem(
                goods.Id, 
                goods.Name,
                quantity, 
                goods.Price.Amount, 
                discount));
    }


    public void Validate(IEnumerable<Goods.Goods> goods)
    {
        ArgumentNullException.ThrowIfNull(goods);
        EnsureDraft();

        if (items.Count == 0)
        {
            throw new InvalidOperationException(
                "Une vente doit contenir au moins un article.");
        }

        //var goodsById = goods.ToDictionary(item => item.Id);

        //var quantities = items
        // .GroupBy(item => item.GoodsId)
        // .Select(group => new
        // {
        //     GoodsId = group.Key,
        //     Quantity = group.Sum(item => item.Quantity)
        // });

        //foreach (var item in quantities)
        //{
        //    if (!goodsById.TryGetValue(item.GoodsId, out var good))
        //    {
        //        throw new InvalidOperationException(
        //            $"Le produit {item.GoodsId} est introuvable.");
        //    }

        //    good.DecreaseStock(item.Quantity);
        //}


        Status = SaleStatus.Validated;
    }

    #endregion

    #region Methode Internal

    internal bool CanReturn(GoodsId goodsId, double quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "La quantité retournée doit être supérieure à zéro.");
        }

        var soldQuantity = items
            .Where(item => item.GoodsId == goodsId)
            .Sum(item => item.Quantity);

        //return returnedQuantities.GetValueOrDefault(goodsId) + quantity <= soldQuantity;
        return quantity <= soldQuantity;
    }

    internal void RegisterReturn(GoodsId goodsId, double quantity)
    {
        if (!CanReturn(goodsId, quantity))
        {
            throw new InvalidOperationException(
                "La quantité retournée dépasse la quantité vendue.");
        }

        //returnedQuantities[goodsId] =
        //    returnedQuantities.GetValueOrDefault(goodsId) + quantity;

        Status = SaleStatus.Returned;
    }

    #endregion

    #region Methode Private

    private void EnsureDraft()
    {
        if (Status != SaleStatus.Draft)
        {
            throw new InvalidOperationException("Une vente validée ne peut plus être modifiée.");
        }
    }
    #endregion

}
