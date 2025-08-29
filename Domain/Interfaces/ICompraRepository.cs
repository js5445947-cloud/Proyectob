using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ICompraRepository : IGenericRepository<Compra>
    {
        Task<Compra?> GetWithDetailsAsync(int id, CancellationToken ct = default); // incluye Detalles y Productos
        Task<IReadOnlyList<Compra>> ListByProveedorAsync(int proveedorId, CancellationToken ct = default);
    }
}
