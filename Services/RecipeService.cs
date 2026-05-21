using Microsoft.EntityFrameworkCore;
using NutriBook.Data;
using NutriBook.Models;

namespace NutriBook.Services;

// Implements `IRecipeService`. Handles querying recipes with eager loading
// of related ingredients, creating/updating join rows, and producing simple
// analytics DTOs used by the dashboard.
public class RecipeService : IRecipeService
{
    private readonly AppDbContext _context;

    public RecipeService(AppDbContext context)
    {
        _context = context;
    }

    // Get recipes with optional filters. `Include` + `ThenInclude` eager loads
    // RecipeIngredients and the referenced Ingredient for each recipe so that
    // computed properties (TotalCalories) can access Ingredient.CaloriesPerUnit
    // without extra database calls.
    public async Task<List<Recipe>> GetAllAsync(string? searchText = null, RecipeCategory? category = null, CuisineType? cuisine = null)
    {
        IQueryable<Recipe> query = _context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            // Case-insensitive contains by lowering both sides.
            query = query.Where(r => r.Name.ToLower().Contains(searchText.ToLower()));
        }

        if (category.HasValue)
        {
            query = query.Where(r => r.Category == category.Value);
        }

        if (cuisine.HasValue)
        {
            query = query.Where(r => r.CuisineType == cuisine.Value);
        }

        return await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    // Retrieve a single recipe and its ingredients for detailed view/edit.
    public async Task<Recipe?> GetByIdAsync(int id)
    {
        return await _context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    // Adds a recipe and then inserts the related RecipeIngredient rows.
    public async Task AddRecipeAsync(Recipe recipe, List<RecipeIngredient> ingredients)
    {
        recipe.CreatedAt = DateTime.Now;
        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        // After saving the recipe we have its database-generated Id, so set
        // RecipeId on each join row and save those.
        foreach (var ri in ingredients)
        {
            ri.RecipeId = recipe.Id;
            _context.RecipeIngredients.Add(ri);
        }
        await _context.SaveChangesAsync();
    }

    // Update a recipe by replacing its existing join rows with the provided
    // ingredient list. This is simpler than a diff-based update for small apps.
    public async Task UpdateRecipeAsync(Recipe recipe, List<RecipeIngredient> ingredients)
    {
        var oldIngredients = await _context.RecipeIngredients
            .Where(ri => ri.RecipeId == recipe.Id)
            .ToListAsync();
        _context.RecipeIngredients.RemoveRange(oldIngredients);

        _context.Recipes.Update(recipe);

        foreach (var ri in ingredients)
        {
            _context.RecipeIngredients.Add(new RecipeIngredient
            {
                RecipeId = recipe.Id,
                IngredientId = ri.IngredientId,
                Quantity = ri.Quantity
            });
        }

        await _context.SaveChangesAsync();
    }

    // Remove a recipe by id. Note: cascade behavior depends on EF configuration
    // and database settings for the related join rows.
    public async Task DeleteRecipeAsync(int id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe != null)
        {
            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();
        }
    }

    // Produce aggregated category statistics (average calories per serving
    // and number of recipes) used by the dashboard charts.
    public async Task<List<CategoryStat>> GetAverageCaloriesByCategoryAsync()
    {
        var recipes = await _context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .ToListAsync();

        return recipes
            .GroupBy(r => r.Category.ToString())
            .Select(g => new CategoryStat
            {
                CategoryName = g.Key,
                AverageCalories = Math.Round(g.Average(r => r.CaloriesPerServing), 1),
                RecipeCount = g.Count()
            })
            .ToList();
    }

    // Produce a simple count of recipes by cuisine type for the donut chart.
    public async Task<List<CuisineStat>> GetRecipeCountByCuisineAsync()
    {
        var recipes = await _context.Recipes.ToListAsync();

        return recipes
            .GroupBy(r => r.CuisineType.ToString())
            .Select(g => new CuisineStat
            {
                CuisineName = g.Key,
                Count = g.Count()
            })
            .ToList();
    }
}
