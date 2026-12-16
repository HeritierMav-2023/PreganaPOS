using PreganaPOS.Application.Abstractions;
using PreganaPOS.Application.Common.Interfaces;
using PreganaPOS.Application.Common.Results;
using PreganaPOS.Application.Features.Goods.Dtos;
using GoodsId = PreganaPOS.Domain.Entities.Goods.GoodsId;


namespace PreganaPOS.Application.Features.Goods.Queries
{
    #region I-GetsId Query

    // Query to retrieve a goods item by its unique identifier (GoodsId)
    public sealed record GetGoodsByIdQuery(Guid GoodsId) : IQuery<GoodsDto>;
    #endregion

    #region II- GetGoodsById Handler

    /// <summary>
    /// Handler for processing the GetGoodsByIdQuery.
    /// </summary>
    public sealed class GetGoodsByIdQueryHandler
    : IQueryHandler<GetGoodsByIdQuery, GoodsDto>
    {
        //1- The repository for accessing goods data.
        private readonly IGoodsRepository _goodsRepository;

        #region Constructor DI

        //Constructor to initialize the handler with the required repository.
        public GetGoodsByIdQueryHandler(IGoodsRepository goodsRepository)
        {
            ArgumentNullException.ThrowIfNull(goodsRepository);
            _goodsRepository = goodsRepository;
        }

        #endregion

        #region 3- Methode HandlerAsync

        //HandleAsync method to process the query and return the result.
        public async Task<Result<GoodsDto>> HandleAsync(
            GetGoodsByIdQuery query, 
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query); // Validate that the query is not null.
            cancellationToken.ThrowIfCancellationRequested(); // Check for cancellation before proceeding.

            GoodsId goodsId;

            try
            {
              goodsId = GoodsId.Create(query.GoodsId); // Create a GoodsId from the provided GUID.
            }
            catch (Exception ex)
            {
                return Result<GoodsDto>.Failure($"Invalid GoodsId: {ex.Message}");
            }

            var goods = await _goodsRepository.GetByIdAsync(
                goodsId, cancellationToken);
            if (goods is null)
            {
                return Result<GoodsDto>.Failure(
                    $"Goods with ID {query.GoodsId} not found.");
            }

            // Map the retrieved goods entity to a GoodsDto for returning as the result.
            var goodsDto = new GoodsDto(
                goods.Id.Value,
                goods.Name,
                goods.Price.Amount,
                goods.CategoryId,
                goods.Quantity,
                goods.Cost,
                goods.Type,
                goods.Barcode,
                goods.Earned,
                goods.Datex,
                goods.Datee);

            // Return a successful result containing the GoodsDto.
            return Result<GoodsDto>.Success(goodsDto);
        }
        #endregion
    }
    #endregion
}
