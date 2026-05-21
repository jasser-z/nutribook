using NutriBook.Models;

namespace NutriBook.Services;

// Service interface for recipe-related operations. Offers methods for CRUD
// operations and for producing small analytics DTOs used by the dashboard.
public interface IRecipeService
{
    // Get all recipes with optional filtering by search text, category, or cuisine.
    Task<List<Recipe>> GetAllAsync(string? searchText = null, RecipeCategory? category = null, CuisineType? cuisine = null);

    // Retrieve a recipe by id, including its ingredient relations.
    Task<Recipe?> GetByIdAsync(int id);

    // Add a new recipe and its related RecipeIngredient rows.
    Task AddRecipeAsync(Recipe recipe, List<RecipeIngredient> ingredients);

    // Update a recipe and replace its ingredient join rows.
    Task UpdateRecipeAsync(Recipe recipe, List<RecipeIngredient> ingredients);

    // Remove a recipe by id.
    Task DeleteRecipeAsync(int id);

    // Analytics: average calories by recipe category (for dashboard chart)
    Task<List<CategoryStat>> GetAverageCaloriesByCategoryAsync();

    // Analytics: recipe counts grouped by cuisine (for donut chart)
    Task<List<CuisineStat>> GetRecipeCountByCuisineAsync();
}
