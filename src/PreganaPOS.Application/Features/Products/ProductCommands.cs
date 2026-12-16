using PreganaPOS.Application.Abstractions;
using PreganaPOS.Domain.Entities;

namespace PreganaPOS.Application.Features.Products;

///// <summary>
///// Command to create a new product
///// </summary>
///// <param name="Code"></param>
///// <param name="Name"></param>
///// <param name="Description"></param>
///// <param name="PurchasePrice"></param>
///// <param name="SalePrice"></param>
///// <param name="QuantityInStock"></param>
///// <param name="CategoryId"></param>
//public sealed record CreateProductCommand(
//    string Code,
//    string Name,
//    string? Description,
//    decimal PurchasePrice,
//    decimal SalePrice,
//    int QuantityInStock,
//    int CategoryId);

//public sealed record UpdateProductCommand(
//    string Code,
//    string Name,
//    string? Description,
//    decimal PurchasePrice,
//    decimal SalePrice,
//    int QuantityInStock,
//    int CategoryId);

///// <summary>
///// Query to search for products with optional filters and pagination
///// </summary>
///// <param name="Name"></param>
///// <param name="Code"></param>
///// <param name="CategoryId"></param>
///// <param name="IncludeInactive"></param>
///// <param name="Page"></param>
///// <param name="PageSize"></param>
//public sealed record ProductSearchQuery(
//    string? Name,
//    string? Code,
//    int? CategoryId,
//    bool IncludeInactive = false,
//    int Page = 1,
//    int PageSize = 20);

///// <summary>   
///// Data Transfer Object (DTO) representing a product
///// </summary>
//public sealed record ProductDto(
//    int Id,
//    string Code,
//    string Name,
//    string? Description,
//    decimal PurchasePrice,
//    decimal SalePrice,
//    int QuantityInStock,
//    int CategoryId,
//    bool IsActive);

///// <summary>
///// Represents a paginated result set
///// </summary>
//public sealed record PagedResult<T>(IReadOnlyCollection<T> Items, int Page, int PageSize, int TotalCount);

///// <summary>
///// Service class responsible for handling product-related operations
///// </summary>
///// <param name="products"></param>
///// <param name="categories"></param>
////public sealed class ProductService(IProductRepository products, ICategoryRepository categories)
////{
////    public ProductDto Create(CreateProductCommand command)
////    {
////        ArgumentNullException.ThrowIfNull(command);

////        if (categories.GetById(command.CategoryId) is null)
////        {
////            throw new KeyNotFoundException("La catégorie est introuvable.");
////        }

////        if (products.GetByCode(command.Code) is not null)
////        {
////            throw new InvalidOperationException("Le code produit existe déjà.");
////        }

////        var product = new Product(
////            command.Code, command.Name, 
////            command.Description, 
////            command.PurchasePrice, 
////            command.SalePrice, 
////            command.QuantityInStock,
////            command.CategoryId);

////        products.Add(product);
////        return ToDto(product);
////    }

////    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductCommand command, CancellationToken cancellationToken = default)
////    {
////        ArgumentNullException.ThrowIfNull(command);

////        var product = await products.GetByIdAsync(id, cancellationToken);
////        if (product is null)
////        {
////            return null;
////        }

////        if (await products.GetByCodeAsync(command.Code, cancellationToken) is { } existing
////            && existing.Id != id)
////        {
////            throw new InvalidOperationException("Le code produit existe déjà.");
////        }

////        if (await categories.GetByIdAsync(command.CategoryId, cancellationToken) is null)
////        {
////            throw new KeyNotFoundException("La catégorie est introuvable.");
////        }

////        product.Update(
////            command.Code,
////            command.Name,
////            command.Description,
////            command.PurchasePrice,
////            command.SalePrice,
////            command.QuantityInStock,
////            command.CategoryId);

////        await products.UpdateAsync(product, cancellationToken);
////        return ToDto(product);
////    }

////    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
////    {
////        var product = await products.GetByIdAsync(id, cancellationToken);
////        if (product is null)
////        {
////            return false;
////        }

////        product.Deactivate();
////        await products.UpdateAsync(product, cancellationToken);
////        return true;
////    }

////    /// <summary>
////    /// Asynchronously creates a new product based on the provided command
////    /// </summary>
////    /// <param name="command"></param>
////    /// <param name="cancellationToken"></param>
////    /// <returns></returns>
////    /// <exception cref="KeyNotFoundException"></exception>
////    /// <exception cref="InvalidOperationException"></exception>
////    public async Task<ProductDto> CreateAsync(CreateProductCommand command, CancellationToken cancellationToken = default)
////    {
////        ArgumentNullException.ThrowIfNull(command);
////        if (await categories.GetByIdAsync(command.CategoryId, cancellationToken) is null)
////        {
////            throw new KeyNotFoundException("La catégorie est introuvable.");
////        }

////        if (await products.GetByCodeAsync(command.Code, cancellationToken) is not null)
////        {
////            throw new InvalidOperationException("Le code produit existe déjà.");
////        }

////        var product = new Product(command.Code, command.Name, command.Description, command.PurchasePrice, command.SalePrice, command.QuantityInStock, command.CategoryId);
////        await products.AddAsync(product, cancellationToken);
////        return ToDto(product);
////    }

////    /// <summary>
////    /// Searches for products based on the provided query parameters and returns a paginated result
////    /// </summary>
////    /// <param name="query"></param>
////    /// <returns></returns>
////    public PagedResult<ProductDto> Search(ProductSearchQuery query)
////    {
////        ArgumentNullException.ThrowIfNull(query);
////        ValidatePaging(query);
////        var all = products.Search(query.Name, query.Code, query.CategoryId, query.IncludeInactive);
////        return ToPage(all, query);
////    }

////    /// <summary>
////    /// Asynchronously searches for products based on the provided query parameters and returns a paginated result
////    /// </summary>
////    /// <param name="query"></param>
////    /// <param name="cancellationToken"></param>
////    /// <returns></returns>
////    public async Task<PagedResult<ProductDto>> SearchAsync(ProductSearchQuery query, CancellationToken cancellationToken = default)
////    {
////        ArgumentNullException.ThrowIfNull(query);
////        ValidatePaging(query);
////        var all = await products.SearchAsync(query.Name, query.Code, query.CategoryId, query.IncludeInactive, cancellationToken);
////        return ToPage(all, query);
////    }

////    /// <summary>
////    /// Validates the paging parameters in the provided query, ensuring that both page and page size are positive integers
////    /// </summary>
////    /// <param name="query"></param>
////    /// <exception cref="ArgumentOutOfRangeException"></exception>
////    private static void ValidatePaging(ProductSearchQuery query)
////    {
////        if (query.Page < 1 || query.PageSize < 1)
////        {
////            throw new ArgumentOutOfRangeException(nameof(query), "La page et la taille doivent être positives.");
////        }
////    }

////    /// <summary>
////    /// Converts a collection of products into a paginated result set based on the provided query parameters
////    /// </summary>
////    /// <param name="all"></param>
////    /// <param name="query"></param>
////    /// <returns></returns>
////    private static PagedResult<ProductDto> ToPage(IReadOnlyCollection<Product> all, ProductSearchQuery query)
////    {
////        var page = all.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).Select(ToDto).ToArray();
////        return new PagedResult<ProductDto>(page, query.Page, query.PageSize, all.Count);
////    }

////    /// <summary>
////    /// Converts a Product entity into its corresponding ProductDto representation
////    /// </summary>
////    /// <param name="product"></param>
////    /// <returns></returns>
////    private static ProductDto ToDto(Product product) => new(
////        product.Id,
////        product.Code,
////        product.Name,
////        product.Description,
////        product.PurchasePrice,
////        product.SalePrice,
////        product.QuantityInStock,
////        product.CategoryId,
////        product.IsActive);
////}