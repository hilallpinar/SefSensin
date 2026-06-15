using System.ComponentModel.DataAnnotations;

namespace sefsensinAPI.Models
{
    public class Ingredient
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string IngredientName { get; set; } = string.Empty;

        public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
    }
}