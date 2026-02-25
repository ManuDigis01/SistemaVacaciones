using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class EmpleadoAccion
    {
        public int IdEmpleadoAccion { get; set; }
        public string NombreAccion { get; set; }
     
        public string Comentario {  get; set; }

        public List<object> Acciones { get; set; }
        
    }
}
