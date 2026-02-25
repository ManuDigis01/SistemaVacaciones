using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public  class Empleado
    {
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; }  
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public DateTime FechaIngreso { get; set; }    
        public string Correo {  get; set; }
        public ML.Puesto puesto { get; set; }
        public ML.Departamento departamento { get; set; }
        public bool Estatus {  get; set; }
        public int DiasDisponibles { get; set; }
        public List<object> Empleados { get; set; }
    }
}
