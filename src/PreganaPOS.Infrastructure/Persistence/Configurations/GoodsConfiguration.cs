using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PreganaPOS.Domain.Common;
using PreganaPOS.Domain.Entities.Categories;
using PreganaPOS.Domain.Entities.Goods;


namespace PreganaPOS.Infrastructure.Persistence.Configurations
{
    internal sealed class GoodsConfiguration : IEntityTypeConfiguration<Goods>
    {
        public void Configure(EntityTypeBuilder<Goods> builder)
        {
            builder.ToTable("Goods");

            builder.HasKey(goods => goods.Id);

            builder.Property(goods => goods.Id)
                .HasConversion(
                    goodsId => goodsId.Value,
                    value => GoodsId.Create(value))
                .ValueGeneratedNever();

            builder.Property(goods => goods.Name)
                 .HasMaxLength(200)
                 .IsRequired();

            builder.Property(goods => goods.Type)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(goods => goods.Datex)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(goods => goods.Datee)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(goods => goods.Quantity)
                .IsRequired();

            builder.Property(goods => goods.Cost)
                .IsRequired();

            builder.Property(goods => goods.Earned)
                .IsRequired();

            //builder.Property(goods => goods.Price)
            //    .HasConversion(new ValueConverter<Price, decimal>(
            //        price => price.Amount,
            //        amount => Price.Create(amount)))
            //    .HasPrecision(18, 2)
            //    .IsRequired();

            builder.Property(goods => goods.IsActive)
                .IsRequired();

            builder.HasOne<Category>()
                .WithMany()
                .HasForeignKey(goods => goods.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(goods => goods.CategoryId)
                .IsRequired();

            builder.HasIndex(goods => goods.Barcode)
                .IsUnique();

            builder.OwnsOne(goods => goods.Price, price =>
            {
                price.Property(value => value.Amount)
                    .HasColumnName("Price")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

            builder.Ignore(goods => goods.DomainEvents);
        }
    }
}
