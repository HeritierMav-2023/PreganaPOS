using PreganaPOS.Domain.Common;
using System;


namespace PreganaPOS.Domain.Entities.Goods
{
    /// <summary>
    /// Represents the price of a good in the domain model.
    /// </summary>
    public sealed class Price : ValueObject
    {
        public decimal Amount { get; }

        private Price(decimal amount)
        {
            Amount = decimal.Round(amount, 2);
        }

        /// <summary>
        /// Creates a price from the specified amount.
        /// </summary>
        /// <param name="amount">The non-negative price amount.</param>
        /// <returns>A price representing the specified amount.</returns>
        /// <exception cref="DomainException">Thrown when amount is less than or equal to zero.</exception>
        public static Price Create(decimal amount)
        {
            if (amount <= 0)
            {
                throw new DomainException("The price must be greater than zero.");
            }

            return new Price(amount);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Amount;
        }

        public override string ToString() => Amount.ToString("0.00");
    }
}
