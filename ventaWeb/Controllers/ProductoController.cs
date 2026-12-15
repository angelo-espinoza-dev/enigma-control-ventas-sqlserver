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
    public class ProductoController : Controller
    {
        string cadenasql = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
       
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
                        precio= dr.GetDecimal(8),
                        stock=dr.GetInt32(9),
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
    
        // GET: Producto
        public ActionResult DatosProducto()
        {
            return View(productos());
        }
        [HttpGet]
        public ActionResult Registrar()
        {
            ViewBag.categorias = new SelectList(categorias(), "idCategoria", "descCat");
            return View(new Producto());
        }
        [HttpGet]
        public ActionResult Editar(int? idProducto)
        {
            if (idProducto == null)
                return RedirectToAction("DatosProducto", "Producto");

            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM PRODUCTO WHERE IdProducto = @IdProducto", cn);
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Producto producto = new Producto()
                    {
                        idProducto = dr.GetInt32(0),
                        codProd = dr.GetString(1),
                        valorCod = dr.GetInt32(2),
                        nomProd = dr.GetString(3),
                        descProd = dr.GetString(4),
                        idCategoria = dr.GetInt32(5),
                        estado = dr.GetString(6),
                        FechaRegistro = dr.GetDateTime(7),
                        precio=dr.GetDecimal(8),
                        stock= dr.GetInt32(9)
                        
                    };

                    ViewBag.categorias = categorias().Select(c => new SelectListItem
                    {
                        Value = c.idCategoria.ToString(),
                        Text = c.descCat
                    });

                    return View(producto);
                }

                dr.Close();
                cn.Close();
            }

            return RedirectToAction("DatosProducto");
        }

        [HttpGet]
        public ActionResult Eliminar(int? idProducto)
        {
            if (idProducto == null)
                return RedirectToAction("DatosProducto", "Producto");

            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM PRODUCTO WHERE IdProducto = @IdProducto", cn);
                cmd.Parameters.AddWithValue("@IdProducto", idProducto); // Corregir el nombre del parámetro
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Producto producto = new Producto()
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
                        stock = dr.GetInt32(9)
                    };

                    ViewBag.categorias = new SelectList(categorias(), "idCategoria", "descCat");

                    return View(producto);
                }

                dr.Close();
            }

            return RedirectToAction("DatosProducto");
        }

        [HttpGet]
        public ActionResult Buscar(string filtro)
        {
            List<Producto> productos = new List<Producto>();

            if (string.IsNullOrEmpty(filtro))
            {
                // Si no se proporciona ningún filtro de búsqueda, redirige a la acción DatosUsuario existente
                return RedirectToAction("DatosProducto");
            }

            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM PRODUCTO WHERE Nombre LIKE @Filtro OR Codigo LIKE @Filtro ", cn);
                cmd.Parameters.AddWithValue("@Filtro", "%" + filtro + "%");
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    productos.Add(new Producto()
                    {
                        idProducto = dr.GetInt32(0),
                        codProd = dr.GetString(1),
                        valorCod = dr.GetInt32(2),
                        nomProd = dr.GetString(3),
                        descProd = dr.GetString(4),
                        idCategoria = dr.GetInt32(5),
                        estado = dr.GetString(6),
                        stock=dr.GetInt32(7),
                        precio= dr.GetDecimal(8),
                        descCat=GetDescripcionCategoria(dr.GetInt32(5))// Obtener la descripción del rol
                    });
                }

                dr.Close();
            }

            // Devuelve la vista con los usuarios filtrados
            return View("DatosProducto", productos);
        }
   


        [HttpPost]
        public ActionResult RegistrarProducto(Producto regProducto)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", regProducto.nomProd);
                cmd.Parameters.AddWithValue("@Descripcion", regProducto.descProd);
                cmd.Parameters.AddWithValue("@IdCategoria", regProducto.idCategoria);
                cmd.Parameters.AddWithValue("@Estado", regProducto.estado);
                cmd.Parameters.AddWithValue("@Stock", regProducto.stock);
                cmd.Parameters.AddWithValue("@Precio", regProducto.precio);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();

                // Generar código y valor de código
                string codigo = GetNextCodigo(cn);
                int valorCodigo = GetNextValorCodigo(cn);

                // Asignar los valores generados al objeto Producto
                regProducto.codProd = codigo;
                regProducto.valorCod = valorCodigo;

                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);

                
            }

            return RedirectToAction("DatosProducto", "Producto");
        }

        [HttpPost]
        public ActionResult EditarProducto(Producto regProducto)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_ModificarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdProducto", regProducto.idProducto);
                cmd.Parameters.AddWithValue("@Nombre", regProducto.nomProd);
                cmd.Parameters.AddWithValue("@Descripcion", regProducto.descProd);
                cmd.Parameters.AddWithValue("@IdCategoria", regProducto.idCategoria);
                cmd.Parameters.AddWithValue("@Estado", regProducto.estado);
                cmd.Parameters.AddWithValue("@Stock", regProducto.stock);
                cmd.Parameters.AddWithValue("@Precio", regProducto.precio);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
                cn.Close();
            }

            return RedirectToAction("DatosProducto");
        }


        [HttpPost]
        public ActionResult EliminarProducto(int idProducto)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_EliminarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdProducto", idProducto);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);

            }

            return RedirectToAction("DatosProducto", "Producto");
        }
        

        private string GetNextCodigo(SqlConnection cn)
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(ValorCodigo), 0) + 1 FROM PRODUCTO", cn);
            int valorCodigo = Convert.ToInt32(cmd.ExecuteScalar());
            return valorCodigo.ToString("D6"); // Genera el código con 6 dígitos
        }

        // Obtener el siguiente valor de código disponible
        private int GetNextValorCodigo(SqlConnection cn)
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(ValorCodigo), 0) + 1 FROM PRODUCTO", cn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        private string GetDescripcionCategoria(int idCategoria)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Descripcion FROM CATEGORIA WHERE idCategoria = @IdCategoria", cn);
                cmd.Parameters.AddWithValue("@IdCategoria", idCategoria);
                string descripcionRol = (string)cmd.ExecuteScalar();
                return descripcionRol;
            }
        }
    }
}