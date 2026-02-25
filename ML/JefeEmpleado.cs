using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class JefeEmpleado
    {
        public int IdEmpleado { get; set; }
        public ML.Empleado Empleado { get; set; }
        public ML.Jefe Jefe { get; set; }

    }
}
