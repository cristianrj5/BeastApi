using BestiaryApi.Infrastructure.Data;
using BestiaryApi.Infrastructure.Repository;
using BestiaryApi.Application.Interfaces;
using BestiaryApi.Application.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURAR EL SERVICIO DE CORS (NUEVO) ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()   // Permite cualquier origen (luego puedes limitarlo)
              .AllowAnyMethod()   // Permite POST, GET, PUT, DELETE, etc.
              .AllowAnyHeader();  // Permite cualquier encabezado
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBeastRepository, BeastRepository>();
builder.Services.AddScoped<IBeastService, BeastService>();

builder.Services.AddControllers();
builder.Services.AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseStaticFiles();// permite servir archivos estaticos

app.UseHttpsRedirection();

// --- 2. ACTIVAR EL MIDDLEWARE DE CORS (NUEVO) ---
// Debe ir después de UseHttpsRedirection y ANTES de UseAuthorization y MapControllers
app.UseCors("AllowAll");

app.UseAuthorization();
app.MapControllers();

app.Run();