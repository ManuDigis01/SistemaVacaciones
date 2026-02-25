using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public  class DetalleSolicitudVacaciones
    {
        public int IdDetalle {  get; set; }
        public ML.SolicitudVacaciones solicitud {  get; set; }
        public string Fecha { get; set; }   
    }
}
