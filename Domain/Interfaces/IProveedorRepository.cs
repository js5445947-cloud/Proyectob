using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IProveedorRepository : IGenericRepository<Proveedor>
    {
        Task<Proveedor?> GetByDocumentoAsync(string documento, CancellationToken ct = default);
    }
}
