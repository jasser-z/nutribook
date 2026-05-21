using Microsoft.EntityFrameworkCore;
using NutriBook.Models;

namespace NutriBook.Data;

// The EF Core DbContext for the application. Defines the entity sets (tables)
// and seed data used when the database is created or migrated.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSets represent tables in the SQLite database
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<MealPlan> MealPlans { get; set; }
    public DbSet<MealPlanEntry> MealPlanEntries { get; set; }

    // Configure model relationships and seed initial data for the application
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed a set of commonly used ingredients. `HasData` inserts these rows
        // when migrations are applied for the first time.
        modelBuilder.Entity<Ingredient>().HasData(
            new Ingredient { Id = 1,  Name = "Chicken Breast", Unit = "g",     CaloriesPerUnit = 1.65 },
            new Ingredient { Id = 2,  Name = "White Rice",     Unit = "g",     CaloriesPerUnit = 1.30 },
            new Ingredient { Id = 3,  Name = "Olive Oil",      Unit = "ml",    CaloriesPerUnit = 8.84 },
            new Ingredient { Id = 4,  Name = "Egg",            Unit = "piece", CaloriesPerUnit = 78.0 },
            new Ingredient { Id = 5,  Name = "Tomato",         Unit = "g",     CaloriesPerUnit = 0.18 },
            new Ingredient { Id = 6,  Name = "Onion",          Unit = "g",     CaloriesPerUnit = 0.40 },
            new Ingredient { Id = 7,  Name = "Garlic",         Unit = "g",     CaloriesPerUnit = 1.49 },
            new Ingredient { Id = 8,  Name = "Semolina",       Unit = "g",     CaloriesPerUnit = 3.60 },
            new Ingredient { Id = 9,  Name = "Milk",           Unit = "ml",    CaloriesPerUnit = 0.42 },
            new Ingredient { Id = 10, Name = "Sugar",          Unit = "g",     CaloriesPerUnit = 3.87 },
            new Ingredient { Id = 11, Name = "Flour",          Unit = "g",     CaloriesPerUnit = 3.64 },
            new Ingredient { Id = 12, Name = "Butter",         Unit = "g",     CaloriesPerUnit = 7.17 },
            new Ingredient { Id = 13, Name = "Harissa",        Unit = "g",     CaloriesPerUnit = 0.50 },
            new Ingredient { Id = 14, Name = "Tuna",           Unit = "g",     CaloriesPerUnit = 1.32 },
            new Ingredient { Id = 15, Name = "Pasta",          Unit = "g",     CaloriesPerUnit = 3.71 }
        );

        // Seed a small set of example recipes used by the demo application
        modelBuilder.Entity<Recipe>().HasData(
            new Recipe { Id = 1, Name = "Grilled Chicken with Rice", Description = "Classic high-protein meal.",          Servings = 2, Category = RecipeCategory.Lunch,      CuisineType = CuisineType.Mediterranean, CreatedAt = new DateTime(2025,1,1) },
            new Recipe { Id = 2, Name = "Tunisian Chakchouka",       Description = "Poached eggs in spiced tomato sauce.", Servings = 3, Category = RecipeCategory.Breakfast,   CuisineType = CuisineType.Tunisian,      CreatedAt = new DateTime(2025,1,2) },
            new Recipe { Id = 3, Name = "Basbousa",                  Description = "Sweet semolina cake.",                 Servings = 8, Category = RecipeCategory.Dessert,     CuisineType = CuisineType.Tunisian,      CreatedAt = new DateTime(2025,1,3) },
            new Recipe { Id = 4, Name = "Pasta Napolitana",          Description = "Simple tomato pasta.",                 Servings = 4, Category = RecipeCategory.Dinner,      CuisineType = CuisineType.Italian,       CreatedAt = new DateTime(2025,1,4) },
            new Recipe { Id = 5, Name = "Tuna Salad",                Description = "Light Mediterranean tuna salad.",      Servings = 2, Category = RecipeCategory.Lunch,      CuisineType = CuisineType.Mediterranean, CreatedAt = new DateTime(2025,1,5) }
        );

        // Seed the many-to-many join entries (which recipe uses which ingredients)
        modelBuilder.Entity<RecipeIngredient>().HasData(
            new RecipeIngredient { Id = 1,  RecipeId = 1, IngredientId = 1,  Quantity = 300 },
            new RecipeIngredient { Id = 2,  RecipeId = 1, IngredientId = 2,  Quantity = 200 },
            new RecipeIngredient { Id = 3,  RecipeId = 1, IngredientId = 3,  Quantity = 20  },
            new RecipeIngredient { Id = 4,  RecipeId = 2, IngredientId = 4,  Quantity = 4   },
            new RecipeIngredient { Id = 5,  RecipeId = 2, IngredientId = 5,  Quantity = 300 },
            new RecipeIngredient { Id = 6,  RecipeId = 2, IngredientId = 6,  Quantity = 100 },
            new RecipeIngredient { Id = 7,  RecipeId = 2, IngredientId = 13, Quantity = 30  },
            new RecipeIngredient { Id = 8,  RecipeId = 3, IngredientId = 8,  Quantity = 250 },
            new RecipeIngredient { Id = 9,  RecipeId = 3, IngredientId = 10, Quantity = 150 },
            new RecipeIngredient { Id = 10, RecipeId = 3, IngredientId = 9,  Quantity = 200 },
            new RecipeIngredient { Id = 11, RecipeId = 3, IngredientId = 12, Quantity = 80  },
            new RecipeIngredient { Id = 12, RecipeId = 4, IngredientId = 15, Quantity = 400 },
            new RecipeIngredient { Id = 13, RecipeId = 4, IngredientId = 5,  Quantity = 300 },
            new RecipeIngredient { Id = 14, RecipeId = 4, IngredientId = 7,  Quantity = 20  },
            new RecipeIngredient { Id = 15, RecipeId = 4, IngredientId = 3,  Quantity = 30  },
            new RecipeIngredient { Id = 16, RecipeId = 5, IngredientId = 14, Quantity = 200 },
            new RecipeIngredient { Id = 17, RecipeId = 5, IngredientId = 5,  Quantity = 150 },
            new RecipeIngredient { Id = 18, RecipeId = 5, IngredientId = 3,  Quantity = 15  }
        );
    }
}
