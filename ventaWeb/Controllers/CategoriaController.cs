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
    public class CategoriaController : Controller
    {
        string cadenasql = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
        // GET: Categoria
        public ActionResult DatosCategoria()
        {
            List<Categoria> cat = new List<Categoria>();
            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM CATEGORIA", cn);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cat.Add(new Categoria()
                    {
                        idCategoria = dr.GetInt32(0),
                        descCat = dr.GetString(1),
                        estado = dr.GetString(2)
                    });
                }
                dr.Close();
            }
            return View(cat);
        }

        [HttpGet]
        public ActionResult Registrar()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Editar(int? idcat)
        {
            if (idcat == null)
                return RedirectToAction("DatosCategoria", "Categoria");

            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM CATEGORIA WHERE idCategoria = @IdCategoria", cn);
                cmd.Parameters.AddWithValue("@IdCategoria", idcat);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Categoria prov = new Categoria()
                    {
                        idCategoria = dr.GetInt32(0),
                        descCat = dr.GetString(1),
                        estado = dr.GetString(2)
                    };

                    return View(prov);
                }

                dr.Close();
            }

            return RedirectToAction("DatosCategoria", "Categoria");
        }

        [HttpGet]
        public ActionResult Eliminar(int? idcat)
        {
            if (idcat == null)
                return RedirectToAction("DatosCategoria", "Categoria");

            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM CATEGORIA WHERE idCategoria = @IdCategoria", cn);
                cmd.Parameters.AddWithValue("@IdCategoria", idcat);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Categoria prov = new Categoria()
                    {
                        idCategoria = dr.GetInt32(0),
                        descCat = dr.GetString(1),
                        estado = dr.GetString(2)
                    };

                    return View(prov);
                }

                dr.Close();
            }

            return RedirectToAction("DatosCategoria", "Categoria");
        }

        [HttpGet]
        public ActionResult Buscar(string filtro)
        {
            List<Categoria> cat = new List<Categoria>();

            if (string.IsNullOrEmpty(filtro))
            {
                // Si no se proporciona ningún filtro de búsqueda, redirige a la acción Index existente
                return RedirectToAction("DatosCategoria");
            }

            using (var cn = new SqlConnection(cadenasql))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM CATEGORIA WHERE Descripcion LIKE @Filtro", cn);
                cmd.Parameters.AddWithValue("@Filtro", "%" + filtro + "%");
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cat.Add(new Categoria()
                    {
                        idCategoria = dr.GetInt32(0),
                        descCat = dr.GetString(1),
                        estado = dr.GetString(2)
                    });
                }
                dr.Close();
            }

            // Devuelve la vista con las categorías filtradas
            return View("DatosCategoria", cat);
        }


        [HttpPost]
        public ActionResult RegistrarCategoria(Categoria regCategoria)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarCategoria", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Descripcion", regCategoria.descCat);
                cmd.Parameters.AddWithValue("@Estado",regCategoria.estado);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosCategoria", "Categoria");
        }


        public ActionResult GuardarCategoria(Categoria categoria)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_ModificarCategoria", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdCategoria", categoria.idCategoria);
                cmd.Parameters.AddWithValue("@Descripcion", categoria.descCat);
                cmd.Parameters.AddWithValue("@Estado", categoria.estado);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosCategoria", "Categoria");
        }


        public ActionResult EliminarCategoria(int idCategoria)
        {
            using (var cn = new SqlConnection(cadenasql))
            {
                SqlCommand cmd = new SqlCommand("usp_EliminarCategoria", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdCategoria", idCategoria);

                SqlParameter resultadoParam = new SqlParameter("@Resultado", SqlDbType.Bit);
                resultadoParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultadoParam);

                cn.Open();
                cmd.ExecuteNonQuery();

                bool resultado = Convert.ToBoolean(resultadoParam.Value);
            }

            return RedirectToAction("DatosCategoria", "Categoria");
        }
    }

  }