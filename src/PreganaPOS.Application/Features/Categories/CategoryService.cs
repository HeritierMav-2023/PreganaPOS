using PreganaPOS.Application.Abstractions;
using PreganaPOS.Domain.Entities.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PreganaPOS.Application.Features.Categories
{

    #region Commands Categories

    public sealed record CreateCategoryCommand(
    string Name,
    string? Description);

    public sealed record UpdateCategoryCommand(
        int Id,
        string Name,
        string? Description);

    #endregion
    public sealed class CategoryService(
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {

        //1- Method  get all categories
        public Task<IReadOnlyCollection<Category>> GetAllAsync(
        CancellationToken cancellationToken = default) => categoryRepository.GetAllAsync(cancellationToken);


        //2- Method get category by id
        public async Task<Category> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
        {
            var category = await categoryRepository.GetByIdAsync(
                id,
                cancellationToken);

            return category
                ?? throw new KeyNotFoundException(
                    $"La catégorie {id} est introuvable.");
        }

        //3- Method create category
        public async Task<int> CreateAsync(
        CreateCategoryCommand command,
        CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            // existing category check
            var existingCategory = await categoryRepository.GetByNameAsync(
                command.Name,
                cancellationToken);

            if (existingCategory is not null)
            {
                throw new InvalidOperationException(
                "Une catégorie portant ce nom existe déjà.");
            }

            // Create a new category
            var category = Category.Create(
                command.Name,
                command.Description);

            // Save the category to the database
            await unitOfWork.ExecuteAsync(async token =>
            {
                await categoryRepository.AddAsync(category, token);
            }, cancellationToken);

            // Return the ID of the newly created category
            return category.Id;
        }

        //4- Method update category
        public async Task UpdateAsync(
        UpdateCategoryCommand command,
        CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            
            await unitOfWork.ExecuteAsync(async token =>
            {
                // Retrieve the category to be updated from the database
                var category = await categoryRepository.GetByIdAsync(
                    command.Id,
                    token);

                // Check if the category exists
                if (category is null)
                {
                    throw new KeyNotFoundException(
                        $"La catégorie {command.Id} est introuvable.");
                }

                // Check if a category with the same name already exists
                var existingCategory = await categoryRepository.GetByNameAsync(
                    command.Name,
                    token);

                // Check if the existing category is not null and has a different ID than the category being updated
                if (existingCategory is not null && 
                    existingCategory.Id != category.Id)
                {
                    throw new InvalidOperationException(
                        "Une catégorie portant ce nom existe déjà.");
                }

                // Update the category with the new values
                category.Update(
                    command.Name,
                    command.Description);

                // Save the updated category to the database
                categoryRepository.Update(category);
            }, cancellationToken);
        }
    }
}
