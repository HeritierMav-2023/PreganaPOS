using PreganaPOS.Application.Abstractions;
using PreganaPOS.Application.Common.Interfaces;
using PreganaPOS.Application.Common.Results;
using PreganaPOS.Application.Features.Goods.Dtos;

namespace PreganaPOS.Application.Features.Goods.Queries
{

    #region I- Query Goods Items
    /// <summary>
    /// Requête de récupération de tous les Goods.
    /// </summary>
    public sealed record GetGoodsQuery
        : IQuery<IReadOnlyCollection<GoodsDto>>;

    #endregion

    #region II- GetGoods Handler

    /// <summary>
    /// Gestionnaire de récupération des Goods.
    /// </summary>
    public sealed class GetGoodsQueryHandler
    : IQueryHandler<GetGoodsQuery, IReadOnlyCollection<GoodsDto>>
    {

        //1- The repository for accessing goods data.
        private readonly IGoodsRepository _goodsRepository;

        //2- Constructor to inject the goods repository.
        public GetGoodsQueryHandler(IGoodsRepository goodsRepository)
        {
            ArgumentNullException.ThrowIfNull(goodsRepository);
            _goodsRepository = goodsRepository;
        }

        //3- HandleAsync method to process the query and return the result.
        public async Task<Result<IReadOnlyCollection<GoodsDto>>> HandleAsync(
            GetGoodsQuery query, CancellationToken cancellationToken = default)
        {
            // Validate the query parameter to ensure it's not null or empty.
            ArgumentException.ThrowIfNullOrEmpty(query?.ToString(), nameof(query));

            var goods = await _goodsRepository.GetAllAsync(cancellationToken);

            var result = goods
            .Select(g => new GoodsDto(
                g.Id.Value,
                g.Name,
                g.Price.Amount,
                g.CategoryId,
                g.Quantity,
                g.Cost,
                g.Type,
                g.Barcode,
                g.Earned,
                g.Datex,
                g.Datee))
            .ToArray();

            return Result<IReadOnlyCollection<GoodsDto>>.Success(result);
        }
    }
    #endregion

}
