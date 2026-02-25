using DL;
using ML;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class LoginUser
    {
        public static bool RegistrarUsuario(ML.Usuarios usuario, out string mensaje)
        {
            bool registrado = false;
            mensaje = "";

            using (SistemaVacacionesEntities1 context = new SistemaVacacionesEntities1())
            {
                ObjectParameter registradoParam = new ObjectParameter("Registrado", typeof(bool));
                ObjectParameter mensajeParam = new ObjectParameter("Mensaje", typeof(string));

                context.LoginUsuarioVacaciones(
                    usuario.Correo,
                    usuario.Clave,
                    registradoParam,
                    mensajeParam
                );

                registrado = Convert.ToBoolean(registradoParam.Value);
                mensaje = mensajeParam.Value.ToString();
            }

            return registrado;
        }
        public static int ValidarUsuario(ML.Usuarios usuario)
        {
          

            using (SistemaVacacionesEntities1 context = new SistemaVacacionesEntities1())
            {
                var resultado = context.ValidacionUsuario(
                    usuario.Correo,
                    usuario.Clave
                ).FirstOrDefault();


                if (resultado != null)
                {
                    usuario.IdLoginUsuario = int.Parse(resultado.ToString());
                }
            }

           return usuario.IdLoginUsuario;
        }
    }
}
