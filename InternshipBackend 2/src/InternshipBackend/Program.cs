using InternshipBackend.Services;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.OpenApi.Models;
using InternshipBackend.Repositories;
using Microsoft.EntityFrameworkCore;
using InternshipBackend.Data;
using BCrypt.Net; // BCrypt kullanımı için (sadece örnek)

// ... diğer usingler aynı ...

var builder = WebApplication.CreateBuilder(args);

// Kestrel port ayarı (prod için)
if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.ConfigureKestrel(serverOptions =>
    {
        serverOptions.ListenAnyIP(80); // HTTP only in production
    });
}

// Configuration
var configuration = builder.Configuration;

// Servisleri ekle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { 
        Title = "Internship API", 
        Version = "v1",
        Description = "API for CryptoPlace Internship Project"
    });
});

// DbContext ekle
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// Mevcut servis kayıtları
builder.Services.AddScoped<IHelloRepository, HelloRepository>();
builder.Services.AddScoped<IHelloService, HelloService>();

// Yeni: AuthService ve UserService ekle (örnek)
// Burada kendi servis arayüz ve somut sınıf isimlerini yazmalısın
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Internship API v1");
        c.RoutePrefix = "swagger";
    });
    
    if (configuration["UseHttps"] == "true")
    {
        app.UseHttpsRedirection();
    }
}

app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Migration işlemi
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var dbContext = services.GetRequiredService<AppDbContext>();
        dbContext.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

app.Run();
