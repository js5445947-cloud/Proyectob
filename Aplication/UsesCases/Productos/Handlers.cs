using Aplication.DTOs;
using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.UseCases.Productos
{
    internal static class Proyecciones
    {
        public static IQueryable<ProductoReadDto> ToReadDto(this IQueryable<Producto> q) =>
            q.Select(p => new ProductoReadDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Categoria = p.Categoria,
                Precio = p.Precio,
                Stock = p.Stock,
                StockMinimo = p.StockMinimo,
                Descripcion = p.Descripcion,
                Activo = p.Activo
            });
    }

    public class CrearProducto : ICrearProducto
    {
        private readonly IAppDbContext _db;
        public CrearProducto(IAppDbContext db) => _db = db;

        public async Task<ProductoReadDto> Handle(ProductoCreateDto dto, CancellationToken ct = default)
        {
            // Validaciones simples
            if (string.IsNullOrWhiteSpace(dto.Nombre)) throw new ArgumentException("Nombre es requerido.");
            if (string.IsNullOrWhiteSpace(dto.Categoria)) throw new ArgumentException("Categoria es requerida.");
            if (dto.Stock < 0 || dto.StockMinimo < 0) throw new ArgumentException("Stock/StockMinimo no pueden ser negativos.");

            var entity = new Producto
            {
                Nombre = dto.Nombre,
                Categoria = dto.Categoria,
                Precio = dto.Precio,
                Stock = dto.Stock,
                StockMinimo = dto.StockMinimo,
                Descripcion = dto.Descripcion,
                Activo = true
            };

            _db.Productos.Add(entity);
            await _db.SaveChangesAsync(ct);

            return await _db.Productos.Where(p => p.Id == entity.Id).ToReadDto().FirstAsync(ct);
        }
    }

    public class ActualizarProducto : IActualizarProducto
    {
        private readonly IAppDbContext _db;
        public ActualizarProducto(IAppDbContext db) => _db = db;

        public async Task Handle(ProductoUpdateDto dto, CancellationToken ct = default)
        {
            var entity = await _db.Productos.FirstOrDefaultAsync(p => p.Id == dto.Id, ct);
            if (entity is null) throw new KeyNotFoundException("Producto no encontrado.");

            if (string.IsNullOrWhiteSpace(dto.Nombre)) throw new ArgumentException("Nombre es requerido.");
            if (string.IsNullOrWhiteSpace(dto.Categoria)) throw new ArgumentException("Categoria es requerida.");
            if (dto.Stock < 0 || dto.StockMinimo < 0) throw new ArgumentException("Stock/StockMinimo no pueden ser negativos.");

            entity.Nombre = dto.Nombre;
            entity.Categoria = dto.Categoria;
            entity.Precio = dto.Precio;
            entity.Stock = dto.Stock;
            entity.StockMinimo = dto.StockMinimo;
            entity.Descripcion = dto.Descripcion;

            await _db.SaveChangesAsync(ct);
        }
    }

    public class EliminarProducto : IEliminarProducto
    {
        private readonly IAppDbContext _db;
        public EliminarProducto(IAppDbContext db) => _db = db;

        public async Task Handle(int id, CancellationToken ct = default)
        {
            var entity = await _db.Productos.FirstOrDefaultAsync(p => p.Id == id, ct);
            if (entity is null) throw new KeyNotFoundException("Producto no encontrado.");

            var usadoEnVenta = await _db.DetallesVenta.AnyAsync(d => d.ProductoId == id, ct);
            var usadoEnCompra = await _db.DetallesCompra.AnyAsync(d => d.ProductoId == id, ct);

            if (usadoEnVenta || usadoEnCompra)
            {
                entity.Activo = false; // borrado lógico
            }
            else
            {
                _db.Productos.Remove(entity); // sin historial: borrar físico
            }

            await _db.SaveChangesAsync(ct);
        }
    }

    public class ActivarProducto : IActivarProducto
    {
        private readonly IAppDbContext _db;
        public ActivarProducto(IAppDbContext db) => _db = db;

        public async Task Handle(int id, CancellationToken ct = default)
        {
            var entity = await _db.Productos.FirstOrDefaultAsync(p => p.Id == id, ct);
            if (entity is null) throw new KeyNotFoundException("Producto no encontrado.");
            if (entity.Activo) return;
            entity.Activo = true;
            await _db.SaveChangesAsync(ct);
        }
    }

    public class GetProductoById : IGetProductoById
    {
        private readonly IAppDbContext _db;
        public GetProductoById(IAppDbContext db) => _db = db;

        public async Task<ProductoReadDto?> Handle(int id, CancellationToken ct = default)
        {
            return await _db.Productos
                .Where(p => p.Id == id && p.Activo)
                .ToReadDto()
                .FirstOrDefaultAsync(ct);
        }
    }

    public class ListarProductos : IListarProductos
    {
        private readonly IAppDbContext _db;
        public ListarProductos(IAppDbContext db) => _db = db;

        public async Task<IReadOnlyList<ProductoReadDto>> Handle(string? search = null, bool soloActivos = true, CancellationToken ct = default)
        {
            var q = _db.Productos.AsQueryable();
            if (soloActivos) q = q.Where(p => p.Activo);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var texto = search.ToLower();
                q = q.Where(p => p.Nombre.ToLower().Contains(texto) || p.Categoria.ToLower().Contains(texto));
            }
            return await q.AsNoTracking().ToReadDto().ToListAsync(ct);
        }
    }
}