using Microsoft.AspNetCore.Mvc;
using PreganaPOS.Application.Products;

namespace PreganaPOS.API.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(ProductService products) : ControllerBase
{
    /// <summary>
    /// Recherche les produits avec pagination et filtres optionnels.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ProductDto>>> Search(
        [FromQuery] string? name,
        [FromQuery] string? code,
        [FromQuery] int? categoryId,
        [FromQuery] bool includeInactive = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ProductSearchQuery(
            name,
            code,
            categoryId,
            includeInactive,
            page,
            pageSize);

        return Ok(await products.SearchAsync(query, cancellationToken));
    }

    /// <summary>
    /// Crée un nouveau produit.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] CreateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await products.CreateAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    /// <summary>
    /// Récupère un produit par son identifiant.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetById(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await products.SearchAsync(
            new ProductSearchQuery(null, null, null, true, 1, int.MaxValue),
            cancellationToken);

        var product = result.Items.FirstOrDefault(item => item.Id == id);
        return product is null ? NotFound() : Ok(product);
    }

    /// <summary>
    /// Met à jour un produit.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDto>> Update(
        int id,
        [FromBody] UpdateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await products.UpdateAsync(id, command, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    /// <summary>
    /// Désactive un produit sans supprimer son historique.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await products.DeleteAsync(id, cancellationToken)
            ? NoContent()
            : NotFound();
    }
}
