using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ventaWeb.Models;

namespace ventaWeb.Controllers
{
    public class RolController : Controller
    {
        string cadenasql = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
        // GET: Rol

        public ActionResult DatosRol()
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
                dr.Close();
            }
            return View(roles);
        }
        [HttpGet]
            public ActionResult Registrar() {
            return View();
        }

        [HttpGet]
        public ActionResult Editar(int? idRol)
        {
            if (idRol == null)
                return RedirectToAction("Datos", "Rol");

            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM ROL WHERE idRol = @IdRol", cn);
                cmd.Parameters.AddWithValue("@IdRol", idRol);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Rol rol = new Rol()
                    {
                        idRol = dr.GetInt32(0),
                        descRol = dr.GetString(1),
                        estado = dr.GetString(2)
                    };

                    return View(rol);
                }

                dr.Close();
            }

            return RedirectToAction("DatosRol", "Rol");
        }

        [HttpGet]
        public ActionResult Eliminar(int? idRol)
        {
            if (idRol == null)
                return RedirectToAction("DatosRol", "Rol");

            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM ROL WHERE idRol = @IdRol", cn);
                cmd.Parameters.AddWithValue("@IdRol", idRol);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    Rol rol = new Rol()
                    {
                        idRol = dr.GetInt32(0),
                        descRol = dr.GetString(1),
                        estado = dr.GetString(2)
                    };

                    return View(rol);
                }


                dr.Close();
            }

            return RedirectToAction("DatosRol", "Rol");
        }

        [HttpGet]
        public ActionResult Buscar(string filtro)
        {
            List<Rol> roles = new List<Rol>();

            if (string.IsNullOrEmpty(filtro))
            {
                // Si no se proporciona ningún filtro de búsqueda, redirige a la acción Datos existente
                return RedirectToAction("DatosRol");
            }

            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM ROL WHERE descripcion LIKE @Filtro", cn);
                cmd.Parameters.AddWithValue("@Filtro", "%" + filtro + "%");
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Rol rol = new Rol()
                    {
                        idRol = dr.GetInt32(0),
                        descRol = dr.GetString(1),
                        estado = dr.GetString(2)
                    };

                    roles.Add(rol);
                }

                dr.Close();
            }

            // Devuelve la vista con los roles filtrados
            return View("DatosRol", roles);
        }

        [HttpPost]
        public ActionResult RegistrarRol(Rol regRol)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarRol", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Descripcion", regRol.descRol);
                cmd.Parameters.AddWithValue("@Estado", regRol.estado);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosRol", "Rol");
        }

        public ActionResult GuardarRol(Rol rol)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_ModificarRol", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdRol", rol.idRol);
                cmd.Parameters.AddWithValue("@Descripcion", rol.descRol);
                cmd.Parameters.AddWithValue("@Estado", rol.estado);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosRol", "Rol");
        }

        public ActionResult EliminarRol(int idRol)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_EliminarRol", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdRol", idRol);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosRol", "Rol");
        }
    }
}
