using System;

namespace Aplication.DTOS
{
    public class PedidoDTO
    {
        public Guid Uid { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public Guid ProductoUid { get; set; }
        public int Cantidad { get; set; }
    }
}
