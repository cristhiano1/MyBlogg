using BlogBackend.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Lägg till stöd för API-kontroller
builder.Services.AddControllers();

// 2. Registrera DbContext med lokal SQL Server (Docker container)
builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Tillåt CORS så att MVC-klienten kan prata med API:t
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMVC", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 4. Lägg till HttpClient (om API:t behöver göra externa anrop)
builder.Services.AddHttpClient();

var app = builder.Build();

// 5. Initiera databasen med testdata (SeedData)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
    SeedData.Initialize(context);
}

// 6. Använd CORS-policy
app.UseCors("AllowMVC");

// 7. Tvinga HTTPS → HTTPs-omdirigering (frivilligt, kan tas bort)
app.UseHttpsRedirection();

// 8. Aktivera routning och kontrollrar
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/api/posts"));

// 9. Starta applikationen
app.Run();
