using sefsensinAPI.Models;

namespace sefsensinAPI.Data
{
    public static class DataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // Eğer veri tabanında halihazırda hiç tarif yoksa içeriye ilk tarifi ekle
            if (!context.Recipes.Any())
            {
                var mercimekCorbasi = new Recipe
                {
                    RecipeName = "Süzme Mercimek Çorbası",
                    CategoryName = "Çorbalar",
                    BaseServings = 4,
                    PreparationTime = 15,
                    CookingTime = 25,
                    Difficulty = "Kolay"
                };

                // Önce tarifi kaydedelim ki bir ID'si oluşsun
                context.Recipes.Add(mercimekCorbasi);
                context.SaveChanges();

                // Şimdi malzemeleri oluşturalım
                var mercimek = new Ingredient { IngredientName = "Kırmızı Mercimek" };
                var sogan = new Ingredient { IngredientName = "Kuru Soğan" };

                context.Ingredients.AddRange(mercimek, sogan);
                context.SaveChanges();

                // Şimdi tarif ile malzemeleri köprü tablosunda birleştirelim (Miktarlarıyla)
                context.RecipeIngredients.AddRange(
                    new RecipeIngredient { RecipeId = mercimekCorbasi.Id, IngredientId = mercimek.Id, Amount = 1, Unit = "Su Bardağı" },
                    new RecipeIngredient { RecipeId = mercimekCorbasi.Id, IngredientId = sogan.Id, Amount = 1, Unit = "Adet" }
                );

                // Son olarak sesli asistanın okuyacağı adımları ekleyelim
                context.RecipeSteps.AddRange(
                    new RecipeStep { RecipeId = mercimekCorbasi.Id, StepNumber = 1, Instruction = "Soğanları küp küp doğrayıp tencerede pembeleşene kadar kavurun." },
                    new RecipeStep { RecipeId = mercimekCorbasi.Id, StepNumber = 2, Instruction = "Yıkanmış mercimekleri ekleyin ve üzerine sıcak su ilave ederek pişmeye bırakın." }
                );

                context.SaveChanges();
            }
        }
    }
}