using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace ventaWeb.Models
{
    public class Usuarios
    {
        public int idUsuario { get; set; }
        public string nomUsu { get; set; }
        public string apeUsu { get; set; }
        public string  correo { get; set; }
       
        [DataType(DataType.Password)]
        public string pw { get; set; }
        public int idTienda { get; set; }
         public string NombreTienda{ get; set; }
        public int idRol { get; set; }
        public string DescripcionRol { get; set; }

        public string estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}