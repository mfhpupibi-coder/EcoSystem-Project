// Archivo principal de configuracion de la API
using Microsoft.EntityFrameworkCore;
using EcoSystem.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("EcoSystem.Data"));
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "EcoSystem API v1");
    c.RoutePrefix = "swagger"; // Para ingresar vía /swagger
});

app.UseAuthorization();
app.MapControllers();

app.Run();