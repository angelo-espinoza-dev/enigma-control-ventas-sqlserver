using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration; //web.config
using System.Data;
using System.Data.SqlClient; //Sql Server
using ventaWeb.Models; //clase Cliente importada
using System.Globalization;
using System.Xml.Linq;
using System.Xml;
using Microsoft.SqlServer.Server;

namespace ventaWeb.Controllers
{
    public class VentasController : Controller
    {
        string cadenasql = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

        IEnumerable<Cliente> clientes()
        {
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
                    cn.Close();
                    dr.Close();

                }
                return clientes;
            }
        }

        IEnumerable<Venta> ventas()
        {
            List<Venta> ventas = new List<Venta>();

            return ventas;
        }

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
                        DescripcionRol = dr.GetString(8) // Descripción del rol
                    });
                }
                cn.Close();
                dr.Close();
            }
            return usuario;
        }
        // Almacenar cadena
        IEnumerable<Producto> productos()
        {
            List<Producto> producto = new List<Producto>();
            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_ObtenerProductos", cn);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    producto.Add(new Producto()
                    {
                        idProducto = dr.GetInt32(0),
                        codProd = dr.GetString(1),
                        valorCod = dr.GetInt32(2),
                        nomProd = dr.GetString(3),
                        descProd = dr.GetString(4),
                        idCategoria = dr.GetInt32(5),
                        estado = dr.GetString(6),
                        FechaRegistro = dr.GetDateTime(7),
                        precio = dr.GetDecimal(8),
                        stock = dr.GetInt32(9),
                        descCat = dr.GetString(10)
                    });
                }
                cn.Close();
                dr.Close();
            }
            return producto;
        }
        IEnumerable<Categoria> categorias()
        {
            {
                List<Categoria> categorias = new List<Categoria>();
                using (var cn = new SqlConnection(cadenasql))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM CATEGORIA", cn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        categorias.Add(new Categoria()
                        {
                            idCategoria = dr.GetInt32(0),
                            descCat = dr.GetString(1),
                            estado = dr.GetString(2)
                        });
                    }
                    cn.Close();
                    dr.Close();
                }
                return categorias;
            }
        }

        public ActionResult RegistrarVenta()
        {
            Usuarios usuario = (Usuarios)Session["Usuario"];
            if (usuario != null)
            {
                ViewBag.NombreUsuario = usuario.nomUsu + " " + usuario.apeUsu;

                var listaClientes = clientes().Select(c => new
                {
                    idCliente = c.idCliente,
                    nombreCompleto = c.nombre + " " + c.apellido
                });

                ViewBag.Clientes = new SelectList(listaClientes, "idCliente", "nombreCompleto");
                ViewBag.Categorias = new SelectList(categorias(), "idCategoria", "descCat");
                ViewBag.Productos = new SelectList(productos(), "idProducto", "nomProd");

                IEnumerable<Venta> ventasList = ventas();
                return View(ventasList);
            }
            else
            {
                // Si no hay un usuario en la sesión, redirecciona a la página de inicio de sesión
                return RedirectToAction("Ingresar", "Login");
            }
        }


        public JsonResult GetProductosByCategoria(int categoriaId)
        {

            string query = "SELECT IdProducto, Nombre FROM Producto WHERE IdCategoria = @categoriaId";

            var productos = new List<Producto>();

            using (SqlConnection connection = new SqlConnection(cadenasql))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@categoriaId", categoriaId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = Convert.ToInt32(reader["IdProducto"]);
                            string nombre = reader["Nombre"].ToString();

                            productos.Add(new Producto { idProducto = id, nomProd = nombre });
                        }
                    }
                }
            }

            var productosSelectList = productos.Select(p => new SelectListItem
            {
                Value = p.idProducto.ToString(),
                Text = p.nomProd
            }).ToList();

            return Json(new { data = productosSelectList }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GrabarVenta(Venta informacionVenta)
        {

            var idVenta = 0;

            string queryVenta = "INSERT INTO [dbo].[VENTA] ([IdUsuario],[IdCliente],[Total],[MontoRecibido],[Vuelto],[FechaRegistro])" +
                        " VALUES (@IdUsuario,@IdCliente,@Total,@MontoRecibido, @Vuelto, @FechaRegistro) SELECT SCOPE_IDENTITY()";

            string queryDetalle = "INSERT INTO [dbo].[DETALLEVENTA]([IdVenta],[IdProducto],[Precio],[Cantidad],[Total],[FechaRegistro]) VALUES (@IdVenta,@IdProducto,@Precio,@Cantidad,@Total,@FechaRegistro) ";

            #region "Preparando la información de la venta para ser guardada"


            //?: Utilizando Elvis-Operator para acceder a la propiedad y evitar dar error cuando es null
            if (informacionVenta?.Detalle != null)
            {

                //Obteniendo la informacion del usuario
                if (Session["Usuario"] == null)
                    RedirectToAction("Ingresar", "Login");

                var usuario = Session["Usuario"] as Usuarios;
                informacionVenta.IdUsuario = usuario.idUsuario;

                foreach (var itemDetalle in informacionVenta.Detalle)
                {
                    itemDetalle.Precio = GetProductoPrecio(itemDetalle.IdProducto);
                    itemDetalle.Total = itemDetalle.Precio * itemDetalle.Cantidad;
                }
                //Usando LINQ en memoria
                informacionVenta.Total = informacionVenta.Detalle.Sum(p => p.Total);
                informacionVenta.Vuelto = informacionVenta.MontoRecibido - informacionVenta.Total;
            }

            //GetProductoPrecio()

            #endregion

            #region "Grabando en la base datos"

            using (SqlConnection connection = new SqlConnection(cadenasql))
            {
                connection.Open();

                //Grabando la cabecera de la venta
                using (SqlCommand command = new SqlCommand(queryVenta, connection))
                {
                    command.Parameters.AddWithValue("@IdUsuario", 1);
                    command.Parameters.AddWithValue("@IdCliente", informacionVenta.IdCliente);
                    command.Parameters.AddWithValue("@Total", informacionVenta.Total);
                    command.Parameters.AddWithValue("@MontoRecibido", informacionVenta.MontoRecibido);
                    command.Parameters.AddWithValue("@Vuelto", informacionVenta.Vuelto);
                    command.Parameters.AddWithValue("@FechaRegistro", DateTime.Now);

                    idVenta = Convert.ToInt32(command.ExecuteScalar());

                }

                //Grabando el detalle de la venta
                foreach (var itemDetalle in informacionVenta.Detalle)
                {
                    using (SqlCommand command = new SqlCommand(queryDetalle, connection))
                    {
                        command.Parameters.AddWithValue("@IdVenta", idVenta);
                        command.Parameters.AddWithValue("@IdProducto", itemDetalle.IdProducto);
                        command.Parameters.AddWithValue("@Precio", itemDetalle.Precio);
                        command.Parameters.AddWithValue("@Cantidad", itemDetalle.Cantidad);
                        command.Parameters.AddWithValue("@Total", itemDetalle.Total);
                        command.Parameters.AddWithValue("@FechaRegistro", DateTime.Now);

                        command.ExecuteNonQuery();

                    }
                }
            }

            #endregion

            return Json(new { idVenta, informacionVenta.MontoRecibido, informacionVenta.Total, informacionVenta.Vuelto });
        }

        public decimal GetProductoPrecio(int idProducto)
        {
            //Adicionando el Hint de SQL llamado NOLOCK
            decimal precio = 0;

            string query = "SELECT PrecioUnidadVenta FROM Producto WITH(NOLOCK) WHERE IdProducto = @IdProducto";


            using (SqlConnection connection = new SqlConnection(cadenasql))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IdProducto", idProducto);
                    precio = Convert.ToDecimal(command.ExecuteScalar());

                }
            }

            return precio;

        }
        public ActionResult Documento(int IdVenta = 0)
        {
            Venta oVenta = new Venta();

            using (SqlConnection connection = new SqlConnection(cadenasql))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("usp_ObtenerDetalleVenta", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@IdVenta", IdVenta);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    oVenta.Detalle = new List<DetalleVenta>();

                    oVenta.IdVenta = (int)reader["IdVenta"];
                    oVenta.IdUsuario = (int)reader["IdUsuario"];
                    oVenta.IdCliente = (int)reader["IdCliente"];
                    oVenta.Total = (decimal)reader["Total"];
                    oVenta.MontoRecibido = (decimal)reader["MontoRecibido"];
                    oVenta.Vuelto = (decimal)reader["Vuelto"];
                    oVenta.FechaRegistro = (DateTime)reader["FechaRegistro"];

                    // Datos del cliente
                    oVenta.oCliente = new Cliente();
                    oVenta.oCliente.nombre = (string)reader["NombreCliente"];
                    oVenta.oCliente.apellido = (string)reader["ApellidoCliente"];
                    oVenta.oCliente.direccion = (string)reader["DireccionCliente"];
                    oVenta.oCliente.nroDocu = (string)reader["NumeroDocumentoCliente"];
                    oVenta.oCliente.fono = (string)reader["TelefonoCliente"];

                    // Datos del Usuario
                    oVenta.oUsuario = new Usuarios();
                    oVenta.oUsuario.nomUsu = (string)reader["NombreUsuario"];
                    oVenta.oUsuario.apeUsu = (string)reader["ApellidoUsuario"];

                    // Detalles de venta
                    do
                    {
                        DetalleVenta detalle = new DetalleVenta();
                        detalle.IdVenta = (int)reader["IdVentaDV"];
                        detalle.Cantidad = (int)reader["Cantidad"];
                        detalle.Precio = (decimal)reader["Precio"];
                        detalle.Total = (decimal)reader["Total"];

                        // Datos del Producto
                        detalle.IdProducto = (int)reader["IdProducto"];
                        detalle.Descripcion = (string)reader["DescripcionProducto"];

                        oVenta.Detalle.Add(detalle);
                    }
                    while (reader.Read());
                }

                reader.Close();
            }

            return View(oVenta);
        }

        public decimal obtenerPrecioProducto(int productoId)
        {
            decimal precio = 0;

           

            using (SqlConnection connection = new SqlConnection(cadenasql))
            {
                connection.Open();

                string query = "SELECT PrecioUnidadVenta FROM Producto WHERE IdProducto = @ProductoId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductoId", productoId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            precio = (decimal)reader["PrecioUnidadVenta"];
                        }
                    }
                }
            }

            return precio;
        }

    }

}


