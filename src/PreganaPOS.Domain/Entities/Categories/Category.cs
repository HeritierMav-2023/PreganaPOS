using PreganaPOS.Domain.Common;

namespace PreganaPOS.Domain.Entities.Categories;

/// <summary>
/// Représente une catégorie de marchandises.
/// </summary>
public sealed class Category : AggregateRoot<int>
{
    #region Propriétes 

    public string Name { get; private set; }
    public string? Description { get; private set; }

    #endregion

    #region Constructeur

    public Category(
        string name, 
        string? description = null) 
        : base(0)
    {
        SetName(name);
        Description = NormalizeDescription(description);
    }
    

    private Category()
    {
        Name = string.Empty;
    }
    #endregion

    #region Methodes

    /// <summary>
    /// Crée une nouvelle instance de la catégorie.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="description"></param>
    /// <returns></returns>
    public static Category Create(
       string name,
       string? description = null)
    {
        return new Category(name, description);
    }

    /// <summary>
    /// Met à jour les propriétés de la catégorie.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="description"></param>
    public void Update(
        string name,
        string? description = null)
    {
        SetName(name);
        Description = NormalizeDescription(description);
    }


    /// <summary>
    /// Validation du nom de la catégorie
    /// </summary>
    /// <param name="name"></param>
    /// <exception cref="DomainException"></exception>
    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException(
                "Le nom de la catégorie est obligatoire.");
        }

        Name = name.Trim();
    }

    /// <summary>
    /// // Validation de la description de la catégorie
    /// </summary>
    /// <param name="description"></param>
    /// <returns></returns>
    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }
    #endregion
}
