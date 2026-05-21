using Microsoft.EntityFrameworkCore;
using NutriBook.Data;
using NutriBook.Models;

namespace NutriBook.Services;

// Service for managing MealPlans. Meal plans store a date, a name and a list
// of recipe entries associated with that date.
public class MealPlanService : IMealPlanService
{
    private readonly AppDbContext _context;

    public MealPlanService(AppDbContext context)
    {
        _context = context;
    }

    // Load all meal plans including entries and the recipes/ingredients for
    // display in the UI. Uses several ThenInclude calls to eager load nested
    // navigation properties.
    public async Task<List<MealPlan>> GetAllAsync()
    {
        return await _context.MealPlans
            .Include(mp => mp.Entries)
                .ThenInclude(e => e.Recipe)
                    .ThenInclude(r => r!.RecipeIngredients)
                        .ThenInclude(ri => ri.Ingredient)
            .OrderByDescending(mp => mp.PlanDate)
            .ToListAsync();
    }

    // Get a single meal plan with its entries and associated recipes.
    public async Task<MealPlan?> GetByIdAsync(int id)
    {
        return await _context.MealPlans
            .Include(mp => mp.Entries)
                .ThenInclude(e => e.Recipe)
            .FirstOrDefaultAsync(mp => mp.Id == id);
    }

    // Create a meal plan and then add MealPlanEntry rows linking recipes to
    // the newly created plan.
    public async Task AddMealPlanAsync(MealPlan plan, List<int> recipeIds)
    {
        _context.MealPlans.Add(plan);
        await _context.SaveChangesAsync();

        foreach (var recipeId in recipeIds)
        {
            _context.MealPlanEntries.Add(new MealPlanEntry
            {
                MealPlanId = plan.Id,
                RecipeId = recipeId
            });
        }
        await _context.SaveChangesAsync();
    }

    // Delete a plan if it exists.
    public async Task DeleteMealPlanAsync(int id)
    {
        var plan = await _context.MealPlans.FindAsync(id);
        if (plan != null)
        {
            _context.MealPlans.Remove(plan);
            await _context.SaveChangesAsync();
        }
    }
}
