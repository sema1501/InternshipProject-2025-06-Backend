using InternshipBackend.Services;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.OpenApi.Models;
using InternshipBackend.Repositories;
using Microsoft.EntityFrameworkCore;
using InternshipBackend.Data;
using BCrypt.Net; // BCrypt kullanımı için (sadece örnek)
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Internship API",
        Version = "v1",
        Description = "API for CryptoPlace Internship Project"
    });

    // JWT Authorization için Swagger konfigürasyonu
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme (Example: 'Bearer 12345abcdef')",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

// DbContext ekle
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
      );


// Mevcut servis kayıtları
builder.Services.AddScoped<IHelloRepository, HelloRepository>();
builder.Services.AddScoped<IHelloService, HelloService>();

// Yeni: AuthService ve UserService ekle (örnek)
// Burada kendi servis arayüz ve somut sınıf isimlerini yazmalısın
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPriceAlertService, PriceAlertService>();
builder.Services.AddHttpClient<ICoinService, CoinService>();

// Withdrawal servisleri
builder.Services.AddScoped<IWithdrawalService, WithdrawalService>();
builder.Services.AddScoped<IWithdrawalRepository, WithdrawalRepository>();
builder.Services.AddHttpClient(); // HttpClient dependency için

// JWT Authentication yapılandırması
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                configuration["Jwt:SecretKey"] ?? "InternshipProject2025SecretKeyForJWTTokenGenerationSuperSecure123!")),
            ValidateIssuer = true,
            ValidIssuer = configuration["Jwt:Issuer"] ?? "InternshipBackend",
            ValidateAudience = true,
            ValidAudience = configuration["Jwt:Audience"] ?? "InternshipFrontend",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();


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
builder.Services.AddControllers();
var app = builder.Build();

// HTTP request pipeline
// Swagger'ı her environment'ta etkinleştir
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Internship API v1");
    c.RoutePrefix = "swagger";
});

if (app.Environment.IsDevelopment())
{
    if (configuration["UseHttps"] == "true")
    {
        app.UseHttpsRedirection();
    }
}

app.UseRouting();
app.UseCors("AllowAll");


app.UseAuthentication(); // JWT Authentication middleware
app.UseAuthorization();
app.MapControllers();

// Migration ve Data Seeding işlemi
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var dbContext = services.GetRequiredService<AppDbContext>();
        
        // Ensure database exists, but don't force migrations if tables already exist
        await dbContext.Database.EnsureCreatedAsync();
        
        // Seed data
        await DataSeeder.SeedDataAsync(dbContext);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database or seeding data.");
    }
}

app.Run();
