using Microsoft.AspNetCore.Mvc;
using PreganaPOS.API.Contracts.Goods;
using PreganaPOS.Application.Features.Goods.Dtos;
using PreganaPOS.Application.Features.Goods.Services;
using PreganaPOS.Domain.Common;
using PreganaPOS.Domain.Entities.Goods;

namespace PreganaPOS.API.Controllers;

[ApiController]
[Route("api/goods")]
public sealed class GoodsController(GoodsService goodsService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<GoodsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<GoodsDto>>> GetAll(
        CancellationToken cancellationToken = default)
    {
        var goods = await goodsService.GetAllGoodsAsync(cancellationToken);
        return Ok(goods.Select(GoodsMappings.ToDto).ToArray());
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(IReadOnlyCollection<GoodsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<GoodsDto>>> Search(
        [FromQuery] string? name,
        [FromQuery] string? barcode,
        [FromQuery] int? categoryId,
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var goods = await goodsService.SearchGoodsAsync(
            name,
            barcode,
            categoryId,
            includeInactive,
            cancellationToken);

        return Ok(goods.Select(GoodsMappings.ToDto).ToArray());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GoodsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GoodsDto>> GetById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var goods = await goodsService.GetGoodsByIdAsync(new GoodsId(id), cancellationToken);
            return Ok(GoodsMappings.ToDto(goods));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (DomainException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpGet("barcode/{barcode}")]
    [ProducesResponseType(typeof(GoodsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GoodsDto>> GetByBarcode(
        string barcode,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var goods = await goodsService.GetGoodsByBarcodeAsync(barcode, cancellationToken);
            return Ok(GoodsMappings.ToDto(goods));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(GoodsDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GoodsDto>> Create(
        [FromBody] CreateGoodsRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var goods = request.ToEntity();

            await goodsService.CreateGoodsAsync(goods, cancellationToken);
            var dto = GoodsMappings.ToDto(goods);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }
        catch (DomainException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPatch("{id:guid}/price")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangePrice(
        Guid id,
        [FromBody] ChangeGoodsPriceRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await goodsService.ChangePriceAsync(new GoodsId(id), request.Price, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (DomainException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("{id:guid}/stock/increase")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> IncreaseStock(
        Guid id,
        [FromBody] ChangeGoodsStockRequest request,
        CancellationToken cancellationToken = default)
        => ChangeStock(id, request.Quantity, increase: true, cancellationToken);

    [HttpPost("{id:guid}/stock/decrease")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> DecreaseStock(
        Guid id,
        [FromBody] ChangeGoodsStockRequest request,
        CancellationToken cancellationToken = default)
        => ChangeStock(id, request.Quantity, increase: false, cancellationToken);

    [HttpPost("{id:guid}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken = default)
        => ChangeStatus(id, activate: true, cancellationToken);

    [HttpPost("{id:guid}/deactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken = default)
        => ChangeStatus(id, activate: false, cancellationToken);

    private async Task<IActionResult> ChangeStock(
        Guid id,
        int quantity,
        bool increase,
        CancellationToken cancellationToken)
    {
        try
        {
            var goodsId = new GoodsId(id);
            if (increase)
            {
                await goodsService.IncreaseStockAsync(goodsId, quantity, cancellationToken);
            }
            else
            {
                await goodsService.DecreaseStockAsync(goodsId, quantity, cancellationToken);
            }

            return NoContent();
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (DomainException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    private async Task<IActionResult> ChangeStatus(
        Guid id,
        bool activate,
        CancellationToken cancellationToken)
    {
        try
        {
            var goodsId = new GoodsId(id);
            if (activate)
            {
                await goodsService.ActivateAsync(goodsId, cancellationToken);
            }
            else
            {
                await goodsService.DeactivateAsync(goodsId, cancellationToken);
            }

            return NoContent();
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (DomainException exception)
        {
            return BadRequest(exception.Message);
        }
    }

}
