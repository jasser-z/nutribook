namespace NutriBook.Models;

// Simple DTO for counting recipes by cuisine type (used by a donut chart).
public class CuisineStat
{
    public string CuisineName { get; set; } = string.Empty;
    public int Count { get; set; }
}
