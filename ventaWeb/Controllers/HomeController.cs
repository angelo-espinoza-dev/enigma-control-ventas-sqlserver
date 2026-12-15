using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ventaWeb.Models;

namespace ventaWeb.Controllers
{
    public class HomeController : Controller
    {


        public ActionResult Inicio()
        {
            if (Session["Usuario"] != null)
            {
                Usuarios usuario = (Usuarios)Session["Usuario"];
                ViewBag.NombreUsuario = usuario.nomUsu + " " + usuario.apeUsu;
                ViewBag.RolUsuario = usuario.DescripcionRol;
                return View();
            }
            else
            {
                return RedirectToAction("Ingresar", "Login");
            }
        }

        public ActionResult Salir()
        {
            Session["Usuario"] = null;
            return RedirectToAction("Ingresar", "Login");
        }
    }
}
