using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ventaWeb.Models
{
    public class Cliente
    {
        public int idCliente { get; set; }
        public string tipoDocu{ get; set; }
        public string nroDocu { get; set;}
        public string nombre { get; set; }
        public string apellido { get; set; }
        public string direccion { get; set;}
        public string fono { get; set;}
    }
}