using InternshipBackend.Services;
using InternshipBackend.Repositories;
using InternshipBackend.Data;
using InternshipBackend.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using System.Text;
using Log = Serilog.Log; // ✅ Resolve ambiguity between Serilog.Log and Models.Log


// ... diğer usingler aynı ...

// Serilog yapılandırması
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", 
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Serilog'u host builder'a ekle
builder.Host.UseSerilog();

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
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));


// Servisleri ekle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();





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
builder.Services.AddScoped<ITelegramService, TelegramService>();
builder.Services.AddScoped<IHelloRepository, HelloRepository>();
builder.Services.AddScoped<IHelloService, HelloService>();

// Yeni: AuthService ve UserService ekle (örnek)
// Burada kendi servis arayüz ve somut sınıf isimlerini yazmalısın
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPriceAlertService, PriceAlertService>();
builder.Services.AddHttpClient<IPriceAlertService, PriceAlertService>(); // PriceAlertService için HttpClient
builder.Services.AddHttpClient<ICoinService, CoinService>();
builder.Services.AddHostedService<PriceAlertBackgroundService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddHttpClient<ICoinService, CoinService>();

// Log servisini ekle
builder.Services.AddScoped<ILogService, LogService>();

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

// Uygulama kapandığında Serilog'u temizle
try
{
    Log.Information("Uygulama başlatiliyor...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Uygulama beklenmedik bir hatayla sonlandi");
}
finally
{
    Log.Information("Uygulama kapatılıyor...");
    Log.CloseAndFlush();
}
