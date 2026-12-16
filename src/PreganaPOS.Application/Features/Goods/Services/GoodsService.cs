using PreganaPOS.Application.Abstractions;
using GoodsEntity = PreganaPOS.Domain.Entities.Goods.Goods;
using GoodsId = PreganaPOS.Domain.Entities.Goods.GoodsId;


namespace PreganaPOS.Application.Features.Goods.Services
{

    /// <summary>
    /// Represents a service for managing goods entities in the application.
    /// </summary>
    /// <param name="goodsRepository"></param>
    /// <param name="unitOfWork"></param>
    public sealed class GoodsService(
    IGoodsRepository goodsRepository,
    IUnitOfWork unitOfWork)
    {

        //1- Gets all goods asynchronously.
        public Task<IReadOnlyCollection<GoodsEntity>> GetAllGoodsAsync(
        CancellationToken cancellationToken = default)
        {
            return goodsRepository.GetAllAsync(cancellationToken);
        }

        //2- Gets a goods by ID asynchronously.
        public async Task<GoodsEntity> GetGoodsByIdAsync(
        GoodsId goodsId,
        CancellationToken cancellationToken = default)
        {
            var goods = await goodsRepository.GetByIdAsync(
                goodsId,
                cancellationToken);

            return goods
                ?? throw new KeyNotFoundException(
                    $"Goods with ID {goodsId} not found.");
        }

        //3- Gets a goods by barcode asynchronously.
        public async Task<GoodsEntity> GetGoodsByBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(barcode);

            var goods = await goodsRepository.GetByBarcodeAsync(
                barcode,
                cancellationToken);

            return goods
                ?? throw new KeyNotFoundException(
                    $"Goods with barcode '{barcode}' not found.");
        }

        //4- Searches for goods based on various criteria asynchronously.
        public Task<IReadOnlyCollection<GoodsEntity>> SearchGoodsAsync(
        string? name,
        string? barcode,
        int? category,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
        {
            return goodsRepository.SearchAsync(
                name,
                barcode,
                category,
                includeInactive,
                cancellationToken);
        }

        //5- Creates a new goods entity asynchronously.
        public async Task<GoodsId> CreateGoodsAsync(
        GoodsEntity goods,
        CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(goods);

            await unitOfWork.ExecuteAsync(async token =>
            {
                await goodsRepository.AddAsync(goods, token);
            }, cancellationToken);

            return goods.Id;
        }

        //6- Executes a mutation on a goods entity asynchronously.
        public Task ChangePriceAsync(
        GoodsId goodsId,
        decimal unitPrice,
        CancellationToken cancellationToken = default)
        {
            return ExecuteMutationAsync(
                goodsId,
                goods => goods.ChangePrice(unitPrice),
                cancellationToken);
        }

        //7- Executes a mutation on a goods entity asynchronously.
        public Task IncreaseStockAsync(
        GoodsId goodsId,
        int quantity,
        CancellationToken cancellationToken = default)
        {
            return ExecuteMutationAsync(
                goodsId,
                goods => goods.IncreaseStock(quantity),
                cancellationToken);
        }

        public Task DecreaseStockAsync(
        GoodsId goodsId,
        int quantity,
        CancellationToken cancellationToken = default)
        {
            return ExecuteMutationAsync(
                goodsId,
                goods => goods.DecreaseStock(quantity),
                cancellationToken);
        }

        public Task ActivateAsync(
            GoodsId goodsId,
            CancellationToken cancellationToken = default)
        {
            return ExecuteMutationAsync(
                goodsId,
                goods => goods.Activate(),
                cancellationToken);
        }

        public Task DeactivateAsync(
        GoodsId goodsId,
        CancellationToken cancellationToken = default)
        {
            return ExecuteMutationAsync(
                goodsId,
                goods => goods.Deactivate(),
                cancellationToken);
        }

        #region Methode Private
        private async Task ExecuteMutationAsync(
        GoodsId goodsId,
        Action<GoodsEntity> mutation,
        CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(mutation);

            await unitOfWork.ExecuteAsync(async token =>
            {
                var goods = await goodsRepository.GetByIdAsync(
                    goodsId,
                    token);

                if (goods is null)
                {
                    throw new KeyNotFoundException(
                        $"Goods with ID {goodsId} not found.");
                }

                mutation(goods);

                goodsRepository.Update(goods);

                await Task.CompletedTask;
            }, cancellationToken);
        }
        #endregion
    }
}
