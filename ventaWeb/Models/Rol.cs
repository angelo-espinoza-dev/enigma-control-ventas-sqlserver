using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ventaWeb.Models
{
    public class Rol
    {
        public int idRol { get; set; }
        public string descRol { get; set; }
        public string estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}