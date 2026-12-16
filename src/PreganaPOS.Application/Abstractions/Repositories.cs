using PreganaPOS.Domain.Entities.Categories;
using PreganaPOS.Domain.Entities.Customers;
using PreganaPOS.Domain.Entities.Expenses;
using PreganaPOS.Domain.Entities.Inventories;
using PreganaPOS.Domain.Entities.Purchases;
using PreganaPOS.Domain.Entities.Sales;
using GoodsEntity = PreganaPOS.Domain.Entities.Goods.Goods;
using GoodsId = PreganaPOS.Domain.Entities.Goods.GoodsId;

namespace PreganaPOS.Application.Abstractions;

#region Produits

//public interface IProductRepository
//{
//    Product? GetById(int id);
//    Product? GetByCode(string code);
//    IReadOnlyCollection<Product> Search(string? name, string? code, int? categoryId, bool includeInactive);
//    void Add(Product product);
//    void Update(Product product);
//    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(GetById(id));
//    Task<Product?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) => Task.FromResult(GetByCode(code));
//    Task<IReadOnlyCollection<Product>> SearchAsync(string? name, string? code, int? categoryId, bool includeInactive, CancellationToken cancellationToken = default) => Task.FromResult(Search(name, code, categoryId, includeInactive));
//    Task AddAsync(Product product, CancellationToken cancellationToken = default) { Add(product); return Task.CompletedTask; }
//    Task UpdateAsync(Product product, CancellationToken cancellationToken = default) { Update(product); return Task.CompletedTask; }
//}

#endregion

#region 1-Category

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(
         int id,
         CancellationToken cancellationToken = default);

    Task<Category?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Category>> GetAllAsync(
        CancellationToken cancellationToken = default);

    //Task AddAsync(
    //    Category category,
    //    CancellationToken cancellationToken = default);

    void Update(Category category);
}

#endregion

#region 2- Client

public interface ICustomerRepository
{
    Customer? GetById(int id);
    void Add(Customer customer);
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(GetById(id));
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default) { Add(customer); return Task.CompletedTask; }
}

#endregion

#region 3- Vente
public interface ISaleRepository
{
    Sale? GetById(int id);
    IReadOnlyCollection<Sale> GetBetween(DateTime start, DateTime end);
    void Add(Sale sale);
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(GetById(id));
    Task<IReadOnlyCollection<Sale>> GetBetweenAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default) => Task.FromResult(GetBetween(start, end));
    Task AddAsync(Sale sale, CancellationToken cancellationToken = default) { Add(sale); return Task.CompletedTask; }
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default) { Update(sale); return Task.CompletedTask; }
    void Update(Sale sale) { }
}

#endregion

#region 4-Achat
public interface IPurchaseRepository
{
    IReadOnlyCollection<Purchase> GetBetween(DateTime start, DateTime end);
    void Add(Purchase purchase);
    Task<IReadOnlyCollection<Purchase>> GetBetweenAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default) => Task.FromResult(GetBetween(start, end));
    Task AddAsync(Purchase purchase, CancellationToken cancellationToken = default) { Add(purchase); return Task.CompletedTask; }
}

#endregion

#region 5- Frais
public interface IExpenseRepository
{
    IReadOnlyCollection<Expense> GetBetween(DateOnly start, DateOnly end);
    void Add(Expense expense);
    Task<IReadOnlyCollection<Expense>> GetBetweenAsync(DateOnly start, DateOnly end, CancellationToken cancellationToken = default) => Task.FromResult(GetBetween(start, end));
    Task AddAsync(Expense expense, CancellationToken cancellationToken = default) { Add(expense); return Task.CompletedTask; }
}

public interface IStockMovementRepository
{
    IReadOnlyCollection<StockMovement> GetBetween(DateTime? start, DateTime? end);
    void Add(StockMovement movement);
    Task<IReadOnlyCollection<StockMovement>> GetBetweenAsync(DateTime? start, DateTime? end, CancellationToken cancellationToken = default) => Task.FromResult(GetBetween(start, end));
    Task AddAsync(StockMovement movement, CancellationToken cancellationToken = default) { Add(movement); return Task.CompletedTask; }
}
#endregion

#region 6-  Goods Repository

public interface IGoodsRepository
{
    Task<GoodsEntity?> GetByIdAsync(
        GoodsId id,
        CancellationToken cancellationToken = default);

    Task<GoodsEntity?> GetByBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<GoodsEntity>> SearchAsync(
        string? name,
        string? barcode,
        int? categoryId,
        bool includeInactive,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<GoodsEntity>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        GoodsEntity goods,
        CancellationToken cancellationToken = default);

    void Update(GoodsEntity goods);
}

#endregion

#region 7- Unit Of Work

public interface IUnitOfWork
{
    void Execute(Action operation);
    Task ExecuteAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Execute(() => operation(cancellationToken).GetAwaiter().GetResult());
        return Task.CompletedTask;
    }
}
#endregion
