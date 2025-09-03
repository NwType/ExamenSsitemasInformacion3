using Aplication.DTOS;
using Dominio.Entities;
using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aplication.UseCase
{
    public class CrearPedidoUseCase
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IProductoRepository _productoRepository;

        public CrearPedidoUseCase(IPedidoRepository pedidoRepository, IProductoRepository productoRepository)
        {
            _pedidoRepository = pedidoRepository;
            _productoRepository = productoRepository;
        }

        public async Task<PedidoDTO> Execute(CrearPedidoCommand command)
        {
            var producto = await _productoRepository.GetById(command.ProductoUid);
            if (producto == null)
            {
                throw new Exception($"Producto con Uid {command.ProductoUid} no encontrado.");
            }

            var pedido = new Pedido(DateTime.Now, command.ProductoUid, command.Cantidad, producto.Precio);
            await _pedidoRepository.Add(pedido);

            return new PedidoDTO
            {
                Uid = pedido.Uid,
                Fecha = pedido.Fecha,
                Total = pedido.Total,
                ProductoUid = pedido.ProductoUid,
                Cantidad = pedido.Cantidad
            };
        }
    }
}
