using NutriBook.Models;

namespace NutriBook.Services;

public interface IIngredientService
{
    // Get all ingredients; optional search text filters by name.
    Task<List<Ingredient>> GetAllAsync(string? searchText = null);

    // Retrieve a single ingredient by its primary key.
    Task<Ingredient?> GetByIdAsync(int id);

    // Add a new ingredient to the catalog.
    Task AddIngredientAsync(Ingredient ingredient);

    // Update an existing ingredient's properties.
    Task UpdateIngredientAsync(Ingredient ingredient);

    // Delete an ingredient by id.
    Task DeleteIngredientAsync(int id);

    // Helper: check if an ingredient is referenced by any recipe
    // (used to prevent deleting ingredients that are in use).
    Task<bool> IsUsedInRecipesAsync(int id);
}
