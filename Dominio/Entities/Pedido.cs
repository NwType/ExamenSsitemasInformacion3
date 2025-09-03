using System;
using System.Collections.Generic;
using System.Linq;

namespace Dominio.Entities
{
    public class Pedido
    {
        public Guid Uid { get; private set; }
        public DateTime Fecha { get; private set; }
        public decimal Total { get; private set; }
        public Guid ProductoUid { get; private set; }
        public int Cantidad { get; private set; }


        public Producto Producto { get; private set; }


        private Pedido() { }

        public Pedido(DateTime fecha, Guid productoUid, int cantidad, decimal precioUnitario)
        {
            Uid = Guid.NewGuid();
            Fecha = fecha;
            ProductoUid = productoUid;
            Cantidad = cantidad;
            CalcularTotal(precioUnitario);
        }

        public void CalcularTotal(decimal precioUnitario)
        {
            Total = Cantidad * precioUnitario;
        }
    }
}
