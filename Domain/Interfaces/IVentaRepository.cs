using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IVentaRepository : IGenericRepository<Venta>
    {
        Task<Venta?> GetWithDetailsAsync(int id, CancellationToken ct = default); // incluye Detalles y Productos
        Task<decimal> GetTotalDiaAsync(DateTime fecha, CancellationToken ct = default);
        Task<IReadOnlyList<Venta>> ListByClienteAsync(int clienteId, CancellationToken ct = default);
    }
}
