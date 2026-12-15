using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using IF133.Tugas1.Api.Data;
using IF133.Tugas1.Api.Entities;
using IF133.Tugas1.Api.Infrastructure;
using IF133.Tugas1.Api.Options;
using IF133.Tugas1.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// supaya parameter id di Swagger tampil sebagai integer saja
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});

// --- Dokumen OpenAPI + tombol "Authorize" (Bearer) untuk Swagger UI ---
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Isi dengan token dari POST /api/auth/login"
            }
        };
        document.Security = [new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", document)] = [] }];
        return Task.CompletedTask;
    });
});

// --- Database ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Error handling: ProblemDetails (RFC 7807) untuk semua error ---
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// --- JWT: secret (Jwt:Key) TIDAK ada di source code; diisi via user-secrets / environment variable ---
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// --- CORS: hanya origin yang terdaftar di konfigurasi (per environment) ---
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("ApiCors", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                  .WithHeaders("Content-Type", "Authorization")
                  .WithMethods("GET", "POST", "PUT", "DELETE");
        }
    });
});

var app = builder.Build();

// --- Migrasi + seed user awal (password dari konfigurasi/secret, bukan dari source code) ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
    var log = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    db.Database.Migrate();

    if (!db.Users.Any())
    {
        var adminPw = app.Configuration["Seed:AdminPassword"];
        var userPw = app.Configuration["Seed:UserPassword"];
        if (string.IsNullOrWhiteSpace(adminPw) || string.IsNullOrWhiteSpace(userPw))
        {
            log.LogWarning("Seed:AdminPassword / Seed:UserPassword belum diset, user awal tidak dibuat.");
        }
        else
        {
            var admin = new User { Username = "admin", Role = Roles.Admin };
            admin.PasswordHash = hasher.HashPassword(admin, adminPw);
            var user = new User { Username = "user", Role = Roles.User };
            user.PasswordHash = hasher.HashPassword(user, userPw);
            db.Users.AddRange(admin, user);
            db.SaveChanges();
            log.LogInformation("User awal 'admin' dan 'user' dibuat.");
        }
    }
}

app.UseExceptionHandler();   // exception -> GlobalExceptionHandler (500 ProblemDetails)
app.UseStatusCodePages();    // 401/403/404 tanpa body -> ProblemDetails

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Swagger UI di /swagger
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Books API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseCors("ApiCors");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
