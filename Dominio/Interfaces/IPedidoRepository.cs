using Dominio.Entities;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IPedidoRepository
    {
        Task Add(Pedido pedido);
    }
}
