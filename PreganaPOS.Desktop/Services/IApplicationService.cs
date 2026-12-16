using PreganaPOS.Application.Features.Goods.Dtos;

namespace PreganaPOS.Desktop.Services;

public interface IApplicationService
{
    Task<IReadOnlyCollection<GoodsDto>> GetGoodsAsync(
        CancellationToken cancellationToken = default);

    Task CreateGoodsAsync(
        GoodsDto goods,
        CancellationToken cancellationToken = default);

}

/*
   Je vais  creer une liste pour tester  (Goods ) pour faire un test unitaire  pour la methode CreateGoodsAsync  et GetGoodsAsync
   Avant  d'utilise un API (http) pour tester la methode CreateGoodsAsync  et GetGoodsAsync  je vais creer une liste pour tester  (Goods ) 
   pour faire un test unitaire  pour la methode CreateGoodsAsync  et GetGoodsAsync
 */

#region Mocking tests
// Ajoutez vos directives using / namespace habituels.
public class GoodsServiceMock : IApplicationService
{
    // Ordre : Id, Name, Price, CategoryId, Quantity, Cost, Type, Barcode, Earned, Datex, Datee
    private readonly List<GoodsDto> _goodsList = new()
    {
        new(Guid.NewGuid(), "Coca Cola",                2.50m,   1,   100,   1.25m, "Boisson",       "2000000000015",   1.25m, "2026-12-16", "2027-12-16"),
        new(Guid.NewGuid(), "Farine de blé 1kg",        1.20m,   2,    80,   0.70m, "Alimentaire",   "2000000000022",   0.50m, "2026-12-16", "2027-12-16"),
        new(Guid.NewGuid(), "Baguette tradition",       1.30m,   3,    60,   0.60m, "Boulangerie",   "2000000000039",   0.70m, "2026-12-16", "2026-12-19"),
        new(Guid.NewGuid(), "Tarte aux pommes",         8.90m,   4,    12,   5.20m, "Pâtisserie",    "2000000000046",   3.70m, "2026-12-16", "2026-12-20"),
        new(Guid.NewGuid(), "Steak haché x4",           6.90m,   5,    25,   4.50m, "Boucherie",     "2000000000053",   2.40m, "2026-12-16", "2026-12-21"),
        new(Guid.NewGuid(), "Filet de saumon 300g",     8.90m,   7,    18,   6.10m, "Poissonnerie",  "2000000000060",   2.80m, "2026-12-16", "2026-12-19"),
        new(Guid.NewGuid(), "Bananes 1kg",              1.90m,   8,  45.5,   1.10m, "Fruits",        "2000000000077",   0.80m, "2026-12-16", "2026-12-26"),
        new(Guid.NewGuid(), "Beurre doux 250g",         2.70m,   9,    70,   1.80m, "Laitier",       "2000000000084",   0.90m, "2026-12-16", "2027-01-15"),
        new(Guid.NewGuid(), "Chips nature 150g",        1.80m,  14,   150,   1.00m, "Snack",         "2000000000091",   0.80m, "2026-12-16", "2027-06-16"),
        new(Guid.NewGuid(), "Gel douche 400ml",         2.90m,  20,    90,   1.60m, "Hygiène",       "2000000000107",   1.30m, "2026-12-16", "2029-12-16"),
        new(Guid.NewGuid(), "Cahier 96 pages",          1.40m,  26,   200,   0.65m, "Papeterie",     "2000000000114",   0.75m, "2026-12-16", "2031-12-16"),
        new(Guid.NewGuid(), "Puzzle 1000 pièces",      12.90m,  31,    30,   7.50m, "Jeu",           "2000000000121",   5.40m, "2026-12-16", "2031-12-16"),
        new(Guid.NewGuid(), "Ballon de football",      19.90m,  42,    40,  11.00m, "Sport",         "2000000000138",   8.90m, "2026-12-16", "2031-12-16"),
        new(Guid.NewGuid(), "Marteau 500g",            11.90m,  46,    35,   6.80m, "Bricolage",     "2000000000145",   5.10m, "2026-12-16", "2031-12-16"),
        new(Guid.NewGuid(), "Téléviseur 43 pouces",   329.00m,  51,     8, 245.00m, "Électronique",  "2000000000152",  84.00m, "2026-12-16", "2031-12-16"),
        new(Guid.NewGuid(), "Smartphone 128Go",       249.00m,  53,    15, 182.00m, "Téléphonie",    "2000000000169",  67.00m, "2026-12-16", "2031-12-16"),
        new(Guid.NewGuid(), "Canapé 3 places",        499.00m,  57,     3, 320.00m, "Mobilier",      "2000000000176", 179.00m, "2026-12-16", "2031-12-16"),
        new(Guid.NewGuid(), "Biberon 260ml",            7.90m,  71,    55,   4.30m, "Bébé",          "2000000000183",   3.60m, "2026-12-16", "2031-12-16"),
        new(Guid.NewGuid(), "Café moulu 250g",          3.90m,  92,   120,   2.40m, "Café",          "2000000000190",   1.50m, "2026-12-16", "2027-12-16"),
        new(Guid.NewGuid(), "Spaghetti 500g",           1.20m,  97,     0,   0.65m, "Pâtes et Riz",  "2000000000206",   0.55m, "2026-12-16", "2027-12-16"), // rupture de stock
    };

    public Task<IReadOnlyCollection<GoodsDto>> GetGoodsAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyCollection<GoodsDto>)_goodsList.AsReadOnly());
    }

    public Task CreateGoodsAsync(GoodsDto goods, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(goods);

        _goodsList.Add(goods);
        return Task.CompletedTask;
    }
}
#endregion
