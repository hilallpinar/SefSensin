using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sefsensinAPI.Models
{
    public class RecipeStep
    {
        [Key]
        public int Id { get; set; }

        public int RecipeId { get; set; }
        [ForeignKey("RecipeId")]
        public Recipe? Recipe { get; set; }

        public int StepNumber { get; set; } 
        [Required]
        public string Instruction { get; set; } = string.Empty; 
        public string AnimationUrl { get; set; } = string.Empty; 
    }
}