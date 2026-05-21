using Microsoft.EntityFrameworkCore;
using NutriBook.Data;
using NutriBook.Models;

namespace NutriBook.Services;

// Concrete implementation of `IIngredientService`. This class performs CRUD
// operations against the `Ingredients` DbSet and provides a small helper to
// check references from `RecipeIngredients`.
public class IngredientService : IIngredientService
{
    private readonly AppDbContext _context;

    public IngredientService(AppDbContext context)
    {
        _context = context;
    }

    // Return a list of ingredients. The query is built as an IQueryable so
    // filters are applied on the database side and only the final result is
    // materialized with `ToListAsync`.
    public async Task<List<Ingredient>> GetAllAsync(string? searchText = null)
    {
        IQueryable<Ingredient> query = _context.Ingredients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            // Simple contains filter on the Name property (case-sensitive by
            // default for SQLite unless configured otherwise).
            query = query.Where(i => i.Name.Contains(searchText));
        }

        return await query.OrderBy(i => i.Name).ToListAsync();
    }

    // Find by primary key using EF Core's FindAsync (fast if tracked in context).
    public async Task<Ingredient?> GetByIdAsync(int id)
    {
        return await _context.Ingredients.FindAsync(id);
    }

    // Add a new ingredient and persist changes.
    public async Task AddIngredientAsync(Ingredient ingredient)
    {
        _context.Ingredients.Add(ingredient);
        await _context.SaveChangesAsync();
    }

    // Update selected fields of an existing ingredient. We load the tracked
    // entity, modify properties and then save.
    public async Task UpdateIngredientAsync(Ingredient ingredient)
    {
        var existingIngredient = await _context.Ingredients.FindAsync(ingredient.Id);
        if (existingIngredient == null) return;

        existingIngredient.Name = ingredient.Name;
        existingIngredient.Unit = ingredient.Unit;
        existingIngredient.CaloriesPerUnit = ingredient.CaloriesPerUnit;

        await _context.SaveChangesAsync();
    }

    // Delete an ingredient if it exists. (Caller should check IsUsedInRecipes
    // before deleting to avoid removing referenced ingredients.)
    public async Task DeleteIngredientAsync(int id)
    {
        var ingredient = await _context.Ingredients.FindAsync(id);
        if (ingredient != null)
        {
            _context.Ingredients.Remove(ingredient);
            await _context.SaveChangesAsync();
        }
    }

    // Check whether any RecipeIngredient references this ingredient id.
    public async Task<bool> IsUsedInRecipesAsync(int id)
    {
        return await _context.RecipeIngredients.AnyAsync(ri => ri.IngredientId == id);
    }
}
