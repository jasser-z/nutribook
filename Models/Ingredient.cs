using System.ComponentModel.DataAnnotations;

namespace NutriBook.Models;

// Ingredient represents a single ingredient with a measurement unit and the
// calories per unit used to compute recipe totals.
public class Ingredient
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Unit is required.")]
    [StringLength(20, ErrorMessage = "Unit cannot exceed 20 characters.")]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Calories per unit is required.")]
    [Range(0, 10000, ErrorMessage = "Calories must be between 0 and 10000.")]
    public double CaloriesPerUnit { get; set; }

    // Navigation to join table rows referencing this ingredient.
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}
