using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using MedicalApp.API.Data;
using MedicalApp.API.Services;
using MedicalApp.API.Middleware;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configuration Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/medicalapp-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();

// Configuration Database
var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "medicalapp.db");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddAutoMapper(typeof(Program));

// Configuration JWT
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] ?? "MedicalAppSuperSecretKey123456789!@#$%";
var key = Encoding.UTF8.GetBytes(jwtSecretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "MedicalAppAPI",
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "MedicalAppClient",
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("Medecin", policy => policy.RequireRole("Admin", "Medecin"));
    options.AddPolicy("Patient", policy => policy.RequireRole("Admin", "Medecin", "Patient"));
});

// Services DI - TOUS les services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IRendezVousService, RendezVousService>();
builder.Services.AddScoped<IOrdonnanceService, OrdonnanceService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IHospitalisationService, HospitalisationService>();
builder.Services.AddScoped<IMedecinService, MedecinService>(); // ← AJOUTÉ
builder.Services.AddScoped<JwtService>();

// Configuration CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Utiliser CORS avant Authentication et Authorization
app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Créer la base de données
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureDeleted();
    dbContext.Database.EnsureCreated();
    
    // Créer un admin par défaut
    var userService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    if (!await userService.UserExistsAsync("admin@medicalapp.com"))
    {
        await userService.RegisterAsync(new MedicalApp.API.DTOs.RegisterDTO
        {
            Email = "admin@medicalapp.com",
            Password = "Admin123!",
            Nom = "Admin",
            Prenom = "System",
            Role = "Admin"
        });
        Console.WriteLine("✅ Compte admin créé: admin@medicalapp.com / Admin123!");
    }
}

app.Run();
