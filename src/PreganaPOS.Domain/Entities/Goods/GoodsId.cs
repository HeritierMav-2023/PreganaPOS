using PreganaPOS.Domain.Common;
using System;


namespace PreganaPOS.Domain.Entities.Goods
{
    /// <summary>
    //Represents a unique identifier for goods.
    /// </summary>
    /// <remarks>The identifier cannot be empty.</remarks>
    public readonly record struct GoodsId
    {
        // Gets the value of the goods identifier.
        public Guid Value { get; }

        #region Constructeurs


        public GoodsId(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new DomainException("The goods identifier cannot be empty.");
            }

            Value = value;
        }
        #endregion

        #region Methodes
        public static GoodsId New() => new(Guid.NewGuid());

        public static GoodsId Create(Guid value) => new(value);

        public override string ToString() => Value.ToString();
        #endregion
    }

}
