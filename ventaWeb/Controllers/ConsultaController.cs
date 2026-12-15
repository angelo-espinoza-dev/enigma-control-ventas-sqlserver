using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ventaWeb.Models;

namespace ventaWeb.Controllers
{
    public class ConsultaController : Controller
    {
        string cadenasql = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
        // GET: Consulta
        public ActionResult ConsultaVenta()
        {
            Usuarios usuario = (Usuarios)Session["Usuario"];
            if (usuario != null)
            {
                List<Venta> ventas = new List<Venta>();
                using (var cn = new SqlConnection(cadenasql))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM VENTA", cn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        Venta venta = new Venta()
                        {
                            IdVenta = dr.GetInt32(0),
                            IdUsuario = dr.GetInt32(1),
                            IdCliente = dr.GetInt32(2),
                            Total = dr.GetDecimal(3),
                            MontoRecibido = dr.GetDecimal(4),
                            Vuelto = dr.GetDecimal(5),
                            FechaRegistro = dr.GetDateTime(6)
                        };

                        ventas.Add(venta);
                    }
                    dr.Close();
                }

                // Recorrer las ventas y obtener los nombres de usuario
                foreach (var venta in ventas)
                {
                    using (var cn = new SqlConnection(cadenasql))
                    {
                        cn.Open();

                        // Obtener el nombre del usuario
                        SqlCommand usuarioCmd = new SqlCommand("SELECT Nombres, Apellidos from USUARIO WHERE IdUsuario = @IdUsuario", cn);
                        usuarioCmd.Parameters.AddWithValue("@IdUsuario", venta.IdUsuario);
                        SqlDataReader usuarioDr = usuarioCmd.ExecuteReader();

                        if (usuarioDr.Read())
                        {
                            venta.NombreUsuario = usuarioDr.GetString(0);
                            venta.ApellidoUsuario = usuarioDr.GetString(1);
                        }

                        usuarioDr.Close();
                    }
                    using (var cn = new SqlConnection(cadenasql))
                    {
                        cn.Open();

                        // Obtener el nombre del usuario
                        SqlCommand usuarioCmd = new SqlCommand("SELECT Nombre, Apellido ,NumeroDocumento from CLIENTE WHERE IdCliente = @IdCliente", cn);
                        usuarioCmd.Parameters.AddWithValue("@IdCliente", venta.IdCliente);
                        SqlDataReader usuarioDr = usuarioCmd.ExecuteReader();

                        if (usuarioDr.Read())
                        {
                            venta.NombreCliente = usuarioDr.GetString(0);
                            venta.ApellidoCliente = usuarioDr.GetString(1);
                            venta.NumeroDni = usuarioDr.GetString(2);
                            
                        }

                    }
                }

                return View(ventas);
            }
            else
            {
                // Si no hay un usuario en la sesión, redirecciona a la página de inicio de sesión
                return RedirectToAction("Ingresar", "Login");
            }
        }

        public ActionResult Filtrar(DateTime? fechaInicio, DateTime? fechaFin)
        {
            List<Venta> ventas = new List<Venta>();

            // Verificar si se especificaron las fechas de inicio y fin
            if (fechaInicio.HasValue && fechaFin.HasValue)
            {
                // Aplicar el filtro de fechas en la consulta
                using (var cn = new SqlConnection(cadenasql))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM VENTA WHERE FechaRegistro >= @FechaInicio AND FechaRegistro < @FechaFin", cn);
                    cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.Value.Date);
                    cmd.Parameters.AddWithValue("@FechaFin", fechaFin.Value.Date.AddDays(1));
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        Venta venta = new Venta()
                        {
                            IdVenta = dr.GetInt32(0),
                            IdUsuario = dr.GetInt32(1),
                            IdCliente = dr.GetInt32(2),
                            Total = dr.GetDecimal(3),
                            MontoRecibido = dr.GetDecimal(4),
                            Vuelto = dr.GetDecimal(5),
                            FechaRegistro = dr.GetDateTime(6)
                        };

                        // Obtener el nombre del usuario
                        using (var cnUsuario = new SqlConnection(cadenasql))
                        {
                            cnUsuario.Open();
                            SqlCommand usuarioCmd = new SqlCommand("SELECT Nombres, Apellidos from USUARIO WHERE IdUsuario = @IdUsuario", cnUsuario);
                            usuarioCmd.Parameters.AddWithValue("@IdUsuario", venta.IdUsuario);
                            SqlDataReader usuarioDr = usuarioCmd.ExecuteReader();

                            if (usuarioDr.Read())
                            {
                                venta.NombreUsuario = usuarioDr.GetString(0);
                                venta.ApellidoUsuario = usuarioDr.GetString(1);
                            }

                            usuarioDr.Close();
                        }

                        // Obtener el nombre del cliente y el número de DNI
                        using (var cnCliente = new SqlConnection(cadenasql))
                        {
                            cnCliente.Open();
                            SqlCommand clienteCmd = new SqlCommand("SELECT Nombre, Apellido, NumeroDocumento from CLIENTE WHERE IdCliente = @IdCliente", cnCliente);
                            clienteCmd.Parameters.AddWithValue("@IdCliente", venta.IdCliente);
                            SqlDataReader clienteDr = clienteCmd.ExecuteReader();

                            if (clienteDr.Read())
                            {
                                venta.NombreCliente = clienteDr.GetString(0);
                                venta.ApellidoCliente = clienteDr.GetString(1);
                                venta.NumeroDni = clienteDr.GetString(2);
                            }

                            clienteDr.Close();
                        }

                        ventas.Add(venta);
                    }

                    dr.Close();
                }
            }
            else
            {
                // Consulta sin filtro de fechas
                using (var cn = new SqlConnection(cadenasql))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM VENTA", cn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        Venta venta = new Venta()
                        {
                            IdVenta = dr.GetInt32(0),
                            IdUsuario = dr.GetInt32(1),
                            IdCliente = dr.GetInt32(2),
                            Total = dr.GetDecimal(3),
                            MontoRecibido = dr.GetDecimal(4),
                            Vuelto = dr.GetDecimal(5),
                            FechaRegistro = dr.GetDateTime(6)
                        };

                        // Obtener el nombre del usuario
                        using (var cnUsuario = new SqlConnection(cadenasql))
                        {
                            cnUsuario.Open();
                            SqlCommand usuarioCmd = new SqlCommand("SELECT Nombres, Apellidos from USUARIO WHERE IdUsuario = @IdUsuario", cnUsuario);
                            usuarioCmd.Parameters.AddWithValue("@IdUsuario", venta.IdUsuario);
                            SqlDataReader usuarioDr = usuarioCmd.ExecuteReader();

                            if (usuarioDr.Read())
                            {
                                venta.NombreUsuario = usuarioDr.GetString(0);
                                venta.ApellidoUsuario = usuarioDr.GetString(1);
                            }

                            usuarioDr.Close();
                        }

                        // Obtener el nombre del cliente y el número de DNI
                        using (var cnCliente = new SqlConnection(cadenasql))
                        {
                            cnCliente.Open();
                            SqlCommand clienteCmd = new SqlCommand("SELECT Nombre, Apellido, NumeroDocumento from CLIENTE WHERE IdCliente = @IdCliente", cnCliente);
                            clienteCmd.Parameters.AddWithValue("@IdCliente", venta.IdCliente);
                            SqlDataReader clienteDr = clienteCmd.ExecuteReader();

                            if (clienteDr.Read())
                            {
                                venta.NombreCliente = clienteDr.GetString(0);
                                venta.ApellidoCliente = clienteDr.GetString(1);
                                venta.NumeroDni = clienteDr.GetString(2);
                            }

                            clienteDr.Close();
                        }

                        ventas.Add(venta);
                    }

                    dr.Close();
                }
            }

            // Guardar las fechas en ViewBag para que se muestren en los campos del formulario
            ViewBag.FechaInicio = fechaInicio?.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = fechaFin?.ToString("yyyy-MM-dd");

            return View("ConsultaVenta", ventas);
        }
    }
}