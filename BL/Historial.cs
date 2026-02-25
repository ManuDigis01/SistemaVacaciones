using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public  class Historial
    {
        public static ML.Result Add (ML.HistorialAprobaciones historial ) { 
        ML.Result result = new ML.Result ();
            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1())
                {
                    var registros = context.AccionAdd(historial.solicitud.IdSolicitud, historial.EmpleadoAccion.IdEmpleadoAccion);
                    if(registros > 0 
                        )
                    {
                        result.Correct = true;

                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "no se agrego";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex=ex;   

            }
            return result;
        }
    }
}
