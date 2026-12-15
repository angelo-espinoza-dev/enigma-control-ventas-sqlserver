using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ventaWeb.Models
{
    public class Producto
    {
        public int idProducto { get; set; }
        public string codProd { get; set; }
        public int valorCod { get; set; }
        public string nomProd { get; set; }
        public string descProd { get; set; }
        public int idCategoria { get; set; }

        public string estado { get; set; }
        public int stock { get; set; }
        public decimal precio { get; set; }
        public string descCat { get; set; }
        public DateTime FechaRegistro { get; set; }


        
    }
}