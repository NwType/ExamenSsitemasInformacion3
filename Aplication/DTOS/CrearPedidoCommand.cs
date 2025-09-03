using System;

namespace Aplication.DTOS
{
    public class CrearPedidoCommand
    {
        public Guid ProductoUid { get; set; }
        public int Cantidad { get; set; }
    }
}
