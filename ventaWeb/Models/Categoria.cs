using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ventaWeb.Models
{
    public class Categoria
    {
        public int idCategoria { get; set; }
        public string descCat { get; set; }
        public string estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}