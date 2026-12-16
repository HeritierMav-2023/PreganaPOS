using PreganaPOS.Application.Abstractions;
using PreganaPOS.Application.Common.Interfaces;
using PreganaPOS.Application.Common.Results;
using GoodsAggregate = PreganaPOS.Domain.Entities.Goods.Goods;
using ApplicationUnitOfWork = PreganaPOS.Application.Common.Interfaces.IUnitOfWork;


namespace PreganaPOS.Application.Features.Goods.Commands
{
    #region I- Command CreateGoods

    /// <summary>///
    /// Commande de création d'un aggrégat Goods
    /// </summary>
    public sealed record CreateGoodsCommand(
        string Name,
        decimal Price,
        int CategoryId,
        int Quantity,
        decimal Cost,
        string Type,
        string Barcode,
        decimal Earned,
        string Datex,
        string Datee
        ): ICommand<Guid>;

    #endregion


    #region II- Create GoodsCommand Handler

    
    /// <summary>
    /// Gestionnaire de création d'un agrégat Goods.
    /// </summary>
    public sealed class CreateGoodsCommandHandler
    : ICommandHandler<CreateGoodsCommand, Guid>
    {
        #region 1- Proprietes privates

        // Référence au dépôt de l'agrégat Goods
        private readonly IGoodsRepository _goodsRepository;
        private readonly ApplicationUnitOfWork _unitOfWork;

        #endregion
        
        #region 2- Constructeur

        // Constructeur du gestionnaire de création d'un agrégat Goods.
        public CreateGoodsCommandHandler(
            IGoodsRepository goodsRepository,
            ApplicationUnitOfWork unitOfWork)
        {
            ArgumentNullException.ThrowIfNull(goodsRepository);
            ArgumentNullException.ThrowIfNull(unitOfWork);

            _goodsRepository = goodsRepository;
            _unitOfWork = unitOfWork;
        }
        #endregion

        #region 3- Methode Handler

        
        // Gestionnaire de la commande de création d'un agrégat Goods.
        public async Task<Result<Guid>> HandleAsync(
            CreateGoodsCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            cancellationToken.ThrowIfCancellationRequested();

            // Création de l'agrégat Goods à partir de la commande
            var goods = GoodsAggregate.Create(
                command.Name,
                command.Price,
                command.CategoryId,
                command.Quantity,
                command.Cost,
                command.Type,
                command.Barcode,
                command.Earned,
                command.Datex,
                command.Datee
                );

            // Ajout de l'agrégat Goods au dépôt et commit de l'unité de travail
            await _goodsRepository.AddAsync(goods, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            // Retourne l'identifiant de l'agrégat Goods créé
            return Result<Guid>.Success(goods.Id.Value);
        }
        #endregion
    }

    #endregion
}
