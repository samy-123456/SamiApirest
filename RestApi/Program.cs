using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QRCoder;
using RestApi.Configuracion;
using RestApi.Datos;
using RestApi.Entidades;
using RestApi.Negocio;
using RestApi.Web;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var cn = builder.Configuration
    .GetConnectionString("Restaurante");


// CLOUDINARY
builder.Services.Configure<CloudinarySettings>(
    builder.Configuration.GetSection("Cloudinary"));

builder.Services.AddSingleton<ImagenCloudinaryServicio>();

// Plato Servicio
builder.Services.AddScoped<IPlatoRepositorio, PlatoRepositorio>();
builder.Services.AddScoped<PlatoServicio>();
// Categoria Servicio
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<CategoriaServicio>();
// Mesa Servicio
builder.Services.AddScoped<IMesaRepositorio, MesaRepositorio>();
builder.Services.AddScoped<MesaServicio>();
// Usuario Servicio
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<UsuarioServicio>();
// Pedido Servicio
builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
builder.Services.AddScoped<PedidoServicio>();
// Producto Servicio
builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();
builder.Services.AddScoped<ProductoServicio>();
// JWT - Login
builder.Services.AddScoped<TokenServicio>();
builder.Services.AddScoped<AuthServicio>();
// QR (BASE DE DATOS)
builder.Services.AddDbContext<RestauranteContext>(
    o => o.UseMySql(cn, ServerVersion.AutoDetect(cn)));
// Creamos el builder para JWT (CONFIGURACIÓN JWT)
var jwt = builder.Configuration.GetSection("Jwt");
//Creamos servicio de autenticación y autorización
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        // Deja "name" y "role" con el mismo nombre del token
        o.MapInboundClaims = false;

        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,      // vence a la hora exacta
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"]!)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

// AUTORIZACIÓN
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("SoloAdmin",           // ya lo tienes
        p => p.RequireRole(Roles.Administrador))
    // NUEVAS: una política por grupo de roles
    .AddPolicy("Personal",
        p => p.RequireRole(Roles.Administrador,
                           Roles.Mesero, Roles.Cocina))
    .AddPolicy("Mesero",
        p => p.RequireRole(Roles.Mesero))
    .AddPolicy("CocinaOAdmin", p => p.RequireRole(Roles.Cocina, Roles.Administrador))
    .AddPolicy("Cocina",
        p => p.RequireRole(Roles.Cocina));

// CORS - ANGULAR
// 19/12/2026: permite también la dirección pública de la carta configurada.
var origenes = new List<string> { "http://localhost:4200" };
if (Uri.TryCreate(builder.Configuration["App:UrlMenu"], UriKind.Absolute, out var carta))
    origenes.Add(carta.GetLeftPart(UriPartial.Authority));
builder.Services.AddCors(o =>

  o.AddPolicy("Angular", p => p

    .WithOrigins(OrigenesWeb.Listar(builder.Configuration))

    .AllowAnyHeader()

    .AllowAnyMethod()));

//CONSTRUCCIÓN DE LA API
// 19/12/2026: en desarrollo, el QR abre la carta local si no hay otra dirección.
if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(builder.Configuration["App:UrlMenu"]))
    builder.Configuration["App:UrlMenu"] = "http://localhost:4200/menu";

var app = builder.Build();
app.UseCors("Angular");
// Configurar acceso 
app.UseAuthentication();
app.UseAuthorization();

//Mapeamos los endpoints
app.MapPlatoEndpoints();
app.MapCategoriaEndpoints();
app.MapMesaEndpoints();
app.MapPedidoEndpoints();
app.MapProductoEndpoints();
app.MapUsuarioEndpoints();
app.MapAuthEndpoints();


app.Run();   
