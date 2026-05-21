using System.ComponentModel.DataAnnotations;

namespace NutriBook.Models;

// Represents a named plan for a single date, which references multiple recipes
// via MealPlanEntry rows.
public class MealPlan
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Plan name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime PlanDate { get; set; } = DateTime.Today;

    // Entries linking recipes to this plan
    public ICollection<MealPlanEntry> Entries { get; set; } = new List<MealPlanEntry>();
}
