using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ventaWeb.Models;

namespace ventaWeb.Controllers
{
    public class UsuarioController : Controller
    {
        string cadenasql = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

        IEnumerable<Usuarios> usuarios()
        {
            List<Usuarios> usuario = new List<Usuarios>();
            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_ObtenerDatosUsuarios", cn);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    usuario.Add(new Usuarios()
                    {
                        idUsuario = dr.GetInt32(0),
                        nomUsu = dr.GetString(1),
                        apeUsu = dr.GetString(2),
                        correo = dr.GetString(3),
                        pw = dr.GetString(4),
                        
                        idRol = dr.GetInt32(5),
                        estado = dr.GetString(6),
                        FechaRegistro = dr.GetDateTime(7),
                         // Nombre de la tienda
                        DescripcionRol = dr.GetString(8) // Descripción del rol
                    });
                }
                cn.Close();
                dr.Close();
            }
            return usuario;
        }
        
        IEnumerable<Rol> roles() 
        {
        List<Rol> roles = new List<Rol>();
        using (var cn = new SqlConnection(cadenasql))
        {
            cn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM ROL", cn);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                roles.Add(new Rol()
                {
                    idRol = dr.GetInt32(0),
                    descRol = dr.GetString(1),
                    estado = dr.GetString(2)
                });
            }
            cn.Close();
            dr.Close();
        }
        return (roles);
    }
  
        public ActionResult DatosUsuario() 
        { 
        return View(usuarios());
        }
        public ActionResult Registrar() 
        {
            //ViewBag.tiendas = new SelectList(tiendas(), "idTienda", "nombre");
            ViewBag.roles = new SelectList(roles(), "idRol", "descRol");
            return View(new Usuarios());
        }

        // GET: 
       [HttpGet] 
        public ActionResult Editar(int? idUsuario)
        {
              if (idUsuario == null)
                    return RedirectToAction("DatosUsuario", "Usuario");

            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM USUARIO WHERE IdUsuario = @IdUsuario", cn);
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Usuarios usuario = new Usuarios()
                    {
                        idUsuario  = dr.GetInt32(0),
                        nomUsu = dr.GetString(1),
                        apeUsu = dr.GetString(2),
                        correo = dr.GetString(3),
                        pw = dr.GetString(4),
                        
                        idRol = dr.GetInt32(5),
                        estado = dr.GetString(6),
                        FechaRegistro = dr.GetDateTime(7)
                    };

                  
                    ViewBag.roles = new SelectList(roles(), "idRol", "descRol", usuario.idRol);

                    return View(usuario);
                }

                dr.Close();
            }

            return RedirectToAction("DatosUsuario");
        }
       [HttpGet]
        public ActionResult Eliminar(int? idUsuario)
        {
            if (idUsuario == null)
                return RedirectToAction("DatosUsuario", "Usuario");

            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Usuario WHERE idUsuario = @idUsuario", cn);
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    Usuarios usuario = new Usuarios()
                    {
                        idUsuario = dr.GetInt32(0),
                        nomUsu = dr.GetString(1),
                        apeUsu = dr.GetString(2),
                        correo = dr.GetString(3),
                        pw = dr.GetString(4),
                    
                        idRol = dr.GetInt32(5),
                        estado = dr.GetString(6),
                        FechaRegistro = dr.GetDateTime(7)
                    };

                    return View(usuario);
                }

                dr.Close();
            }

            return RedirectToAction("DatosUsuario", "Usuario");
        }
        [HttpGet]
        public ActionResult Buscar(string filtro)
        {
            List<Usuarios> usuarios = new List<Usuarios>();

            if (string.IsNullOrEmpty(filtro))
            {
                // Si no se proporciona ningún filtro de búsqueda, redirige a la acción DatosUsuario existente
                return RedirectToAction("DatosUsuario");
            }

            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM USUARIO WHERE Nombres LIKE @Filtro OR Apellidos LIKE @Filtro OR Correo LIKE @Filtro", cn);
                cmd.Parameters.AddWithValue("@Filtro", "%" + filtro + "%");
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    usuarios.Add(new Usuarios()
                    {
                        idUsuario = dr.GetInt32(0),
                        nomUsu = dr.GetString(1),
                        apeUsu = dr.GetString(2),
                        correo = dr.GetString(3),
                        pw = dr.GetString(4),
                        
                        idRol = dr.GetInt32(5),
                        estado = dr.GetString(6),
                        FechaRegistro = dr.GetDateTime(7),
                        // Obtener el nombre de la tienda
                        DescripcionRol = GetDescripcionRol(dr.GetInt32(5)) // Obtener la descripción del rol
                    });
                }

                dr.Close();
            }

            // Devuelve la vista con los usuarios filtrados
            return View("DatosUsuario", usuarios);
        }

        // POST:
        [HttpPost]
        public ActionResult RegistrarUsuario(Usuarios regUsuario)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombres", regUsuario.nomUsu);
                cmd.Parameters.AddWithValue("@Apellidos", regUsuario.apeUsu);
                cmd.Parameters.AddWithValue("@Correo", regUsuario.correo);
                cmd.Parameters.AddWithValue("@Clave", regUsuario.pw);
           
                cmd.Parameters.AddWithValue("@IdRol", regUsuario.idRol);
                cmd.Parameters.AddWithValue("@Estado", regUsuario.estado);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);
                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);

                // Utiliza el valor de 'resultado' según sea necesario


            }

         
            return RedirectToAction("DatosUsuario", "Usuario"); 
        }
        [HttpPost]
        public ActionResult GuardarUsuario(Usuarios usuario)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_ModificarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdUsuario", usuario.idUsuario);
                cmd.Parameters.AddWithValue("@Nombres", usuario.nomUsu);
                cmd.Parameters.AddWithValue("@Apellidos", usuario.apeUsu);
                cmd.Parameters.AddWithValue("@Correo", usuario.correo);
                cmd.Parameters.AddWithValue("@Clave", usuario.pw);
                //cmd.Parameters.AddWithValue("@IdTienda", usuario.idTienda);
                cmd.Parameters.AddWithValue("@IdRol", usuario.idRol);
                cmd.Parameters.AddWithValue("@Estado", usuario.estado);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosUsuario");
        }
        [HttpPost]
        public ActionResult EliminarUsuario(int idUsuario)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_EliminarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);

            }

            return RedirectToAction("DatosUsuario","Usuario");
        }
        // Método para obtener el nombre de la tienda según el ID de tienda
        private string GetNombreTienda(int idTienda)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT nombre FROM TIENDA WHERE idTienda = @IdTienda", cn);
                cmd.Parameters.AddWithValue("@IdTienda", idTienda);
                string nombreTienda = (string)cmd.ExecuteScalar();
                return nombreTienda;
            }
        }

        // Método para obtener la descripción del rol según el ID de rol
        private string GetDescripcionRol(int idRol)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Descripcion FROM ROL WHERE idRol = @IdRol", cn);
                cmd.Parameters.AddWithValue("@IdRol", idRol);
                string descripcionRol = (string)cmd.ExecuteScalar();
                return descripcionRol;
            }
        }
    }

}