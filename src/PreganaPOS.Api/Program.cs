using Microsoft.EntityFrameworkCore;
using PreganaPOS.Api;
using PreganaPOS.Application.Abstractions;
using PreganaPOS.Application.Dashboard;
using PreganaPOS.Application.Products;
using PreganaPOS.Application.Sales;
using PreganaPOS.Application.Inventory;
using PreganaPOS.Infrastructure.Backups;
using PreganaPOS.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddDbContext<PreganaPosDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PreganaPos")));

#region Injection de Dépendance

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.Configure<FirebaseStorageOptions>(builder.Configuration.GetSection("FirebaseStorage"));
builder.Services.AddSingleton<IBackupService, FirebaseStorageBackupService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CreateSaleService>();
builder.Services.AddScoped<SaleQueryService>();
builder.Services.AddScoped<ReturnSaleService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<DashboardService>();

#endregion

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(options => options.RouteTemplate = "swagger/{documentName}/swagger.json");
    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = "swagger";
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "PreganaPOS.Api v1");
    });
}

app.UseHttpsRedirection();

#region Map Post Produit


app.MapPost("/api/products", async (CreateProductCommand command, ProductService service, CancellationToken cancellationToken) =>
{
    var product = await service.CreateAsync(command, cancellationToken);
    return Results.Created($"/api/products/{product.Id}", product);
})
    .WithName("CreateProduct")
    .WithSummary("Créer un produit")
    .Produces<ProductDto>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status409Conflict);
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
    var query = new ProductSearchQuery(name, code, categoryId, includeInactive, page == 0 ? 1 : page, pageSize == 0 ? 20 : pageSize);
    return Results.Ok(await service.SearchAsync(query, cancellationToken));
})
    .WithName("SearchProducts")
    .WithSummary("Rechercher les produits")
    .Produces<PagedResult<ProductDto>>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status400BadRequest);
#endregion

#region Map Post Ventes


app.MapPost("/api/sales", async (CreateSaleCommand command, CreateSaleService service, CancellationToken cancellationToken) =>
{
    var sale = await service.ExecuteAsync(command, cancellationToken);
    return Results.Created($"/api/sales/{sale.Id}", sale);
})
    .WithName("CreateSale")
    .WithSummary("Créer une vente")
    .Produces<SaleDto>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status409Conflict);

app.MapGet("/api/sales", async (DateTime? start, DateTime? end, SaleQueryService service, CancellationToken cancellationToken) =>
{
    return Results.Ok(await service.GetAsync(start, end, cancellationToken));
})
    .WithName("GetSales")
    .WithSummary("Lister les ventes avec filtre de dates")
    .Produces<IReadOnlyCollection<SaleDto>>(StatusCodes.Status200OK);

app.MapGet("/api/sales/{id:int}", async (int id, SaleQueryService service, CancellationToken cancellationToken) =>
{
    return Results.Ok(await service.GetByIdAsync(id, cancellationToken));
})
    .WithName("GetSaleById")
    .WithSummary("Consulter une vente")
    .Produces<SaleDto>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status404NotFound);

app.MapPost("/api/sales/{id:int}/return", async (int id, ReturnSaleCommand command, ReturnSaleService service, CancellationToken cancellationToken) =>
{
    var saleReturn = await service.ExecuteAsync(id, command, cancellationToken);
    return Results.Ok(saleReturn);
})
    .WithName("ReturnSale")
    .WithSummary("Retourner des articles d’une vente")
    .Produces<SaleReturnDto>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status409Conflict);

#endregion

#region Map Inventaire

app.MapGet("/api/inventory", async (InventoryService service, CancellationToken cancellationToken) =>
{
    return Results.Ok(await service.GetAsync(cancellationToken));
})
    .WithName("GetInventory")
    .WithSummary("Consulter le stock courant")
    .Produces<IReadOnlyCollection<InventoryItemDto>>(StatusCodes.Status200OK);

app.MapGet("/api/inventory/low-stock", async (int? threshold, InventoryService service, CancellationToken cancellationToken) =>
{
    return Results.Ok(await service.GetLowStockAsync(threshold ?? 5, cancellationToken));
})
    .WithName("GetLowStock")
    .WithSummary("Lister les produits à stock faible")
    .Produces<IReadOnlyCollection<InventoryItemDto>>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status400BadRequest);

app.MapGet("/api/inventory/movements", async (DateTime? start, DateTime? end, InventoryService service, CancellationToken cancellationToken) =>
{
    return Results.Ok(await service.GetMovementsAsync(start, end, cancellationToken));
})
    .WithName("GetStockMovements")
    .WithSummary("Historiser et consulter les mouvements de stock")
    .Produces<IReadOnlyCollection<StockMovementDto>>(StatusCodes.Status200OK);

app.MapPost("/api/inventory/{productId:int}/entries", async (int productId, StockMovementRequest request, InventoryService service, CancellationToken cancellationToken) =>
{
    var movement = await service.RecordEntryAsync(productId, request.Quantity, request.Reason, cancellationToken);
    return Results.Created($"/api/inventory/movements/{movement.Id}", movement);
})
    .WithName("RecordStockEntry")
    .WithSummary("Enregistrer une entrée de stock")
    .Produces<StockMovementDto>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound);

app.MapPost("/api/inventory/{productId:int}/outputs", async (int productId, StockMovementRequest request, InventoryService service, CancellationToken cancellationToken) =>
{
    var movement = await service.RecordOutputAsync(productId, request.Quantity, request.Reason, cancellationToken);
    return Results.Created($"/api/inventory/movements/{movement.Id}", movement);
})
    .WithName("RecordStockOutput")
    .WithSummary("Enregistrer une sortie de stock")
    .Produces<StockMovementDto>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status409Conflict);

#endregion

#region Map Get Dashboard

app.MapGet("/api/dashboard", async (DateTime? start, DateTime? end, int? lowStockThreshold, DashboardService service, CancellationToken cancellationToken) =>
{
    var from = start ?? DateTime.UtcNow.Date;
    var to = end ?? DateTime.UtcNow;
    return Results.Ok(await service.GetAsync(from, to, lowStockThreshold ?? 5, cancellationToken));
})
    .WithName("GetDashboard")
    .WithSummary("Consulter le tableau de bord")
    .Produces<DashboardDto>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status400BadRequest);
#endregion

app.Run();

public sealed record StockMovementRequest(int Quantity, string Reason);
