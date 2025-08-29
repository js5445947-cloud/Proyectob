using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Application.Abstractions
{
    public interface IAppDbContext
    {
        DbSet<Producto> Productos { get; }
        DbSet<Cliente> Clientes { get; }
        DbSet<Proveedor> Proveedores { get; }
        DbSet<Venta> Ventas { get; }
        DbSet<DetalleVenta> DetallesVenta { get; }
        DbSet<Compra> Compras { get; }
        DbSet<DetalleCompra> DetallesCompra { get; }
        DbSet<Promocion> Promociones { get; }
        DbSet<Devolucion> Devoluciones { get; }
        DbSet<AlertaStock> AlertasStock { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
