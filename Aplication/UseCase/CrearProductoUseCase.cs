using Aplication.DTOS;
using Dominio.Entities;
using Dominio.Interfaces;
using System.Threading.Tasks;

namespace Aplication.UseCase
{
    public class CrearProductoUseCase
    {
        private readonly IProductoRepository _productoRepository;

        public CrearProductoUseCase(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public async Task<ProductoDTO> Execute(CrearProductoCommand command)
        {
            var producto = new Producto(command.Nombre, command.Precio);
            await _productoRepository.Add(producto);

            return new ProductoDTO
            {
                Uid = producto.Uid,
                Nombre = producto.Nombre,
                Precio = producto.Precio
            };
        }
    }
}
