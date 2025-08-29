using Application.Abstractions;
using Application.UseCases.Productos;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<BdContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar la interfaz IAppDbContext para que resuelva a BdContext
builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<BdContext>());

// Registrar los casos de uso de Productos
builder.Services.AddScoped<ICrearProducto, CrearProducto>();
builder.Services.AddScoped<IActualizarProducto, ActualizarProducto>();
builder.Services.AddScoped<IEliminarProducto, EliminarProducto>();
builder.Services.AddScoped<IActivarProducto, ActivarProducto>();
builder.Services.AddScoped<IGetProductoById, GetProductoById>();
builder.Services.AddScoped<IListarProductos, ListarProductos>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();