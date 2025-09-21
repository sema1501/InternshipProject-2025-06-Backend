using InternshipBackend.Services;
using InternshipBackend.Repositories;
using InternshipBackend.Data;
using InternshipBackend.Models;
using InternshipBackend.Options;            // PriceAlert options

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using Serilog;
using Serilog.Events;
using System.Text;
using Log = Serilog.Log; // Resolve ambiguity between Serilog.Log ve Models.Log

// -------------------- Serilog --------------------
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
builder.Host.UseSerilog();

// -------------------- Kestrel (prod) --------------------
if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.ConfigureKestrel(serverOptions =>
    {
        serverOptions.ListenAnyIP(80); // HTTP only in production (HTTPS reverse proxy üzerinden)
    });
}

// -------------------- Configuration --------------------
var configuration = builder.Configuration;
builder.Services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

// -------------------- Options binding (Price Alert + Poll) --------------------
//  - Telegram:Alerts varsa onu kullan; yoksa kök Telegram ayarını kullan (feedback'i bozmaz)
var telegramRoot   = configuration.GetSection("Telegram");
var telegramAlerts = configuration.GetSection("Telegram:Alerts");

builder.Services
    .AddOptions<PriceAlertTelegramOptions>()
    .Bind(telegramAlerts.Exists() ? telegramAlerts : telegramRoot)
    .ValidateDataAnnotations()
    .Validate(o => !string.IsNullOrWhiteSpace(o.BotToken) && !string.IsNullOrWhiteSpace(o.ChatId),
        "PriceAlert Telegram BotToken/ChatId boş olamaz.")
    .ValidateOnStart();

builder.Services
    .AddOptions<PriceAlertsOptions>()
    .Bind(configuration.GetSection("PriceAlerts"))
    .Validate(o => o.PollSeconds is >= 2 and <= 300, "PollSeconds 2-300 arası olmalı.")
    .ValidateOnStart();

// -------------------- MVC & Swagger --------------------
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
            Array.Empty<string>()
        }
    });
});

// -------------------- DbContext --------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// -------------------- Services (mevcut + düzenleme) --------------------
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
builder.Services.AddScoped<ITelegramService, TelegramService>(); // feedback telegram servisiniz

builder.Services.AddScoped<IHelloRepository, HelloRepository>();
builder.Services.AddScoped<IHelloService, HelloService>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IRoleService, RoleService>();

// Price Alert katmanı
builder.Services.AddScoped<IPriceAlertService, PriceAlertService>();
builder.Services.AddHostedService<PriceAlertBackgroundService>();

// 🔁 GERÇEK FİYAT SAĞLAYICI: ICoinService -> IPriceProvider adapter
builder.Services.AddScoped<IPriceProvider, CoinServicePriceProvider>();

// Telegram client (price alerts için)
builder.Services.AddHttpClient<IPriceAlertTelegramClient, PriceAlertTelegramClient>();

// Coin servisi (HTTP ile)
builder.Services.AddHttpClient<ICoinService, CoinService>();

builder.Services.AddScoped<IEmailService, SmtpEmailService>();

// Genel HttpClient (gerekliyse)
builder.Services.AddHttpClient();

// Log servisi
builder.Services.AddScoped<ILogService, LogService>();

// Withdrawal
builder.Services.AddScoped<IWithdrawalService, WithdrawalService>();
builder.Services.AddScoped<IWithdrawalRepository, WithdrawalRepository>();

// -------------------- Auth --------------------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"] ??
                                       "InternshipProject2025SecretKeyForJWTTokenGenerationSuperSecure123!")),
            ValidateIssuer = true,
            ValidIssuer = configuration["Jwt:Issuer"] ?? "InternshipBackend",
            ValidateAudience = true,
            ValidAudience = configuration["Jwt:Audience"] ?? "InternshipFrontend",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// -------------------- CORS --------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// =====================================================================

var app = builder.Build();

// -------------------- Swagger --------------------
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Internship API v1");
    c.RoutePrefix = "swagger";
});

// -------------------- HTTPS (dev) --------------------
// Dev’de https profili/sertifika tanımlı değilse yönlendirmeyi kapatalım:
if (app.Environment.IsDevelopment())
{
    // if (configuration["UseHttps"] == "true")
    // {
    //     app.UseHttpsRedirection();
    // }
}

app.UseRouting();
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// -------------------- EnsureCreated + Seeding --------------------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var dbContext = services.GetRequiredService<AppDbContext>();

        // Ensure database exists (migrations yoksa hızlı başlangıç)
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

// -------------------- Run --------------------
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
