using Microsoft.EntityFrameworkCore;
using NutriBook.Components;
using NutriBook.Data;
using NutriBook.Services;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// Register Razor Components and enable interactive server components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure EF Core with SQLite. Uses `DefaultConnection` from appsettings.json
// if present; otherwise falls back to a local file `nutribook.db`.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=nutribook.db"));

// Register application services (DI). These are injected as `Scoped` so a
// new instance is created per web request/connection scope.
builder.Services.AddScoped<IIngredientService, IngredientService>();
builder.Services.AddScoped<IRecipeService, RecipeService>();
builder.Services.AddScoped<IMealPlanService, MealPlanService>();

// Register Radzen UI components used in the Blazor pages
builder.Services.AddRadzenComponents();

var app = builder.Build();

// Ensure the database is up-to-date by applying EF Core migrations at startup.
// We create a scope to resolve the `AppDbContext` and call MigrateAsync.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

// In non-development environments, use a generic error handler and enable HSTS
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// Common middleware: redirect HTTP to HTTPS, serve static files, and enable
// anti-forgery protection for form posts.
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Map the root Blazor component and enable interactive server render mode.
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Start the web application. This is the blocking call for the process.
app.Run();
