using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TravelSecure.Core.Entities;
using TravelSecure.Api;

var builder = WebApplication.CreateBuilder(args);

// Registrar servicios base de ASP.NET Core
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar servicios de todas las capas (Application, Infrastructure)
builder.Services.AddAppDI(builder.Configuration);

// Registrar PasswordHasher para encriptar contraseñas
builder.Services.AddScoped<IPasswordHasher<UserEntity>, PasswordHasher<UserEntity>>();

// ============ CONFIGURACIÓN DE JWT ============
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];
var secretKey = jwtSettings["SecretKey"];

// Registrar autenticación JWT Bearer
builder.Services.AddAuthentication(options =>
{
    // Esquema de autenticación por defecto: JWT Bearer
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // Parámetros para validar el token JWT
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,                  // Verificar que el Issuer sea válido
        ValidateAudience = true,                // Verificar que el Audience sea válido
        ValidateLifetime = true,                // Verificar que el token no haya expirado
        ValidateIssuerSigningKey = true,        // Verificar que la firma sea válida
        ValidIssuer = issuer,                   // Issuer permitido
        ValidAudience = audience,               // Audience permitido
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey ?? string.Empty)),
        ClockSkew = TimeSpan.Zero               // Sin margen de tiempo de expiración
    };
});

var app = builder.Build();

// Middleware para desarrollo (Swagger)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware para HTTPS
app.UseHttpsRedirection();

// Middleware de autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// Mapear controladores
app.MapControllers();

app.Run();
