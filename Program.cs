using Microsoft.EntityFrameworkCore;
using sefsensinAPI.Data;

var builder = WebApplication.CreateBuilder(args);
// Garsonlara diyoruz ki: "Verileri paketlerken sonsuz döngüye girme, bulduğun yerde dur!"
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddOpenApi();

// Veri tabanı servisimizi projeye kaydediyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

// Güvenlik duvarına takılmamak için burayı kapalı tutuyoruz
// app.UseHttpsRedirection();

// --- 2. ADIM: GARSONLARIN KAPILARINI DIŞ DÜNYAYA AÇIYORUZ ---
app.MapControllers(); 

// Uygulama başlarken veri tabanını otomatik doldurma tetikleyicisi (Mercimek Çorbası)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    sefsensinAPI.Data.DataSeeder.Seed(context);
}

app.Run();