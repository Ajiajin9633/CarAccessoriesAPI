using System.Text;
using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.Models;
using CarAccessoriesAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Data Protection Keys stored locally
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "dataprotection_keys")));

// 1. Configure Database (Supports both SQL Server and SQLite dynamically)
var dbProvider = builder.Configuration["DatabaseProvider"] ?? "SqlServer";
var connectionString = dbProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase)
    ? (builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=caraccessories.db")
    : (builder.Configuration.GetConnectionString("SqlServerConnection") ?? builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=localhost;Database=CarAccessoriesDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (dbProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlite(connectionString);
    }
    else
    {
        options.UseSqlServer(connectionString);
    }
});

// 2. Configure ASP.NET Core Identity (Relaxed password requirements so staff name can be the password)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
    options.User.RequireUniqueEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 3. Register Services
builder.Services.AddScoped<JwtTokenService>();

// 4. Configure JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "AutoGearCarAccessoriesSuperSecureSecretKey2026!";
var key = Encoding.UTF8.GetBytes(jwtSecret);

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
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
});

// 5. Configure CORS (allow Electron frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Seed Database
await DbInitializer.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");

// Serve folder-wise uploads from C:\CarAccessories\Uploads at /uploads
var uploadsDir = @"C:\CarAccessories\Uploads";
if (!Directory.Exists(uploadsDir))
{
    Directory.CreateDirectory(Path.Combine(uploadsDir, "Products"));
    Directory.CreateDirectory(Path.Combine(uploadsDir, "UsedCars"));
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsDir),
    RequestPath = "/uploads"
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
