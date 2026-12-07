using PreganaPOS.Domain.Entities;

namespace PreganaPOS.Application.Abstractions;

#region Produits

public interface IProductRepository
{
    int NextId();
    Product? GetById(int id);
    Product? GetByCode(string code);
    IReadOnlyCollection<Product> Search(string? name, string? code, int? categoryId, bool includeInactive);
    void Add(Product product);
    void Update(Product product);
    Task<int> NextIdAsync(CancellationToken cancellationToken = default) => Task.FromResult(NextId());
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(GetById(id));
    Task<Product?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) => Task.FromResult(GetByCode(code));
    Task<IReadOnlyCollection<Product>> SearchAsync(string? name, string? code, int? categoryId, bool includeInactive, CancellationToken cancellationToken = default) => Task.FromResult(Search(name, code, categoryId, includeInactive));
    Task AddAsync(Product product, CancellationToken cancellationToken = default) { Add(product); return Task.CompletedTask; }
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default) { Update(product); return Task.CompletedTask; }
}

#endregion

#region Category

public interface ICategoryRepository
{
    Category? GetById(int id);
    IReadOnlyCollection<Category> GetAll();
    void Add(Category category);
    Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(GetById(id));
    Task<IReadOnlyCollection<Category>> GetAllAsync(CancellationToken cancellationToken = default) => Task.FromResult(GetAll());
    Task AddAsync(Category category, CancellationToken cancellationToken = default) { Add(category); return Task.CompletedTask; }
}

#endregion

#region Client

public interface ICustomerRepository
{
    Customer? GetById(int id);
    void Add(Customer customer);
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(GetById(id));
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default) { Add(customer); return Task.CompletedTask; }
}

#endregion

#region Vente
public interface ISaleRepository
{
    int NextId();
    Sale? GetById(int id);
    IReadOnlyCollection<Sale> GetBetween(DateTime start, DateTime end);
    void Add(Sale sale);
    Task<int> NextIdAsync(CancellationToken cancellationToken = default) => Task.FromResult(NextId());
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(GetById(id));
    Task<IReadOnlyCollection<Sale>> GetBetweenAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default) => Task.FromResult(GetBetween(start, end));
    Task AddAsync(Sale sale, CancellationToken cancellationToken = default) { Add(sale); return Task.CompletedTask; }
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default) { Update(sale); return Task.CompletedTask; }
    void Update(Sale sale) { }
}

#endregion

#region Achat
public interface IPurchaseRepository
{
    IReadOnlyCollection<Purchase> GetBetween(DateTime start, DateTime end);
    void Add(Purchase purchase);
    Task<IReadOnlyCollection<Purchase>> GetBetweenAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default) => Task.FromResult(GetBetween(start, end));
    Task AddAsync(Purchase purchase, CancellationToken cancellationToken = default) { Add(purchase); return Task.CompletedTask; }
}

#endregion

#region Frais
public interface IExpenseRepository
{
    IReadOnlyCollection<Expense> GetBetween(DateOnly start, DateOnly end);
    void Add(Expense expense);
    Task<IReadOnlyCollection<Expense>> GetBetweenAsync(DateOnly start, DateOnly end, CancellationToken cancellationToken = default) => Task.FromResult(GetBetween(start, end));
    Task AddAsync(Expense expense, CancellationToken cancellationToken = default) { Add(expense); return Task.CompletedTask; }
}

public interface IStockMovementRepository
{
    int NextId();
    IReadOnlyCollection<StockMovement> GetBetween(DateTime? start, DateTime? end);
    void Add(StockMovement movement);
    Task<int> NextIdAsync(CancellationToken cancellationToken = default) => Task.FromResult(NextId());
    Task<IReadOnlyCollection<StockMovement>> GetBetweenAsync(DateTime? start, DateTime? end, CancellationToken cancellationToken = default) => Task.FromResult(GetBetween(start, end));
    Task AddAsync(StockMovement movement, CancellationToken cancellationToken = default) { Add(movement); return Task.CompletedTask; }
}
#endregion

#region Unit Of Work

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
