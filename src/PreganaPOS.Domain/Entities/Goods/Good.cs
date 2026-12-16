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
            GoodsId id,
            string name,
            Price unitPrice,
            int categoryId,
            int quantity,
            decimal cost,
            string type,
            string barcode,
            decimal earned,
            string datex,
            string datee)
            : base(id)
        {
            Name = name;
            Price = unitPrice;
            CategoryId = categoryId;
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
        public GoodsId Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public int Quantity { get; private set; }
        public decimal Cost { get; private set; }
        public Price Price { get; private set; } = null!;
        public string Type { get; private set; } = string.Empty;
        public string Barcode { get; private set; } = string.Empty;
        public decimal Earned { get; private set; }
        public string Datex { get; private set; } = string.Empty;
        public string Datee { get; private set; } = string.Empty;
        public bool IsActive { get; private set; }
        public int CategoryId { get; private set; }

        #endregion

        #region Methodes 

        /// <summary>
        /// Creates a new instance of the Goods entity with the specified parameters.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="unitPrice"></param>
        /// <param name="categoryId"></param>
        /// <param name="quantity"></param>
        /// <param name="cost"></param>
        /// <param name="type"></param>
        /// <param name="barcode"></param>
        /// <param name="earned"></param>
        /// <param name="datex"></param>
        /// <param name="datee"></param>
        /// <returns></returns>
        /// <exception cref="DomainException"></exception>
        public static Goods Create(
            string name,
            decimal unitPrice,
            int categoryId,
            int quantity,
            decimal cost,
            string type,
            string barcode,
            decimal earned,
            string datex,
            string datee)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException(
                    "The goods name is required.");
            }

            if (unitPrice <= 0)
            {
                throw new DomainException(
                    "The unit price must be greater than zero.");
            }

            if (categoryId <= 0)
            {
                throw new DomainException(
                    "The category is required.");
            }

            if (quantity < 0)
            {
                throw new DomainException(
                    "La quantité ne peut pas être négative.");
            }
            if (cost < 0)
            {
                throw new DomainException(
                    "Le coût ne peut pas être négatif.");
            }

            return new Goods(
                GoodsId.New(),
                name.Trim(),
                Price.Create(unitPrice),
                categoryId,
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

        public void IncreaseStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new DomainException("La quantité doit être supérieure à zéro.");
            }

            Quantity += quantity;
        }

        public void DecreaseStock(int quantity)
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


#region Remarque
/*
 Factory (Create)est préférable à un constructeur public, car elle centralise la création et les validations métier.
 */
#endregion