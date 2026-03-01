using Microsoft.EntityFrameworkCore;
using Mvc.Api.DbModel; // Ajustado al namespace de tus modelos corregidos
using Mvc.Repository; // Asegúrate de que este sea el namespace de tus repositorios

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de la Base de Datos (MySQL/MariaDB)
builder.Services.AddDbContext<_demoContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("demoDb"),
    ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("demoDb"))));

// 2. CONFIGURACIÓN DE CORS (Crucial para Angular)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // URL por defecto de Angular
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 3. Registro de Repositorios (Inyección de Dependencias)
// Asegúrate de que los nombres coincidan con tus archivos .cs
builder.Services.AddScoped<IPezRepository, PezRepository>();
builder.Services.AddScoped<ICategoriaPezRepository, CategoríaPezRepository>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 4. Habilitar Swagger/OpenApi
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Si usas Swagger UI convencional, asegúrate de tener el middleware aquí
}

app.UseHttpsRedirection();

// 5. ACTIVAR CORS (Debe ir antes de Authorization)
app.UseCors("AllowAngular");

app.UseAuthorization();
app.MapControllers();
app.Run();