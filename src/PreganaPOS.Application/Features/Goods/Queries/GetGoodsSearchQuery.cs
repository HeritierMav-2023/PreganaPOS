using PreganaPOS.Application.Abstractions;
using PreganaPOS.Application.Common.Interfaces;
using PreganaPOS.Application.Common.Results;
using PreganaPOS.Application.Features.Goods.Dtos;

namespace PreganaPOS.Application.Features.Goods.Queries
{

    #region I- GetsSearch Query

 
    /// <summary>
    /// Requête de recherche paginée des agrégats Goods.
    /// </summary>
    public sealed record GetGoodsSearchQuery(
        string? Name = null,
        string? Barcode = null,
        int? CategoryId = null,
        bool IncludeInactive = false,
        int Page = 1,
        int PageSize = 20)
        : IQuery<PagedGoodsResult>;


    /// <summary>
    /// Résultat paginé d'une recherche Goods.
    /// </summary>
    public sealed record PagedGoodsResult(
        IReadOnlyCollection<GoodsDto> Items,
        int Page,
        int PageSize,
        int TotalCount);

    #endregion

    #region II- GetsSearch Handler

    /// <summary>
    /// Gestionnaire de recherche des Goods.
    /// </summary>
    public sealed class GoodsSearchQueryHandler
        : IQueryHandler<GetGoodsSearchQuery, PagedGoodsResult>
    {
        private readonly IGoodsRepository _goodsRepository;
        public GoodsSearchQueryHandler(IGoodsRepository goodsRepository)
        {
            ArgumentNullException.ThrowIfNull(goodsRepository);
            _goodsRepository = goodsRepository;
        }
        public async Task<Result<PagedGoodsResult>> HandleAsync(
            GetGoodsSearchQuery query,
            CancellationToken cancellationToken = default)
        {
            // Validation de la requête
            ArgumentNullException.ThrowIfNull(query);
            cancellationToken.ThrowIfCancellationRequested();

            // Validation de la pagination
            ValidatePaging(query);

            var goods = await _goodsRepository.SearchAsync(
                query.Name,
                query.Barcode,
                query.CategoryId,
                query.IncludeInactive,
                cancellationToken);


            // Total count of items before pagination
            var resultItems = goods
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(goods => new GoodsDto(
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
                    goods.Datee))
                .ToArray();

            var pagedResult = new PagedGoodsResult(
                resultItems,
                query.Page,
                query.PageSize,
                goods.Count());

            return Result<PagedGoodsResult>.Success(pagedResult);
        }

        /// <summary>
        /// Validation de la pagination
        /// </summary>
        private static void ValidatePaging(GetGoodsSearchQuery query)
        {
            if (query.Page < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(query.Page),
                    "La page doit être supérieure ou égale à 1.");
            }

            if (query.PageSize is < 1 or > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(query.PageSize),
                    "La taille de page doit être comprise entre 1 et 100.");
            }
        }
    }
    #endregion

    #region Règles Gestion
    /*
        •	elle ne crée ni ne modifie directement Goods ;
        •	elle utilise IGoodsRepository au lieu de IProductRepository ;
        •	elle ne contient aucune logique métier de l’agrégat ;
        •	elle transforme le domaine en GoodsDto ;
        •	elle effectue la pagination dans la couche Application ;
        •	elle applique les filtres disponibles dans Goods ;
        •	elle utilise GoodsId.Value et Price.Amount pour la projection ;
        •	elle limite la taille maximale d’une page à 100.
     
     */
    #endregion
}
