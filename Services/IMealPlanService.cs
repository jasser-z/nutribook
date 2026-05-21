using NutriBook.Models;

namespace NutriBook.Services;

// Service interface for meal plan operations. MealPlans are simple collections
// of recipes tied to a specific date and a display name.
public interface IMealPlanService
{
    // Retrieve all meal plans with their entries and recipes preloaded.
    Task<List<MealPlan>> GetAllAsync();

    // Get a single plan by id.
    Task<MealPlan?> GetByIdAsync(int id);

    // Create a meal plan and associate recipe ids with it.
    Task AddMealPlanAsync(MealPlan plan, List<int> recipeIds);

    // Remove a meal plan by id.
    Task DeleteMealPlanAsync(int id);
}
