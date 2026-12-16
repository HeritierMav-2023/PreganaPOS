using Microsoft.EntityFrameworkCore;
using PreganaPOS.Application.Abstractions;
using PreganaPOS.Domain.Entities.Categories;
using PreganaPOS.Domain.Entities.Goods;


namespace PreganaPOS.Infrastructure.Persistence;

#region Product Repository

///// <summary>
///// Product repository implementation using Entity Framework Core.
///// </summary>
///// <param name="db"></param>
//public sealed class ProductRepository(PreganaPosDbContext db) : IProductRepository
//{
//    public Product? GetById(int id) => db.Products.Find(id);
//    public Product? GetByCode(string code) 
//        => db.Products.FirstOrDefault(product => product.Code == code);
//    public IReadOnlyCollection<Product> Search(string? name, string? code, int? categoryId, bool includeInactive)
//        => Query(name, code, categoryId, includeInactive)
//        .ToArray();
//    public void Add(Product product) { db.Products.Add(product); db.SaveChanges(); }
//    public void Update(Product product) { db.Products.Update(product); db.SaveChanges(); }
//    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) 
//        => db.Products.AsNoTracking()
//        .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
//    public Task<Product?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) 
//        => db.Products.AsNoTracking()
//        .FirstOrDefaultAsync(product => product.Code == code, cancellationToken);
//    public async Task<IReadOnlyCollection<Product>> SearchAsync(string? name, string? code, int? categoryId, bool includeInactive, CancellationToken cancellationToken = default) 
//        => await Query(name, code, categoryId, includeInactive)
//        .ToArrayAsync(cancellationToken);
//    public async Task AddAsync(Product product, CancellationToken cancellationToken = default) 
//    { 
//        await db.Products.AddAsync(product, cancellationToken); 
//        await db.SaveChangesAsync(cancellationToken); 
//    }

//    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default) 
//    { 
//        db.Products.Update(product); 
//        await db.SaveChangesAsync(cancellationToken);
//    }
//    private IQueryable<Product> Query(string? name, string? code, int? categoryId, bool includeInactive) => db.Products.AsNoTracking()
//        .Where(product => includeInactive || product.IsActive)
//        .Where(product => string.IsNullOrWhiteSpace(name) || product.Name.Contains(name!))
//        .Where(product => string.IsNullOrWhiteSpace(code) || product.Code.Contains(code!))
//        .Where(product => !categoryId.HasValue || product.CategoryId == categoryId.Value)
//        .OrderBy(product => product.Name);
//}

#endregion

//public sealed class StockMovementRepository(PreganaPosDbContext db) : IStockMovementRepository
//{
//    public IReadOnlyCollection<StockMovement> GetBetween(DateTime? start, DateTime? end) => Query(start, end).ToArray();
//    public void Add(StockMovement movement) { db.StockMovements.Add(movement); db.SaveChanges(); }
//    public async Task<IReadOnlyCollection<StockMovement>> GetBetweenAsync(DateTime? start, DateTime? end, CancellationToken cancellationToken = default) => await Query(start, end).ToArrayAsync(cancellationToken);
//    public async Task AddAsync(StockMovement movement, CancellationToken cancellationToken = default) { await db.StockMovements.AddAsync(movement, cancellationToken); await db.SaveChangesAsync(cancellationToken); }
//    private IQueryable<StockMovement> Query(DateTime? start, DateTime? end) => db.StockMovements.AsNoTracking()
//        .Where(movement => !start.HasValue || movement.Date >= start.Value)
//        .Where(movement => !end.HasValue || movement.Date <= end.Value)
//        .OrderByDescending(movement => movement.Date);
//}

#region Category Repository
public sealed class CategoryRepository(PreganaPosDbContext db) : ICategoryRepository
{

    //1- Method to get category by id
    public Task<Category?> GetByIdAsync(
        int id, CancellationToken cancellationToken = default)
        => db.Categories.FirstOrDefaultAsync(
            category => category.Id == id, 
            cancellationToken);

    //2- Method to get category by name
    public Task<Category?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim().ToLowerInvariant();
        return db.Categories.FirstOrDefaultAsync(
            category => category.Name.ToLower() == normalizedName,
            cancellationToken);
    }

    ////3- Method to add a new category
    //public async Task AddAsync(
    //    Category category,
    //    CancellationToken cancellationToken = default)
    //    => await db.Categories.AddAsync(
    //        category,
    //        cancellationToken);

    //4- Method to get all categories
    public async Task<IReadOnlyCollection<Category>> GetAllAsync(
        CancellationToken cancellationToken = default)
        => await db.Categories.AsNoTracking()
                    .ToArrayAsync(cancellationToken);
    
    //5- Method to update a category
    public void Update(Category category) 
        => db.Categories.Update(category);

}
#endregion

//#region Customer Repository

//public sealed class CustomerRepository(PreganaPosDbContext db) : ICustomerRepository
//{
//    public Customer? GetById(int id) => db.Customers.Find(id);
//    public void Add(Customer customer) { db.Customers.Add(customer); db.SaveChanges(); }
//    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
//        => db.Customers.AsNoTracking()
//        .FirstOrDefaultAsync(customer => customer.Id == id, cancellationToken);

//    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default) 
//    { 
//        await db.Customers.AddAsync(customer, cancellationToken); 
//        await db.SaveChangesAsync(cancellationToken); 
//    }
//}
//#endregion

//#region Sale Repository


///// <summary>
///// Sale repository implementation using Entity Framework Core.
///// </summary>
///// <param name="db"></param>
//public sealed class SaleRepository(PreganaPosDbContext db) : ISaleRepository
//{
//    public Sale? GetById(int id) 
//        => db.Sales.Include(sale => sale.Items)
//        .FirstOrDefault(sale => sale.Id == id);
//    public IReadOnlyCollection<Sale> GetBetween(DateTime start, DateTime end) 
//        => db.Sales.Include(sale => sale.Items)
//        .Where(sale => sale.Date >= start && sale.Date <= end)
//        .ToArray();
//    public void Add(Sale sale) 
//    { 
//        db.Sales.Add(sale); db.SaveChanges();
//    }
//    public Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default) 
//        => db.Sales.Include(sale => sale.Items).FirstOrDefaultAsync(sale => sale.Id == id, cancellationToken);
//    public async Task<IReadOnlyCollection<Sale>> GetBetweenAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default)
//        => await db.Sales.Include(sale => sale.Items).Where(sale => sale.Date >= start && sale.Date <= end).ToArrayAsync(cancellationToken);
//    public async Task AddAsync(Sale sale, CancellationToken cancellationToken = default) 
//    { 
//        await db.Sales.AddAsync(sale, cancellationToken); await db.SaveChangesAsync(cancellationToken);
//    }
//}
//#endregion

//#region Purchase Repo

///// <summary>
///// Purchase repository implementation using Entity Framework Core.
///// </summary>
///// <param name="db"></param>
//public sealed class PurchaseRepository(PreganaPosDbContext db) : IPurchaseRepository
//{
//    public IReadOnlyCollection<Purchase> GetBetween(DateTime start, DateTime end)
//        => db.Purchases.Include(purchase => purchase.Items)
//        .Where(purchase => purchase.Date >= start && purchase.Date <= end)
//        .ToArray();
//    public void Add(Purchase purchase) 
//    { 
//        db.Purchases.Add(purchase); db.SaveChanges();
//    }

//    public async Task<IReadOnlyCollection<Purchase>> GetBetweenAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default)
//        => await db.Purchases.Include(purchase => purchase.Items)
//        .Where(purchase => purchase.Date >= start && purchase.Date <= end)
//        .ToArrayAsync(cancellationToken);
//    public async Task AddAsync(Purchase purchase, CancellationToken cancellationToken = default) 
//    { 
//        await db.Purchases.AddAsync(purchase, cancellationToken); 
//        await db.SaveChangesAsync(cancellationToken); 
//    }
//}

//#endregion

//#region Expense Repository

///// <summary>
///// Expense repository implementation using Entity Framework Core.
///// </summary>
///// <param name="db"></param>
//public sealed class ExpenseRepository(PreganaPosDbContext db) : IExpenseRepository
//{
//    public IReadOnlyCollection<Expense> GetBetween(DateOnly start, DateOnly end)
//        => db.Expenses.AsNoTracking()
//        .Where(expense => expense.Date >= start && expense.Date <= end)
//        .ToArray();
//    public void Add(Expense expense) { db.Expenses.Add(expense); db.SaveChanges(); }

//    public async Task<IReadOnlyCollection<Expense>> GetBetweenAsync(DateOnly start, DateOnly end, CancellationToken cancellationToken = default) 
//        => await db.Expenses.AsNoTracking()
//        .Where(expense => expense.Date >= start && expense.Date <= end)
//        .ToArrayAsync(cancellationToken);

//    public async Task AddAsync(Expense expense, CancellationToken cancellationToken = default) 
//    { 
//        await db.Expenses.AddAsync(expense, cancellationToken); 
//        await db.SaveChangesAsync(cancellationToken); 
//    }
//}
//#endregion


#region Goods Repository
public sealed class GoodsRepository(PreganaPosDbContext db) : IGoodsRepository
{
    //1- Method to add a new goods item
    public async Task AddAsync(
        Goods goods,
        CancellationToken cancellationToken = default)
        => await db.Goods.AddAsync(goods, cancellationToken);

    //2- Method to get all goods items
    public async Task<IReadOnlyCollection<Goods>> GetAllAsync(
        CancellationToken cancellationToken = default)
        => await db.Goods.AsNoTracking().ToArrayAsync(cancellationToken);

    //3- Method to get goods item by barcode
    public async Task<Goods?> GetByBarcodeAsync(
        string barcode, 
        CancellationToken cancellationToken = default)
        => await db.Goods.AsNoTracking()
            .FirstOrDefaultAsync(goods => 
            goods.Barcode == barcode, cancellationToken);

    //4- Method to get goods item by id
    public async Task<Goods?> GetByIdAsync(
        GoodsId id, 
        CancellationToken cancellationToken = default)
        => await db.Goods.FirstOrDefaultAsync(goods => goods.Id == id, cancellationToken);

    //5- Method to search goods items based on various criteria
    public async Task<IReadOnlyCollection<Goods>> SearchAsync(
        string? name, 
        string? barcode, 
        int? categoryId, 
        bool includeInactive, CancellationToken cancellationToken = default)
    {
        IQueryable<Goods> query = db.Goods
             .AsNoTracking()
             .Where(goods => includeInactive || goods.IsActive);

        if(!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(goods => goods.Name.Contains(name));
        }

        if(!string.IsNullOrWhiteSpace(barcode))
        {
            query = query.Where(goods => goods.Barcode == barcode);
        }

        if(categoryId.HasValue)
        {
            query = query
                .Where(goods => 
                goods.CategoryId == categoryId.Value);
        }

        return  await query.OrderBy(goods => goods.Name)
            .ToArrayAsync(cancellationToken);
    }

    //6- Method to update a goods item
    public void Update(Goods goods)
        => db.Goods.Update(goods);

}
#endregion