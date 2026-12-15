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
    public class ClienteController : Controller
    {
        string cadenasql = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
        // GET: Cliente
        public ActionResult DatosCliente()
        {
            List<Cliente> clientes = new List<Cliente>();
            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM CLIENTE", cn);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    clientes.Add(new Cliente()
                    {
                        idCliente = dr.GetInt32(0),
                        tipoDocu = dr.GetString(1),
                        nroDocu = dr.GetString(2),
                        nombre = dr.GetString(3),
                        apellido = dr.GetString(4),
                        direccion = dr.GetString(5),
                        fono = dr.GetString(6)
                    });
                }
                dr.Close();
            }
            return View(clientes);
        }
        [HttpGet]
        public ActionResult Registrar()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Editar(int? idcliente)
        {
            if (idcliente == null)
                return RedirectToAction("DatosCliente", "Cliente");

            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM CLIENTE WHERE idCliente = @IdCliente", cn);
                cmd.Parameters.AddWithValue("@IdCliente", idcliente);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Cliente cliente = new Cliente()
                    {
                        idCliente = dr.GetInt32(0),
                        tipoDocu = dr.GetString(1),
                        nroDocu = dr.GetString(2),
                        nombre = dr.GetString(3),
                        apellido = dr.GetString(4),
                        direccion = dr.GetString(5),
                        fono = dr.GetString(6)
                    };

                    return View(cliente);
                }

                dr.Close();
            }

            return RedirectToAction("DatosCliente", "Cliente");
        }
        [HttpGet]
        public ActionResult Eliminar(int? idcliente)
        {
            if (idcliente == null)
                return RedirectToAction("DatosCliente", "Cliente");

            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM CLIENTE WHERE idCliente = @IdCliente", cn);
                cmd.Parameters.AddWithValue("@IdCliente", idcliente);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Cliente cliente = new Cliente()
                    {
                        idCliente = dr.GetInt32(0),
                        tipoDocu = dr.GetString(1),
                        nroDocu = dr.GetString(2),
                        nombre = dr.GetString(3),
                        apellido = dr.GetString(4),
                        direccion = dr.GetString(5),
                        fono = dr.GetString(6)
                    };

                    return View(cliente);
                }

                dr.Close();
            }

            return RedirectToAction("DatosCliente", "Cliente");
        }
        [HttpGet]
        public ActionResult Buscar(string filtro)
        {
            List<Cliente> clientes = new List<Cliente>();

            if (string.IsNullOrEmpty(filtro))
            {
                // Si no se proporciona ningún filtro de búsqueda, redirige a la acción Index existente
                return RedirectToAction("DatosCliente");
            }

            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM CLIENTE WHERE Nombre LIKE @Filtro OR Apellido LIKE @Filtro OR NumeroDocumento LIKE @Filtro", cn);
                cmd.Parameters.AddWithValue("@Filtro", "%" + filtro + "%");
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    clientes.Add(new Cliente()
                    {
                        idCliente = dr.GetInt32(0),
                        tipoDocu = dr.GetString(1),
                        nroDocu = dr.GetString(2),
                        nombre = dr.GetString(3),
                        apellido = dr.GetString(4),
                        direccion = dr.GetString(5),
                        fono = dr.GetString(6)
                    });
                }
                dr.Close();
            }

            // Devuelve la vista con los clientes filtrados
            return View("DatosCliente", clientes);
        }
        [HttpPost]
        public ActionResult RegistrarCliente(Cliente regcliente)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TipoDocumento", regcliente.tipoDocu);
                cmd.Parameters.AddWithValue("@NumeroDocumento", regcliente.nroDocu);
                cmd.Parameters.AddWithValue("@Nombre", regcliente.nombre);
                cmd.Parameters.AddWithValue("@Apellido", regcliente.apellido);
                cmd.Parameters.AddWithValue("@Direccion", regcliente.direccion);
                cmd.Parameters.AddWithValue("@Telefono", regcliente.fono);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosCliente", "Cliente");
        }
        [HttpPost]
        public ActionResult EditarCliente(Cliente clienteActualizado)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_ModificarCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdCliente", clienteActualizado.idCliente);
                cmd.Parameters.AddWithValue("@TipoDocumento", clienteActualizado.tipoDocu);
                cmd.Parameters.AddWithValue("@NumeroDocumento", clienteActualizado.nroDocu);
                cmd.Parameters.AddWithValue("@Nombre", clienteActualizado.nombre);
                cmd.Parameters.AddWithValue("@Apellido", clienteActualizado.apellido);
                cmd.Parameters.AddWithValue("@Direccion", clienteActualizado.direccion);
                cmd.Parameters.AddWithValue("@Telefono", clienteActualizado.fono);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosCliente", "Cliente");
        }
        [HttpPost]
        public ActionResult EliminarCliente(int? idCliente)
        {
            if (idCliente == null)
                return RedirectToAction("DatosCliente", "Cliente");

            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_EliminarCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosCliente", "Cliente");
        }
    }
}
