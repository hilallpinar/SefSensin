using System.ComponentModel.DataAnnotations.Schema;

namespace sefsensinAPI.Models
{
    public class RecipeIngredient
    {
        public int RecipeId { get; set; }
        [ForeignKey("RecipeId")]
        public Recipe? Recipe { get; set; }

        public int IngredientId { get; set; }
        [ForeignKey("IngredientId")]
        public Ingredient? Ingredient { get; set; }

        public double Amount { get; set; } 
        public string Unit { get; set; } = string.Empty; 
    }
}