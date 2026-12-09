namespace PreganaPOS.Domain.Entities;

/// <summary>
/// Classe Gerer Stock
/// </summary>
public sealed class StockMovement
{
    #region Propriétes

    public int Id { get; private set; }
    public int ProductId { get; private set; }
    public int Quantity { get; private set; }
    public StockMovementType Type { get; private set; }
    public DateTime Date { get; private set; }
    public string Reason { get; private set; }

    private StockMovement()
    {
        Reason = string.Empty;
    }

    #endregion

    #region Constructeurs

    public StockMovement(
        int productId,
        int quantity,
        StockMovementType type,
        DateTime date,
        string reason)
        : this(0, productId, quantity, type, date, reason)
    {
    }

    public StockMovement(
        int id,
        int productId,
        int quantity,
        StockMovementType type,
        DateTime date,
        string reason)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "La quantité doit être supérieure à zéro.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("La raison est obligatoire.", nameof(reason));
        }

        Id = id;
        ProductId = productId;
        Quantity = quantity;
        Type = type;
        Date = date;
        Reason = reason.Trim();
    }

    #endregion
}

#region Enumération

public enum StockMovementType
{
    Entry,
    Exit
}
#endregion