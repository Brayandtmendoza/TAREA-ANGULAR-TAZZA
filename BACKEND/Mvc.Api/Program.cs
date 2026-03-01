using DbModel.demoDb;
using Microsoft.EntityFrameworkCore;

using Mvc.Repository;
using Mvc.Bussnies;

var builder = WebApplication.CreateBuilder(args);

// Configuración de la Base de Datos
builder.Services.AddDbContext<_demoContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("demoDb");
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

// Registro de Repositorios (Capa Repository)
builder.Services.AddScoped<IPezRepository, PezRepository>();
builder.Services.AddScoped<ICategoriaPezRepository, CategoriaPezRepository>();

// Registro de Servicios de Negocio (Capa Business)
builder.Services.AddScoped<IPezBussnies, PezBussnies>();
builder.Services.AddScoped<ICategoriaPezBussnies, CategoriaPezBussnies>();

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
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();