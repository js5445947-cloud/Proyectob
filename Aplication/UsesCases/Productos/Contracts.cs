using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Aplication.DTOs;

namespace Application.UseCases.Productos
{
    public interface ICrearProducto
    {
        Task<ProductoReadDto> Handle(ProductoCreateDto dto, CancellationToken ct = default);
    }

    public interface IActualizarProducto
    {
        Task Handle(ProductoUpdateDto dto, CancellationToken ct = default);
    }

    public interface IEliminarProducto // borrado lógico si tiene historial
    {
        Task Handle(int id, CancellationToken ct = default);
    }

    public interface IActivarProducto
    {
        Task Handle(int id, CancellationToken ct = default);
    }

    public interface IGetProductoById
    {
        Task<ProductoReadDto?> Handle(int id, CancellationToken ct = default);
    }

    public interface IListarProductos
    {
        Task<IReadOnlyList<ProductoReadDto>> Handle(string? search = null, bool soloActivos = true, CancellationToken ct = default);
    }
}
