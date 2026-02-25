using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public  class Usuarios
    {
        public int IdLoginUsuario { get; set; }
        public string Correo {  get; set; }
        public string  Clave { get; set; }

        public string ConfimracionClave { get; set; }   
    }
}
