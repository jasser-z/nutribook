# 🍎 NutriBook

> A full-stack nutrition management web application built with **Blazor Server (.NET 9)** and **Entity Framework Core**.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Database](#database)
- [Pages & Navigation](#pages--navigation)
- [Architecture](#architecture)

---

## Overview

NutriBook lets you manage a personal collection of ingredients and recipes, calculate caloric values automatically, and organise daily meal plans. An analytics dashboard gives you a visual breakdown of your nutrition data.

---

## Features

- ✅ **Ingredient Management** — Add, edit, and delete ingredients with caloric values per unit
- ✅ **Recipe Management** — Full CRUD with dynamic ingredient rows and automatic calorie calculation
- ✅ **Meal Planning** — Create daily meal plans by combining multiple recipes
- ✅ **Analytics Dashboard** — KPI cards, bar chart (avg kcal by category), donut chart (recipes by cuisine)
- ✅ **Live Search & Filtering** — Filter recipes by name, category, and cuisine type in real time
- ✅ **Data Validation** — Server-side validation on all forms using DataAnnotations
- ✅ **Seed Data** — 15 ingredients and 5 recipes pre-loaded on first run

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 9 / Blazor Server |
| ORM | Entity Framework Core 9 |
| Database | SQLite |
| UI Components | Radzen Blazor v10 |
| CSS Framework | Bootstrap 5 + Bootstrap Icons |
| Language | C# 13 |

---

## Project Structure

```
NutriBook/
├── Components/
│   ├── Layout/
│   │   └── MainLayout.razor       # App shell & navigation sidebar
│   ├── Pages/
│   │   ├── Dashboard.razor        # Analytics overview
│   │   ├── Ingredients.razor      # Ingredient CRUD
│   │   ├── Recipes.razor          # Recipe list with search & filters
│   │   ├── RecipeForm.razor       # Create / Edit recipe
│   │   ├── RecipeDetail.razor     # Read-only recipe view
│   │   └── MealPlans.razor        # Meal plan management
│   └── UI/
│       ├── KpiCard.razor          # Reusable KPI card component
│       └── RecipeTable.razor      # Reusable recipe table with delete callback
├── Data/
│   └── AppDbContext.cs            # EF Core DbContext + seed data
├── Migrations/                    # EF Core migration files
├── Models/
│   ├── Ingredient.cs
│   ├── Recipe.cs                  # Includes RecipeCategory & CuisineType enums
│   ├── RecipeIngredient.cs        # Junction table
│   ├── MealPlan.cs
│   ├── MealPlanEntry.cs           # Junction table
│   ├── CategoryStat.cs            # DTO for dashboard analytics
│   └── CuisineStat.cs             # DTO for donut chart
├── Services/
│   ├── IIngredientService.cs
│   ├── IngredientService.cs
│   ├── IRecipeService.cs
│   ├── RecipeService.cs
│   ├── IMealPlanService.cs
│   └── MealPlanService.cs
├── wwwroot/                       # Static assets (CSS, fonts, JS)
├── appsettings.json
├── Program.cs                     # DI registration, middleware pipeline
└── NutriBook.csproj
```

---

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Any terminal (bash, PowerShell, Command Prompt)

### Run the app

```bash
# 1. Clone or extract the project
cd NutriBook

# 2. Restore packages
dotnet restore

# 3. Run — migrations are applied automatically on startup
dotnet run
```

Then open your browser at **https://localhost:5001** (or the URL shown in the terminal).

> **No manual migration step needed.** The app calls `MigrateAsync()` at startup and seeds the database automatically on first run.

### Build for production

```bash
dotnet publish -c Release -o ./publish
```

---

## Database

- **Engine:** SQLite — database file is `nutribook.db` in the project root
- **Connection string** (in `appsettings.json`):
  ```
  Data Source=nutribook.db
  ```
- **Migrations** are managed with EF Core and applied automatically at startup
- **Seed data** is defined in `AppDbContext.OnModelCreating()` and includes:
  - 15 ingredients (Chicken Breast, Rice, Olive Oil, Eggs, Harissa, Tuna, etc.)
  - 5 recipes (Tunisian Chakchouka, Grilled Chicken with Rice, Basbousa, Pasta Napolitana, Tuna Salad)

To reset the database, simply delete `nutribook.db` and restart the app.

---

## Pages & Navigation

| Route | Page | Description |
|-------|------|-------------|
| `/` | Dashboard | KPI cards + analytics charts |
| `/recipes` | Recipes | Searchable list with category & cuisine filters |
| `/recipes/new` | Recipe Form | Create a new recipe |
| `/recipes/{id}/edit` | Recipe Form | Edit an existing recipe |
| `/recipes/{id}` | Recipe Detail | View recipe with calorie breakdown |
| `/ingredients` | Ingredients | Manage the ingredient catalog |
| `/meal-plans` | Meal Plans | Create and view daily meal plans |

---

## Architecture

NutriBook follows a **3-layer N-Tier architecture**:

```
┌─────────────────────────────────────┐
│         Presentation Layer          │
│   Blazor .razor pages & components  │
├─────────────────────────────────────┤
│           Service Layer             │
│  IRecipeService / IIngredientService│
│       / IMealPlanService            │
├─────────────────────────────────────┤
│          Data Access Layer          │
│   AppDbContext (EF Core + SQLite)   │
└─────────────────────────────────────┘
```

**Key patterns:**

- **Dependency Injection** — services registered as `Scoped` in `Program.cs`
- **Interface-based services** — each service implements an interface for loose coupling
- **IQueryable filtering** — dynamic WHERE clauses built before executing any SQL
- **Eager loading** — `Include().ThenInclude()` used for all relational queries
- **Computed properties** — `TotalCalories` and `CaloriesPerServing` are `[NotMapped]`, calculated in C# rather than stored
- **EventCallback** — child-to-parent communication (e.g. `RecipeTable` → `Recipes`)
