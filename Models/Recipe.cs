using System.ComponentModel.DataAnnotations;

namespace sefsensinAPI.Models
{
    public class Recipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string RecipeName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty; 
        public int BaseServings { get; set; } = 4; 
        public int PreparationTime { get; set; } 
        public int CookingTime { get; set; } 
        public string Difficulty { get; set; } = "Orta"; 

        public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
        public ICollection<RecipeStep> RecipeSteps { get; set; } = new List<RecipeStep>();
    }
}