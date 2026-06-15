using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sefsensinAPI.Data;
using sefsensinAPI.Models;

namespace sefsensinAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecipesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRecipes()
        {
            // Depoya git, tarifleri alırken yanına malzemeleri ve adımları da bağla (Include et)
            var recipes = await _context.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient) // Malzemenin adını da Ingredient tablosundan çek getir
                .Include(r => r.RecipeSteps) // Yapılış adımlarını da ekle
                .ToListAsync();

            return Ok(recipes);
        }

        // [HttpGet]: Tarayıcıdan veya Flutter'dan sadece veri okumak için bir kapı açar.
        // "{id}/scale": Adres çubuğunda "api/recipes/1/scale" şeklinde görünmesini sağlar.
        [HttpGet("{id}/scale")]
        public async Task<IActionResult> ScaleRecipe(int id, [FromQuery] int targetServings)
        {
            // --- 1. ADIM: DEPODAN VERİ ÇEKME ---
            // _context: Bizim veri tabanı depomuzun anahtarıdır.
            // .Recipes: Depodaki "Tarifler" odasına (tablosuna) girer.
            var recipe = await _context.Recipes
                // .Include: Tarifin yanına "Malzemeler" listesini de ek paket olarak bağlar.
                .Include(r => r.RecipeIngredients)
                // .ThenInclude: Malzemenin detayına inip "Kırmızı Mercimek" gibi gerçek ismini Ingredient tablosundan bulur.
                .ThenInclude(ri => ri.Ingredient)
                // .Include: Yemek asistanının okuyacağı yapılış adımlarını da pakete ekler.
                .Include(r => r.RecipeSteps)
                // .FirstOrDefaultAsync: Depodaki tarifleri tek tek tarar ve id'si bizim aradığımız (id) ile eşleşen İLK tarifi getirir.
                .FirstOrDefaultAsync(r => r.Id == id);

            // --- 2. ADIM: GÜVENLİK VE KONTROL DUVARLARI ---
            // recipe == null: Eğer depoda girilen id numarasına ait hiçbir yemek bulunamadıysa (boş döndüyse):
            if (recipe == null)
            {
                // NotFound: Dış dünyaya "404 Bulunamadı" hatası fırlatır ve parantez içindeki uyarı mesajını gönderir.
                return NotFound(new { Message = "Aradığınız tarif mutfakta bulunamadı!" });
            }

            // targetServings <= 0: Kullanıcı yanlışlıkla veya sabote etmek için porsiyonu 0 veya eksi girdiyle çağırdıysa:
            if (targetServings <= 0)
            {
                // BadRequest: Dış dünyaya "400 Hatalı İstek" der ve işlemi orada iptal edip bu uyarıyı basar.
                return BadRequest(new { Message = "Porsiyon sayısı en az 1 olmalıdır!" });
            }

            // --- 3. ADIM: MATEMATİKSEL ORAN HESAPLAMA ---
            // (double): Bölme işleminde küsuratlı sayılar (örn: 1.5 katı) kaybolmasın diye sayıyı ondalıklı formata çevirir.
            // scaleFactor: İstenen yeni porsiyonu, yemeğin orijinal porsiyonuna bölerek genişletme katsayısını bulur (Örn: 8 / 4 = 2).
            double scaleFactor = (double)targetServings / recipe.BaseServings;

            // --- 4. ADIM: YENİ TABAK SÜSLEME (DİNAMİK JSON PAKETİ) ---
            // var scaledRecipe = new { ... }: Veri tabanındaki orijinal veriyi bozmamak için anlık, yeni bir paket oluşturur.
            var scaledRecipe = new
            {
                Id = recipe.Id, // Tarifin benzersiz numarasını aynen aktarır.
                RecipeName = recipe.RecipeName, // Yemek ismini aynen aktarır.
                CategoryName = recipe.CategoryName, // Kategori adını aynen aktarır.
                OriginalServings = recipe.BaseServings, // Veri tabanındaki orijinal porsiyonu gösterir (Örn: 4).
                CalculatedServings = targetServings, // Kullanıcının istediği yeni porsiyonu yazar (Örn: 8).
                ScaleFactor = scaleFactor, // Çarpım katsayısını rapora ekler (Örn: 2).
                PreparationTime = recipe.PreparationTime, // Hazırlık süresini değiştirmeden aktarır.
                CookingTime = recipe.CookingTime, // Pişme süresini değiştirmeden aktarır.
                Difficulty = recipe.Difficulty, // Zorluk derecesini değiştirmeden aktarır.

                // .Select: Malzemeler listesinin içindeki tüm malzemeleri tek tek döngüye alır ve modifiye eder.
                RecipeIngredients = recipe.RecipeIngredients.Select(ri => new
                {
                    IngredientId = ri.IngredientId, // Malzemenin kendi ID numarasını yazar.
                    IngredientName =
                        ri.Ingredient?.IngredientName, // Üst tablodan bulduğu malzemenin gerçek adını yazar.
                    OriginalAmount = ri.Amount, // Veri tabanındaki orijinal miktarı gösterir (Örn: 1 su bardağı).
                    ScaledAmount =
                        ri.Amount * scaleFactor, // İŞTE SİHİRLİ MATEMATİK: Orijinal miktarı bulduğumuz oranla çarpar!
                    Unit = ri.Unit // Ölçü birimini (Gram, Adet, Su bardağı) aynen yazar.
                }), // Döngü burada biter.

                RecipeSteps =
                    recipe.RecipeSteps // Yapılış adımlarını çarpmaya gerek olmadığı için olduğu gibi pakete ekler.
            }; // Yeni süslü paketimiz burada tamamlanır.

            // Ok(scaledRecipe): Her şeyin mükemmel bittiğini belirten "200 OK" koduyla birlikte bu süslü paketi internete fırlatır.
            return Ok(scaledRecipe);
        }
        // --- 3. KAPIMIZ: YENİ TARİF EKLEME (POST api/recipes) ---
        // [HttpPost]: Dış dünyadan (Swagger veya Flutter'dan) veri tabanına yeni bir kayıt eklenmek istendiğinde çalışır.
        [HttpPost]
        public async Task<IActionResult> CreateRecipe([FromBody] Recipe newRecipe)
        {
            // GÜVENLİK KONTROLÜ: Eğer gönderilen paket boş veya internet hattında bozulmuşsa:
            if (newRecipe == null)
            {
                // BadRequest: Dış dünyaya "400 Gönderdiğiniz paket bozuk" uyarısı verir.
                return BadRequest(new { Message = "Gönderilen tarif verisi boş olamaz!" });
            }

            // _context.Recipes.Add: Dışarıdan gelen bu yeni tarif modelini depodaki tablonun girişine bırakır.
            _context.Recipes.Add(newRecipe);

            // SaveChangesAsync: Girişe bırakılan yeni yemeği veri tabanına kalıcı olarak yazar ve kapıyı kilitler (SQL Commit).
            await _context.SaveChangesAsync();

            // CreatedAtAction: İşlemin başarıyla bittiğini belirten "201 Created (Oluşturuldu)" kodunu fırlatır.
            // Yeni oluşan yemeğin veri tabanından aldığı otomatik ID numarasıyla birlikte tüm paketi geri döndürür.
            return CreatedAtAction(nameof(GetAllRecipes), new { id = newRecipe.Id }, newRecipe);
        }
        // [HttpPut]: Dışarıdan var olan bir veriyi değiştirmek/güncellemek için bir istek geldiğinde burası çalışır.
        // "{id}": Adres çubuğunda hangi yemeğin güncelleneceğini belirtir (Örn: api/recipes/3)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRecipe([FromRoute] int id, [FromBody] Recipe updatedRecipe)
        {
            // --- 1. ADIM: GÜVENLİK VE TUTARLILIK KONTROLLERİ ---
            // Adres çubuğundaki id ile gönderilen paketin içindeki id birbiriyle eşleşiyor mu bakıyoruz.
            if (id != updatedRecipe.Id)
            {
                // BadRequest: "400 Hatalı İstek" fırlatır. "Başka yemeğin adresiyle başka yemeği güncelleyemezsin" der.
                return BadRequest(new { Message = "Adresteki ID ile paket içindeki ID uyuşmuyor!" });
            }

            // Depoda gerçekten 3 numaralı bir yemek var mı diye kontrol ediyoruz.
            // AsNoTracking: .NET'e diyoruz ki: "Bu kaydı sadece kontrol için oku, hafızanda boşuna kilitleyip tutma."
            var existingRecipe = await _context.Recipes
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (existingRecipe == null)
            {
                // NotFound: "404 Bulunamadı" fırlatır. Depoda olmayan yemeği güncelleyemeyiz.
                return NotFound(new { Message = "Güncellenmek istenen tarif mutfakta bulunamadı!" });
            }

            // --- 2. ADIM: VERİYİ GÜNCELLEME VE KAYDETME ---
            // _context.Recipes.Update: Gelen yeni paketi depodaki eski paketin üzerine yazar.
            _context.Recipes.Update(updatedRecipe);

            // Değişiklikleri veri tabanına kalıcı olarak kilitler (SQL Commit).
            await _context.SaveChangesAsync();

            // --- 3. ADIM: BAŞARI MESAJI ---
            // NoContent: "204 İşlem Başarılı Ama Geriye Büyük Bir Veri Döndürmeme Gerek Yok" anlamına gelen şık bir HTTP kodudur.
            return NoContent();
        }
        // --- 5. KAPIMIZ: TARİF SİLME (DELETE api/recipes/{id}) ---
        // [HttpDelete("{id}")]: Adres çubuğundan gelen id numarasına göre silme işlemi yapacağımızı belirtir.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecipe([FromRoute] int id)
        {
            // 1. ADIM: Depoda gerçekten bu id numarasına sahip bir yemek var mı bakıyoruz.
            var recipeToDelete = await _context.Recipes.FindAsync(id);

            // Güvenlik Duvarı: Eğer yemek zaten yoksa, olmayan şeyi silemeyiz!
            if (recipeToDelete == null)
            {
                return NotFound(new { Message = "Silmek istediğiniz tarif zaten mutfakta yok!" });
            }

            // 2. ADIM: Yemek bulunduysa depodan çıkartıyoruz.
            _context.Recipes.Remove(recipeToDelete);

            // Değişiklikleri veri tabanına kalıcı olarak işliyoruz (SQL Delete).
            await _context.SaveChangesAsync();

            // 3. ADIM: Başarı Mesajı.
            // NoContent: "204" döner. Silme işlemlerinde geriye veri dönülmediği için en şık HTTP kodudur.
            return NoContent();
        }
    }
}