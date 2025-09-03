using System;

namespace Aplication.DTOS
{
    public class ProductoDTO
    {
        public Guid Uid { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    }
}
