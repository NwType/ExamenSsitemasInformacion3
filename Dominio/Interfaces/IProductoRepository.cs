using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IProductoRepository
    {
        Task Add(Producto producto);
        Task<Producto> GetById(Guid uid);
        Task<IEnumerable<Producto>> GetAll();
        Task Update(Producto producto);
        Task Delete(Guid uid);
    }
}
