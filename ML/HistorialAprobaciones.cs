using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class HistorialAprobaciones
    {
        public int IdHistorial { get; set; }
        public ML.SolicitudVacaciones solicitud { get; set; }
        public ML.EmpleadoAccion EmpleadoAccion { get; set; }
        public string FechaAccion { get; set; }
        public List<object> Historiales { get; set; }
    }
}
