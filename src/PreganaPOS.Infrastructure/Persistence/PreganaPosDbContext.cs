using Google;
using Microsoft.EntityFrameworkCore;
using PreganaPOS.Domain.Entities.Categories;
using PreganaPOS.Domain.Entities.Goods;


namespace PreganaPOS.Infrastructure.Persistence;

/// <summary>
/// Represents the database context for the PreganaPOS application, 
/// providing access to the underlying database and managing entity sets 
/// for various domain entities such as products, categories, customers, sales, purchases, and expenses.
/// </summary>
/// <param name="options"></param>
public sealed class PreganaPosDbContext(DbContextOptions<PreganaPosDbContext> options) : DbContext(options)
{
    #region Propriétes Navigation

    //public DbSet<Product> Products => Set<Product>();
    public DbSet<Goods> Goods => Set<Goods>();
    public DbSet<Category> Categories => Set<Category>();
    //public DbSet<Customer> Customers => Set<Customer>();
    //public DbSet<Sale> Sales => Set<Sale>();
    //public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    //public DbSet<Purchase> Purchases => Set<Purchase>();
    //public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
    //public DbSet<Expense> Expenses => Set<Expense>();
    //public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        //#region Goods Relationships

        //modelBuilder.Entity<Goods>(entity =>
        //{
        //    entity.HasKey(goods => goods.Id);

        //    entity.Property(goods => goods.Id)
        //        .HasConversion(
        //            goodsId => goodsId.Value,
        //            value => GoodsId.Create(value))
        //        .ValueGeneratedNever();

        //    // GoodsId est redondant avec Id, hérité de Entity<GoodsId>.
        //    entity.Ignore(goods => goods.GoodsId);

        //    entity.Property(goods => goods.Name)
        //        .HasMaxLength(200)
        //        .IsRequired();

        //    entity.Property(goods => goods.Category)
        //        .HasMaxLength(200)
        //        .IsRequired();

        //    entity.Property(goods => goods.Type)
        //        .HasMaxLength(100)
        //        .IsRequired();

        //    entity.Property(goods => goods.Barcode)
        //        .HasMaxLength(100)
        //        .IsRequired();

        //    entity.Property(goods => goods.Datex)
        //        .HasMaxLength(50)
        //        .IsRequired();

        //    entity.Property(goods => goods.Datee)
        //        .HasMaxLength(50)
        //        .IsRequired();

        //    entity.Property(goods => goods.Quantity)
        //        .IsRequired();

        //    entity.Property(goods => goods.Cost)
        //        .IsRequired();

        //    entity.Property(goods => goods.Earned)
        //        .IsRequired();

        //    entity.Property(goods => goods.IsActive)
        //        .IsRequired();

        //    entity.OwnsOne(goods => goods.Price, price =>
        //    {
        //        price.Property(value => value.Amount)
        //            .HasColumnName("UnitPrice")
        //            .HasPrecision(18, 2)
        //            .IsRequired();
        //    });
        //});

        //#endregion

        #region Category Relationships
        // Configure the Category entity with a primary key, unique index on the Name property,
        // and a maximum length constraint for the Name property.
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(category => category.Id);
            entity.HasIndex(category => category.Name)
                .IsUnique();

            entity.Property(category => category.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(category => category.Description)
                .HasMaxLength(500);
        });

        // Apply configurations from the assembly containing the PreganaPosDbContext class.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PreganaPosDbContext).Assembly);
        base.OnModelCreating(modelBuilder);

        #endregion

        //#region Customers Relationships


        //// Configure the Customer entity with a primary key, maximum length constraints for the FullName and Email properties,
        //// and a one-to-many relationship with the Sale entity.
        //modelBuilder.Entity<Customer>(entity =>
        //{
        //    entity.HasKey(customer => customer.Id);
        //    entity.Property(customer => customer.FullName).HasMaxLength(200).IsRequired();
        //    entity.Property(customer => customer.Email).HasMaxLength(320);
        //    entity.HasMany<Sale>().WithOne().HasForeignKey(sale => sale.CustomerId).OnDelete(DeleteBehavior.SetNull);
        //});

        //#endregion

        //#region Sale Relationships

        //// Configure the Sale entity with a primary key, unique index on the SaleNumber property,
        //modelBuilder.Entity<Sale>(entity =>
        //{
        //    entity.HasKey(sale => sale.Id);
        //    entity.HasIndex(sale => sale.SaleNumber).IsUnique();
        //    entity.Property(sale => sale.SaleNumber).HasMaxLength(50).IsRequired();
        //    entity.Ignore(sale => sale.TotalAmount);
        //    entity.HasMany(sale => sale.Items).WithOne().HasForeignKey("SaleId").OnDelete(DeleteBehavior.Cascade);
        //});

        //#endregion

        //#region SaleItem Relationships

        //// Configure the SaleItem entity with a composite primary key, maximum length constraint for the ProductName property,
        //modelBuilder.Entity<SaleItem>(entity =>
        //{
        //    entity.Property<int>("Id").ValueGeneratedOnAdd();
        //    entity.HasKey("Id");
        //    entity.Property(item => item.ProductName).HasMaxLength(200).IsRequired();
        //    entity.Property(item => item.UnitPrice).HasPrecision(18, 2);
        //    entity.Property(item => item.Discount).HasPrecision(18, 2);
        //    entity.Ignore(item => item.Total);
        //});

        //#endregion

        //#region Purchase Relationships

        //// Configure the Purchase entity with a primary key, maximum length constraint for the SupplierName property,
        //modelBuilder.Entity<Purchase>(entity =>
        //{
        //    entity.HasKey(purchase => purchase.Id);
        //    entity.Property(purchase => purchase.SupplierName).HasMaxLength(200);
        //    entity.Ignore(purchase => purchase.TotalAmount);
        //    entity.HasMany(purchase => purchase.Items).WithOne().HasForeignKey("PurchaseId").OnDelete(DeleteBehavior.Cascade);
        //});

        //#endregion

        //#region PurchaseItem Relationships

        //// Configure the PurchaseItem entity with a composite primary key, precision for the UnitCost property, and ignore the Total property.
        //modelBuilder.Entity<PurchaseItem>(entity =>
        //{
        //    entity.Property<int>("Id").ValueGeneratedOnAdd();
        //    entity.HasKey("Id");
        //    entity.Property(item => item.UnitCost).HasPrecision(18, 2);
        //    entity.Ignore(item => item.Total);
        //});
        //#endregion

        //#region Expense Relationships


        //// Configure the Expense entity with a primary key, maximum length constraint for the Description property,
        //modelBuilder.Entity<Expense>(entity =>
        //{
        //    entity.HasKey(expense => expense.Id);
        //    entity.Property(expense => expense.Description).HasMaxLength(500).IsRequired();
        //    entity.Property(expense => expense.Amount).HasPrecision(18, 2);
        //    entity.Property(expense => expense.Category).HasMaxLength(200);
        //});
        //#endregion
    }
}
