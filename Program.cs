using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using proliser.Models;
using proliser.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ProliserDbContext>(options =>
{
    // Carga la cadena de conexión llamada "DefaultConnection"
    options.UseSqlServer(builder.Configuration.GetConnectionString("MiConexionDB"));
});
// --

// --- 1. CONFIGURACIÓN DE SWAGGER/OPENAPI (SERVICIOS) ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Definición de la seguridad JWT para Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa 'Bearer ' seguido de tu token JWT."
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

// --- 2. CONFIGURACIÓN DE AUTENTICACIÓN JWT (SERVICIOS) ---
// *Nota: Reemplaza "TU_CLAVE_SECRETA_SUPER_SEGURA" por una clave real.*
var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"] ?? "TU_CLAVE_SECRETA_SUPER_SEGURA");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Cambiar a true en producción
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "TuIssuer",
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "TuAudience",
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();

//Inyeccion de Servicios

builder.Services.AddScoped<IAuthService, AuthService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
// --- 3. HABILITAR SWAGGER UI EN ENTORNO DE DESARROLLO ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // Opcional: Especifica una ruta para acceder al UI, por defecto es /swagger
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Proliser v1");
    });
}

app.UseHttpsRedirection();

// --- 4. HABILITAR AUTENTICACIÓN Y AUTORIZACIÓN (MIDDLEWARE) ---
// Importante: Deben ir después de UseRouting y antes de MapXxx
app.UseAuthentication();
app.UseAuthorization();

app.UseRouting(); // Ya estaba aquí

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();

app.Run();  