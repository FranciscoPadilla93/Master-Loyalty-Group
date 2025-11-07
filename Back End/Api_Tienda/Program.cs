using Business.Services;
using Data;
using Data.Repositories;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// ----------------------------
// 🧩 CONFIGURACIÓN DE SERVICIOS
// ----------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Tienda",
        Version = "v1",
        Description = "CRUD básico Tienda - ASP.NET Core + SQL Server"
    });
});

// Dependencias
builder.Services.AddSingleton<Connection>();
builder.Services.AddScoped<TiendaRepository>();
builder.Services.AddScoped<TiendaService>();
builder.Services.AddScoped<ArticuloRepository>();
builder.Services.AddScoped<ArticuloService>();
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<CarritoRepository>();
builder.Services.AddScoped<CarritoService>();
builder.Services.AddScoped<AuthRepository>();
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Tienda v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseCors("AllowAngularApp");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
