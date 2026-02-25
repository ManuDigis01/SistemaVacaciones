using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace BL
{
    public class Empleado
    {
        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1() )
                {
                    var registros =  context.EmpleadoGetAll().ToList();
                    if (registros.Count > 0)
                    {
                        result.Objects= new List<object>(); 
                        foreach (var registro in registros)
                        {
                            ML.Empleado empleado = new ML.Empleado();
                            empleado.puesto = new ML.Puesto();
                            empleado.departamento = new ML.Departamento();  

                            empleado.IdEmpleado = registro.IdEmpleado;
                            empleado.Nombre = registro.Nombre;  
                            empleado.ApellidoPaterno = registro.ApellidoPaterno;
                            empleado.ApellidoMaterno = registro.ApellidoMaterno;
                            empleado.FechaIngreso = DateTime.Parse(registro.FechaIngreso.ToString());
                            empleado.Correo = registro.Correo;
                            empleado.puesto.IdPuesto = int.Parse(registro.IdPuesto.ToString());
                            empleado.departamento.IdDepartamento = int.Parse(registro.IdDepartamento.ToString());
                            empleado.Estatus = bool.Parse(registro.Estatus.ToString());
                            empleado.DiasDisponibles = int.Parse(registro.DiasDisponibles.ToString());

                            result.Objects.Add(empleado);
                        }
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontro registros";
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

        public static ML.Result GetById(int idEmpleado)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1())
                {
                    var registro = context.EmpleadoGetById(idEmpleado).SingleOrDefault();
                    if (registro != null )
                    {

                        ML.Empleado empleado = new ML.Empleado();
                        empleado.puesto = new ML.Puesto();
                        empleado.departamento = new ML.Departamento();

                        empleado.IdEmpleado = registro.IdEmpleado;
                        empleado.Nombre = registro.Nombre;
                        empleado.ApellidoPaterno = registro.ApellidoPaterno;
                        empleado.ApellidoMaterno = registro.ApellidoMaterno;
                        empleado.FechaIngreso = DateTime.Parse(registro.FechaIngreso.ToString());
                        empleado.Correo = registro.Correo;
                        empleado.puesto.IdPuesto = int.Parse(registro.IdPuesto.ToString());
                        empleado.departamento.IdDepartamento = int.Parse(registro.IdDepartamento.ToString());
                        empleado.Estatus = bool.Parse(registro.Estatus.ToString());
                        empleado.DiasDisponibles = int.Parse(registro.DiasDisponibles.ToString());

                        result.Object = empleado;   
                    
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

        public static ML.Result Delete(int idEmpleado)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1())
                {
                    var registro = context.EmpleadoDelete(idEmpleado);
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

        public static ML.Result Add(ML.Empleado empleado)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1())
                {
                    var registro = context.EmpleadoAdd(
                        empleado.Nombre,
                        empleado.ApellidoPaterno,
                        empleado.ApellidoMaterno,
                        empleado.FechaIngreso,
                        empleado.Correo,
                        empleado.puesto.IdPuesto,
                        empleado.departamento.IdDepartamento,
                        empleado.Estatus,
                        empleado.DiasDisponibles
                        );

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

        public static ML.Result Update(ML.Empleado empleado)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.SistemaVacacionesEntities1 context = new DL.SistemaVacacionesEntities1())
                {
                    var registro = context.EmpleadoUpdate(
                        empleado.IdEmpleado,
                        empleado.Nombre,
                        empleado.ApellidoPaterno,
                        empleado.ApellidoMaterno,
                        empleado.FechaIngreso,
                        empleado.Correo,
                        empleado.puesto.IdPuesto,
                        empleado.departamento.IdDepartamento,
                        empleado.Estatus,
                        empleado.DiasDisponibles
                        );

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


    }
}
