using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IAlertaStockRepository : IGenericRepository<AlertaStock>
    {
        Task<IReadOnlyList<AlertaStock>> ListByProductoAsync(int productoId, CancellationToken ct = default);
    }
}
