using System.ComponentModel.DataAnnotations;

namespace NutriBook.Models;

// Join entity linking a Recipe to a MealPlan for a specific plan.
public class MealPlanEntry
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int MealPlanId { get; set; }

    [Required]
    public int RecipeId { get; set; }

    // Navigation properties
    public MealPlan? MealPlan { get; set; }
    public Recipe? Recipe { get; set; }
}
