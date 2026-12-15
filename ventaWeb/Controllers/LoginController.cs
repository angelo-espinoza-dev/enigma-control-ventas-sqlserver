using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ventaWeb.Models;
using System.Configuration;

namespace ventaWeb.Controllers
{
    public class LoginController : Controller
    {
        string cadenasql = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

        // GET: Login
        public ActionResult Ingresar()
        {
            return View();
        }

        public int LoginUsuario(string Usuario, string Clave)
        {
            int respuesta = 0;
            using (var cn = new SqlConnection(cadenasql))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_LoginUsuario", cn);
                    cmd.Parameters.AddWithValue("@Correo", Usuario);
                    cmd.Parameters.AddWithValue("@Clave", Clave);
                    cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();

                    cmd.ExecuteNonQuery();

                    respuesta = Convert.ToInt32(cmd.Parameters["@IdUsuario"].Value);

                }
                catch (Exception ex)
                {
                    respuesta = 0;
                }
            }
            return respuesta;
        }

        [HttpPost]
        public ActionResult IngresarDatos(string correo, string pw)
        {
            //!!!Recomendar: Usar dapper para simplificar la capa de acesso de a datos 

            //string connectionString = "server=DESKTOP-N1VTCV3; database=EFSRT; integrated security=true"; 

            using (SqlConnection connection = new SqlConnection(cadenasql))
            {
                connection.Open();

                string query = "SELECT U.IdUsuario,U.Nombres, U.Apellidos, R.Descripcion FROM USUARIO U INNER JOIN ROL R ON U.IdRol = R.IdRol WHERE U.Correo = @Correo AND U.Clave = @Clave";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Correo", correo);
                    command.Parameters.AddWithValue("@Clave", pw);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int idUsuario = reader.GetInt32(0);
                            string nombres = reader.GetString(1);
                            string apellidos = reader.GetString(2);
                            string rol = reader.GetString(3);

                            // Crear objeto Usuarios con los datos obtenidos
                            Usuarios usuario = new Usuarios
                            {
                                idUsuario = idUsuario,
                                nomUsu = nombres,
                                apeUsu = apellidos,
                                DescripcionRol = rol
                            };

                            // Almacenar el objeto usuario en la sesión
                            Session["Usuario"] = usuario;

                            return RedirectToAction("Inicio", "Home");
                        }
                        else
                        {
                            ViewBag.Error = "Usuario no encontrado";
                            return View("Ingresar");
                        }
                    }
                }
            }
        }
    }
}
        