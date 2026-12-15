using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ventaWeb.Models
{
    public class DetalleVenta
    {
        public int IdDetalleVenta { get; set; } 
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaRegistro { get; set; }

    }
}