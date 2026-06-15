using Microsoft.EntityFrameworkCore;
using sefsensinAPI.Models;

namespace sefsensinAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Bu mülkler (DbSet), veri tabanında oluşacak tablolarımızı temsil eder.
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
        public DbSet<RecipeStep> RecipeSteps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // RecipeIngredient (Köprü) tablosu için iki ID'den oluşan birleşik anahtar tanımlıyoruz.
            modelBuilder.Entity<RecipeIngredient>()
                .HasKey(ri => new { ri.RecipeId, ri.IngredientId });

            base.OnModelCreating(modelBuilder);
        }
    }
}