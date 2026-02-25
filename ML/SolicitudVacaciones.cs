using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class SolicitudVacaciones
    {
        public int IdSolicitud {  get; set; }
        public ML.Empleado empleado { get; set; }
        public string FechaSolicitud { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin {  get; set; }
        public int TotalDias { get; set; }
        public string Comentarios { get; set; }
        public ML.EstatusSolicitud  estatusSolicitud { get; set; }    
    }
}
