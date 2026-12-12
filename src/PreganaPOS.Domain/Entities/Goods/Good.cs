using PreganaPOS.Domain.Common;
using System;


namespace PreganaPOS.Domain.Entities.Goods
{
    /// <summary>
    /// Represents a goods entity in the domain.
    /// </summary>
    public sealed class Goods : AggregateRoot<GoodsId>
    {
        #region Constructeurs

        private Goods()
        {
        }

        private Goods(
            GoodsId id, string name, 
            Price unitPrice, string category, 
            double quantity,double cost, 
            string type, string barcode, 
            double earned, string datex, 
            string datee)
            : base(id)
        {
            Name = name;
            Price = unitPrice;
            Category = category;
            Quantity = quantity;
            Cost = cost;
            Type = type;
            Barcode = barcode;
            Earned = earned;
            Datex = datex;
            Datee = datee;
            IsActive = true;
        }

        #endregion

        #region Properties
        public GoodsId GoodsId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Category { get; private set; } = string.Empty;
        public double Quantity { get; private set; }
        public double Cost { get; private set; }
        public Price Price { get; private set; } = null!;
        public string Type { get; private set; } = string.Empty;
        public string Barcode { get; private set; } = string.Empty;
        public double Earned { get; private set; }
        public string Datex { get; private set; } = string.Empty;
        public string Datee { get; private set; } = string.Empty;
        public bool IsActive { get; private set; }

        #endregion

        #region Methodes 

        public static Goods Create(
            string name, 
            decimal unitPrice, 
            string category,
            double quantity, 
            double cost, 
            string type,
            string barcode, 
            double earned, 
            string datex, 
            string datee)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException("The goods name is required."); 
            }
            // Validate that the unit price is greater than zero
            if (unitPrice <= 0)
            {
                throw new DomainException("The unit price must be a positive value.");
            }

            if (quantity < 0)
            {
                throw new DomainException("La quantité ne peut pas être négative.");
            }

            if (cost < 0)
            {
                throw new DomainException("Le coût ne peut pas être négatif.");
            }

            return new Goods(
                GoodsId.New(),
                name.Trim(),
                Price.Create(unitPrice),
                category?.Trim() ?? string.Empty,
                quantity,
                cost,
                type?.Trim() ?? string.Empty,
                barcode?.Trim() ?? string.Empty,
                earned,
                datex?.Trim() ?? string.Empty,
                datee?.Trim() ?? string.Empty);
        }

        public void ChangePrice(decimal unitPrice)
        {
            Price = Price.Create(unitPrice);
        }

        public void IncreaseStock(double quantity)
        {
            if (quantity <= 0)
            {
                throw new DomainException("La quantité doit être supérieure à zéro.");
            }

            Quantity += quantity;
        }

        public void DecreaseStock(double quantity)
        {
            if (quantity <= 0)
            {
                throw new DomainException("La quantité doit être supérieure à zéro.");
            }
            if (Quantity < quantity)
            {
                throw new DomainException("Stock insuffisant pour effectuer la vente.");
            }
            Quantity -= quantity;
        }
        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;

        #endregion
    }
}
