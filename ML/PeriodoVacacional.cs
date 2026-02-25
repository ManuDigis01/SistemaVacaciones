using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class PeriodoVacacional
    {
        public int IdPeriodoVacacional { get; set; }
        public ML.Empleado empleado { get; set; }
        public string lapso { get; set; }
        public int DiasOtorgados { get; set; }
        public int DiasTomados { get; set; }
        public int DiasRestantes { get; set; }
    }
}
