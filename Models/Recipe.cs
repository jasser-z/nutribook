using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NutriBook.Models;

// Enumerations for recipe categorization and cuisine type used by the UI
public enum RecipeCategory
{
    Breakfast,
    Lunch,
    Dinner,
    Dessert,
    Snack
}

public enum CuisineType
{
    Tunisian,
    French,
    Italian,
    Mediterranean,
    American,
    Asian,
    Other
}

// The Recipe entity represents a user-created recipe. DataAnnotations are
// used for basic validation in forms.
public class Recipe
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Recipe name is required.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 150 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Number of servings is required.")]
    [Range(1, 100, ErrorMessage = "Servings must be between 1 and 100.")]
    public int Servings { get; set; } = 1;

    [Required(ErrorMessage = "Category is required.")]
    public RecipeCategory Category { get; set; }

    [Required(ErrorMessage = "Cuisine type is required.")]
    public CuisineType CuisineType { get; set; }

    // Timestamp used for ordering and display
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation property for the many-to-many join to Ingredient through
    // RecipeIngredient. Populated via Include() when needed.
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();

    // Computed properties are marked [NotMapped] so EF Core does not create
    // columns for them. They calculate totals in memory using loaded
    // RecipeIngredients and their Ingredient.CaloriesPerUnit values.
    [NotMapped]
    public double TotalCalories => RecipeIngredients.Sum(ri => ri.Quantity * ri.Ingredient!.CaloriesPerUnit);

    [NotMapped]
    public double CaloriesPerServing => Servings > 0 ? TotalCalories / Servings : 0;
}
