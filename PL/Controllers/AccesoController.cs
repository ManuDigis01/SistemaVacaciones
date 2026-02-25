using ML;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls.WebParts;

namespace PL.Controllers
{
    public class AccesoController : Controller
    {
        // GET: Acceso
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Registrar(ML.Usuarios usuario)
        {
            if (usuario.Clave == usuario.ConfimracionClave) 
            {
                usuario.Clave = ConvertirSha256(usuario.Clave);
            
            }
            else
            {
                ViewData["Mensaje"] = "Las contraseñas no coinciden";
            }

            var resultado = BL.LoginUser.RegistrarUsuario(usuario, out _);

                if (resultado)
                {
                    return RedirectToAction("Login", "Acceso");
                }
                else
                {
                    return View();
            }
        }

        [HttpPost]
        public ActionResult Login(ML.Usuarios usuario)
        {
           //usuario.Clave = ConvertirSha256(usuario.Clave);

             BL.LoginUser.ValidarUsuario(usuario);


            if (usuario.IdLoginUsuario != 0)
            {

                Session["usuario"] = usuario;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewData["Mensaje"] = "usuario no encontrado";
                return View();
            }


        }


        public static string ConvertirSha256(string texto)
        {
            StringBuilder Sb = new StringBuilder();
            using(SHA256 hash = SHA256Managed.Create()) {
            
            Encoding enc = Encoding.UTF8; 
                byte[] result = hash.ComputeHash(enc.GetBytes(texto));
                foreach(byte b in result)
                {
                    Sb.Append(b.ToString("x2"));
                }

                return Sb.ToString();
                    }
        }
    }
}