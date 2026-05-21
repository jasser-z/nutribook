using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NutriBook.Data;

#nullable disable

namespace NutriBook.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260512223847_InitialCreate")]
    partial class InitialCreate
    {
                protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "9.0.0");

            modelBuilder.Entity("NutriBook.Models.Ingredient", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<double>("CaloriesPerUnit")
                        .HasColumnType("REAL");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("TEXT");

                    b.Property<string>("Unit")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("Ingredients");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            CaloriesPerUnit = 1.6499999999999999,
                            Name = "Chicken Breast",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 2,
                            CaloriesPerUnit = 1.3,
                            Name = "White Rice",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 3,
                            CaloriesPerUnit = 8.8399999999999999,
                            Name = "Olive Oil",
                            Unit = "ml"
                        },
                        new
                        {
                            Id = 4,
                            CaloriesPerUnit = 78.0,
                            Name = "Egg",
                            Unit = "piece"
                        },
                        new
                        {
                            Id = 5,
                            CaloriesPerUnit = 0.17999999999999999,
                            Name = "Tomato",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 6,
                            CaloriesPerUnit = 0.40000000000000002,
                            Name = "Onion",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 7,
                            CaloriesPerUnit = 1.49,
                            Name = "Garlic",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 8,
                            CaloriesPerUnit = 3.6000000000000001,
                            Name = "Semolina",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 9,
                            CaloriesPerUnit = 0.41999999999999998,
                            Name = "Milk",
                            Unit = "ml"
                        },
                        new
                        {
                            Id = 10,
                            CaloriesPerUnit = 3.8700000000000001,
                            Name = "Sugar",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 11,
                            CaloriesPerUnit = 3.6400000000000001,
                            Name = "Flour",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 12,
                            CaloriesPerUnit = 7.1699999999999999,
                            Name = "Butter",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 13,
                            CaloriesPerUnit = 0.5,
                            Name = "Harissa",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 14,
                            CaloriesPerUnit = 1.3200000000000001,
                            Name = "Tuna",
                            Unit = "g"
                        },
                        new
                        {
                            Id = 15,
                            CaloriesPerUnit = 3.71,
                            Name = "Pasta",
                            Unit = "g"
                        });
                });

            modelBuilder.Entity("NutriBook.Models.MealPlan", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("TEXT");

                    b.Property<DateTime>("PlanDate")
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("MealPlans");
                });

            modelBuilder.Entity("NutriBook.Models.MealPlanEntry", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("MealPlanId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("RecipeId")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("MealPlanId");

                    b.HasIndex("RecipeId");

                    b.ToTable("MealPlanEntries");
                });

            modelBuilder.Entity("NutriBook.Models.Recipe", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("Category")
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("TEXT");

                    b.Property<int>("CuisineType")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("TEXT");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("TEXT");

                    b.Property<int>("Servings")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.ToTable("Recipes");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Category = 1,
                            CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            CuisineType = 3,
                            Description = "Classic high-protein meal.",
                            Name = "Grilled Chicken with Rice",
                            Servings = 2
                        },
                        new
                        {
                            Id = 2,
                            Category = 0,
                            CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            CuisineType = 0,
                            Description = "Poached eggs in spiced tomato sauce.",
                            Name = "Tunisian Chakchouka",
                            Servings = 3
                        },
                        new
                        {
                            Id = 3,
                            Category = 3,
                            CreatedAt = new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            CuisineType = 0,
                            Description = "Sweet semolina cake.",
                            Name = "Basbousa",
                            Servings = 8
                        },
                        new
                        {
                            Id = 4,
                            Category = 2,
                            CreatedAt = new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            CuisineType = 2,
                            Description = "Simple tomato pasta.",
                            Name = "Pasta Napolitana",
                            Servings = 4
                        },
                        new
                        {
                            Id = 5,
                            Category = 1,
                            CreatedAt = new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            CuisineType = 3,
                            Description = "Light Mediterranean tuna salad.",
                            Name = "Tuna Salad",
                            Servings = 2
                        });
                });

            modelBuilder.Entity("NutriBook.Models.RecipeIngredient", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("IngredientId")
                        .HasColumnType("INTEGER");

                    b.Property<double>("Quantity")
                        .HasColumnType("REAL");

                    b.Property<int>("RecipeId")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("IngredientId");

                    b.HasIndex("RecipeId");

                    b.ToTable("RecipeIngredients");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            IngredientId = 1,
                            Quantity = 300.0,
                            RecipeId = 1
                        },
                        new
                        {
                            Id = 2,
                            IngredientId = 2,
                            Quantity = 200.0,
                            RecipeId = 1
                        },
                        new
                        {
                            Id = 3,
                            IngredientId = 3,
                            Quantity = 20.0,
                            RecipeId = 1
                        },
                        new
                        {
                            Id = 4,
                            IngredientId = 4,
                            Quantity = 4.0,
                            RecipeId = 2
                        },
                        new
                        {
                            Id = 5,
                            IngredientId = 5,
                            Quantity = 300.0,
                            RecipeId = 2
                        },
                        new
                        {
                            Id = 6,
                            IngredientId = 6,
                            Quantity = 100.0,
                            RecipeId = 2
                        },
                        new
                        {
                            Id = 7,
                            IngredientId = 13,
                            Quantity = 30.0,
                            RecipeId = 2
                        },
                        new
                        {
                            Id = 8,
                            IngredientId = 8,
                            Quantity = 250.0,
                            RecipeId = 3
                        },
                        new
                        {
                            Id = 9,
                            IngredientId = 10,
                            Quantity = 150.0,
                            RecipeId = 3
                        },
                        new
                        {
                            Id = 10,
                            IngredientId = 9,
                            Quantity = 200.0,
                            RecipeId = 3
                        },
                        new
                        {
                            Id = 11,
                            IngredientId = 12,
                            Quantity = 80.0,
                            RecipeId = 3
                        },
                        new
                        {
                            Id = 12,
                            IngredientId = 15,
                            Quantity = 400.0,
                            RecipeId = 4
                        },
                        new
                        {
                            Id = 13,
                            IngredientId = 5,
                            Quantity = 300.0,
                            RecipeId = 4
                        },
                        new
                        {
                            Id = 14,
                            IngredientId = 7,
                            Quantity = 20.0,
                            RecipeId = 4
                        },
                        new
                        {
                            Id = 15,
                            IngredientId = 3,
                            Quantity = 30.0,
                            RecipeId = 4
                        },
                        new
                        {
                            Id = 16,
                            IngredientId = 14,
                            Quantity = 200.0,
                            RecipeId = 5
                        },
                        new
                        {
                            Id = 17,
                            IngredientId = 5,
                            Quantity = 150.0,
                            RecipeId = 5
                        },
                        new
                        {
                            Id = 18,
                            IngredientId = 3,
                            Quantity = 15.0,
                            RecipeId = 5
                        });
                });

            modelBuilder.Entity("NutriBook.Models.MealPlanEntry", b =>
                {
                    b.HasOne("NutriBook.Models.MealPlan", "MealPlan")
                        .WithMany("Entries")
                        .HasForeignKey("MealPlanId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("NutriBook.Models.Recipe", "Recipe")
                        .WithMany()
                        .HasForeignKey("RecipeId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("MealPlan");

                    b.Navigation("Recipe");
                });

            modelBuilder.Entity("NutriBook.Models.RecipeIngredient", b =>
                {
                    b.HasOne("NutriBook.Models.Ingredient", "Ingredient")
                        .WithMany("RecipeIngredients")
                        .HasForeignKey("IngredientId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("NutriBook.Models.Recipe", "Recipe")
                        .WithMany("RecipeIngredients")
                        .HasForeignKey("RecipeId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Ingredient");

                    b.Navigation("Recipe");
                });

            modelBuilder.Entity("NutriBook.Models.Ingredient", b =>
                {
                    b.Navigation("RecipeIngredients");
                });

            modelBuilder.Entity("NutriBook.Models.MealPlan", b =>
                {
                    b.Navigation("Entries");
                });

            modelBuilder.Entity("NutriBook.Models.Recipe", b =>
                {
                    b.Navigation("RecipeIngredients");
                });
#pragma warning restore 612, 618
        }
    }
}
