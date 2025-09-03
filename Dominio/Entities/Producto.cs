using System;

namespace Dominio.Entities
{
    public class Producto
    {
        public Guid Uid { get; private set; }
        public string Nombre { get; private set; }
        public decimal Precio { get; private set; }

        private Producto() { }

        public Producto(string nombre, decimal precio)
        {
            Uid = Guid.NewGuid();
            Nombre = nombre;
            Precio = precio;
        }

        public void Update(string nombre, decimal precio)
        {
            Nombre = nombre;
            Precio = precio;
        }
    }
}
