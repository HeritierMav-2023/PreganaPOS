using Microsoft.EntityFrameworkCore;
using PreganaPOS.Application.Abstractions;
using PreganaPOS.Application.Dashboard;
using PreganaPOS.Application.Products;
using PreganaPOS.Application.Sales;
using PreganaPOS.Infrastructure.Backups;
using PreganaPOS.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<PreganaPosDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PreganaPos")));

#region Injection de Dépendance

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.Configure<FirebaseStorageOptions>(builder.Configuration.GetSection("FirebaseStorage"));
builder.Services.AddSingleton<IBackupService, FirebaseStorageBackupService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CreateSaleService>();
builder.Services.AddScoped<DashboardService>();

#endregion

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

#region Map Post Produit


app.MapPost("/api/products", async (CreateProductCommand command, ProductService service, CancellationToken cancellationToken) =>
{
    try
    {
        var product = await service.CreateAsync(command, cancellationToken);
        return Results.Created($"/api/products/{product.Id}", product);
    }
    catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});
#endregion

#region Map Get Produits


app.MapGet("/api/products", async (
    string? name,
    string? code,
    int? categoryId,
    bool includeInactive,
    int page,
    int pageSize,
    ProductService service,
    CancellationToken cancellationToken) =>
{
    try
    {
        var query = new ProductSearchQuery(
            name,
            code,
            categoryId,
            includeInactive,
            page == 0 ? 1 : page,
            pageSize == 0 ? 20 : pageSize);
        return Results.Ok(await service.SearchAsync(query, cancellationToken));
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});
#endregion

#region Map Post Ventes


app.MapPost("/api/sales", async (CreateSaleCommand command, CreateSaleService service, CancellationToken cancellationToken) =>
{
    try
    {
        var sale = await service.ExecuteAsync(command, cancellationToken);
        return Results.Created($"/api/sales/{sale.Id}", sale);
    }
    catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});

#endregion

#region Map Get Dashboard

app.MapGet("/api/dashboard", async (DateTime? start, DateTime? end, int? lowStockThreshold, DashboardService service, CancellationToken cancellationToken) =>
{
    var from = start ?? DateTime.UtcNow.Date;
    var to = end ?? DateTime.UtcNow;
    try
    {
        return Results.Ok(await service.GetAsync(from, to, lowStockThreshold ?? 5, cancellationToken));
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});
#endregion

app.Run();