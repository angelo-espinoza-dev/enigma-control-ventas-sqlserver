using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ventaWeb.Models
{
    public class Venta
    {
        //Revisar formas de nombrar las clases usando CamelCase
        public int IdVenta { get; set; }

        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }

        public string ApellidoUsuario { get; set; }

        public int IdCliente { get; set; }

        public string NombreCliente { get; set; }
        public string ApellidoCliente { get; set; }

        public string NumeroDni { get; set; }
        public decimal Total { get; set; }
        public decimal MontoRecibido { get; set; }
        
        public decimal Vuelto { get; set; }

        public DateTime FechaRegistro { get; set; }
        public Cliente oCliente { get; set; }
        public Usuarios oUsuario{ get; set; }

        public Producto oProducto { get; set; }

        public DetalleVenta oDetalleVenta { get; set; }
        public List<DetalleVenta> Detalle { get; set; }

    }
}