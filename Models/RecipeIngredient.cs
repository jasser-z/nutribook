using System.ComponentModel.DataAnnotations;

namespace NutriBook.Models;

// Join entity representing the relationship between a Recipe and an
// Ingredient, including the quantity used.
public class RecipeIngredient
{
    [Key]
    public int Id { get; set; }

    // Foreign keys
    [Required]
    public int RecipeId { get; set; }

    [Required]
    public int IngredientId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(0.01, 100000, ErrorMessage = "Quantity must be greater than 0.")]
    public double Quantity { get; set; }

    // Navigation properties to the principal entities
    public Recipe? Recipe { get; set; }
    public Ingredient? Ingredient { get; set; }
}
