namespace NutriBook.Models;

// Simple DTO used by the dashboard charts: category name, average calories
// and number of recipes in that category.
public class CategoryStat
{
    public string CategoryName { get; set; } = string.Empty;
    public double AverageCalories { get; set; }
    public int RecipeCount { get; set; }
}
