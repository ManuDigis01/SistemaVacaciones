using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public  class Solicitudes
    {
        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1())
                {
                    var registros = context.GetAllSolicitudes().ToList();
                    if (registros.Count > 0)
                    {
                        result.Objects = new List<object>();
                        foreach (var registro in registros)
                        {
                            ML.HistorialAprobaciones historial = new ML.HistorialAprobaciones();
                            historial.solicitud = new ML.SolicitudVacaciones();
                            historial.EmpleadoAccion = new ML.EmpleadoAccion();
                            historial.solicitud.estatusSolicitud = new ML.EstatusSolicitud();
                            historial.solicitud.empleado = new ML.Empleado();

                            historial.solicitud.IdSolicitud = registro.IdSolicitud;
                            historial.solicitud.empleado.Nombre = registro.Nombre;
                            historial.solicitud.empleado.ApellidoPaterno = registro.ApellidoPaterno;
                            historial.solicitud.FechaSolicitud = registro.FechaSolicitud.ToString();
                            historial.solicitud.FechaInicio = registro.FechaInicio.ToString();
                            historial.solicitud.FechaFin = registro.FechaFin.ToString();
                            historial.solicitud.Comentarios = registro.Comentarios;
                            historial.solicitud.estatusSolicitud.NombreEstatus = registro.NombreEstatus;
                            if (registro.IdEmpleadoAccion > 0)
                            {
                                historial.EmpleadoAccion.IdEmpleadoAccion = int.Parse(registro.IdEmpleadoAccion.ToString());
                                historial.EmpleadoAccion.NombreAccion = registro.NombreAccion; // si lo necesitas


                            }







                            result.Objects.Add(historial);
                        }
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontro registros";
                    }

                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;

        }

        public static ML.Result Add(ML.SolicitudVacaciones solicitud)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1())
                {
                    var registro = context.SolicitudesAdd(
                        solicitud.empleado.IdEmpleado,
                        DateTime.Parse(solicitud.FechaSolicitud),
                        DateTime.Parse(solicitud.FechaInicio),
                        DateTime.Parse(solicitud.FechaFin),
                        solicitud.Comentarios);
                    if (registro > 0)
                    {
                  
                        
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontro registros";
                    }

                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;

        }
        public static ML.Result Update(int IdSolicitud, int idEstatus )
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1())
                {
                    var registro = context.UpdateEstatus(IdSolicitud, idEstatus);
                    if (registro > 0)
                    {


                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontro registros";
                    }

                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;

        }

        public static ML.Result Delete (int IdSolicitud)
        { ML.Result result = new ML.Result();
            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1())
                {
                    var registro = context.SolicitudesDelete(IdSolicitud);
                    if (registro > 0)
                    {

                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "no se elimino";
                    }
                }

            }catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;
        }
    }
}
