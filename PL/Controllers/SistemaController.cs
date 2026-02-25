using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;

namespace PL.Controllers
{
    public class SistemaController : Controller
    {
        //-------------------------Empleados-------------------------------

        [HttpGet]
        public ActionResult GetAll()
        {
            ML.Empleado empleado = new ML.Empleado();
            var registros = GetAllAPI();

            if (registros.Correct)
            {
                empleado.Empleados = registros.Objects;
            }
            else
            {
                empleado.Empleados = new List<object>();
            }
            return View(empleado);
        }

        [HttpGet]
        public ActionResult Form(int? idEmpleado)
        {

            ML.Empleado empleado = new ML.Empleado();
            empleado.puesto = new ML.Puesto();
            empleado.departamento = new ML.Departamento();

            ML.Result resultPuesto = BL.Puesto.GetAll();
            empleado.puesto.Puestos = resultPuesto.Objects;
            ML.Result resultDepartamento = BL.Departamento.GetAll();
            empleado.departamento.Departamentos = resultDepartamento.Objects;

            if (idEmpleado == null)
            {

            }
            else
            {

                //ML.Result respuesta = BL.Usuario.GetById(IdUser.Value);
                //ML.Result respuesta = BL.Usuario.GetByIdSoap(IdUser.Value);
                ML.Result respuesta = BL.Empleado.GetById(idEmpleado.Value);
                if (respuesta.Correct)
                {
                    empleado = (ML.Empleado)respuesta.Object;






                }
                else
                {

                }
                empleado.puesto.Puestos = resultPuesto.Objects;
                empleado.departamento.Departamentos = resultDepartamento.Objects;

            }
            return View(empleado);

        }

        [HttpPost]
        public ActionResult Form(ML.Empleado empleado)
        {
            if (ModelState.IsValid)
            {

                if (empleado.IdEmpleado > 0)
                {


                    ML.Result respuesta = BL.Empleado.Update(empleado);

                    if (respuesta.Correct)
                    {
                        ViewBag.Message = "Se Actualizo Correctamente";
                    }
                    else
                    {
                        ViewBag.Message = "No se Actualizo - " + respuesta.ErrorMessage;
                    }


                }
                else
                {


                    ML.Result repuestaAdd = BL.Empleado.Add(empleado);


                    if (repuestaAdd.Correct)
                    {


                        ViewBag.Message = "El Ususario se Agrego Correctamente";



                    }
                    else
                    {
                        ViewBag.Message = "No se Agrego - " + repuestaAdd.ErrorMessage;

                    }

                }
            }
            else
            {
                empleado.puesto = new ML.Puesto();
                empleado.departamento = new ML.Departamento();

                ML.Result resultPuesto = BL.Puesto.GetAll();
                empleado.puesto.Puestos = resultPuesto.Objects;
                ML.Result resultDepartamento = BL.Departamento.GetAll();
                empleado.departamento.Departamentos = resultDepartamento.Objects;

            }

            return PartialView("_Model");


        }
        [HttpGet]
        public ActionResult Delete(int idEmpleado)
        {

            ML.Result respuesta = BL.Empleado.Delete(idEmpleado);
            if (respuesta.Correct)
            {
                ViewBag.Message = "Se Elimino Correctamente";

            }
            else
            {
                ViewBag.Message = "Ocurrió un error - " + respuesta.ErrorMessage;

            }
            return PartialView("_Model");

            //return RedirectToAction("GetAll");

        }


        //-------------------------Solicitud-------------------------------

        [HttpGet]
        public ActionResult Solicitud()
        {

            ML.SolicitudVacaciones solicitud = new ML.SolicitudVacaciones();
            solicitud.empleado = new ML.Empleado();

            ML.Result result = GetAllAPI();
            solicitud.empleado.Empleados = result.Objects;

            return View(solicitud);


        }

        [HttpPost]
        public ActionResult Solicitud(ML.SolicitudVacaciones solicitud)
        {
            if (ModelState.IsValid)
            {

                if (solicitud.IdSolicitud > 0)
                {





                }
                else
                {


                    ML.Result repuestaAdd = BL.Solicitudes.Add(solicitud);


                    if (repuestaAdd.Correct)
                    {


                        ViewBag.Message = "La solicituda creada correctamente :D ";



                    }
                    else
                    {
                        ViewBag.Message = "No se creo - " + repuestaAdd.ErrorMessage;

                    }

                }
            }
            else
            {

                solicitud.empleado = new ML.Empleado();

                ML.Result result = GetAllAPI();
                solicitud.empleado.Empleados = result.Objects;

            }

            return PartialView("_Model");


        }

        [HttpPost]
        public ActionResult ActualizarEstatus(int IdSolicitud, int idEstatus)
        {
            // Lógica para actualizar el estatus en la base de datos
            ML.Result result = BL.Solicitudes.Update(IdSolicitud, idEstatus);
            if (result.Correct)
            {
                ViewBag.Message = "Realizo una accion";
            }
            else
            {
                ViewBag.Message = "No se Actualizo - " + result.ErrorMessage;
            }

            return PartialView("_ModelEstatus");
        }

        [HttpGet]
        public ActionResult DeleteSolicitud(int IdSolicitud)
        {

            ML.Result respuesta = BL.Solicitudes.Delete(IdSolicitud);
            if (respuesta.Correct)
            {
                ViewBag.Message = "Se Elimino Correctamente";

            }
            else
            {
                ViewBag.Message = "Ocurrió un error - " + respuesta.ErrorMessage;

            }
            return PartialView("_Model");

            //return RedirectToAction("GetAll");

        }


        //--------------------------Lista de Solicitud------------------------
        [HttpGet]
        public ActionResult GetAllLista()
        {
            ML.HistorialAprobaciones historial = new ML.HistorialAprobaciones();
            historial.solicitud = new ML.SolicitudVacaciones();
            historial.solicitud.estatusSolicitud = new ML.EstatusSolicitud();
            historial.solicitud.empleado = new ML.Empleado();

            var registros = BL.Solicitudes.GetAll();


            if (registros.Correct)
            {

                historial.Historiales = registros.Objects;

            }
            else
            {
                historial.Historiales = new List<object>();
            }


            return View(historial);

        }

        [HttpPost]
        public ActionResult ActualizarAccion(ML.HistorialAprobaciones accion)
        {
            ML.Result result = BL.Historial.Add(accion);

            if (result.Correct)
            {
                ViewBag.Message = "Acccion Realizada";

            }
            else
            {
                ViewBag.Message = "Ocurrió un error - " + result.ErrorMessage;

            }
            return PartialView("_Model");
        }





        //Empleados----------------
        [NonAction]
        public static ML.Result GetAllAPI()
        {
            ML.Result result = new ML.Result();
            result.Objects = new List<Object>();
            //var url = ConfigurationManager.AppSettings["ClienteUrl"];
            try
            {
                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri("http://localhost:58228/api/Empleado/");

                    var responseTask = client.GetAsync("GetAll");
                    responseTask.Wait();

                    var resultServicio = responseTask.Result;
                    if (resultServicio.IsSuccessStatusCode)
                    {
                        var readTask = resultServicio.Content.ReadAsAsync<ML.Result>();
                        readTask.Wait();

                        ML.Result resultAPI = readTask.Result;
                        if (resultAPI.Correct && resultAPI.Objects != null)
                        {
                            foreach (var resulItem in resultAPI.Objects)
                            {
                                ML.Empleado resultItemList = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Empleado>(resulItem.ToString());
                                result.Objects.Add(resultItemList);
                            }
                            result.Correct = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                result.Correct = false;
                result.ErrorMessage = ex.Message;

            }
            return result;
        }
        [NonAction]
        public static ML.Result AddRest(ML.Empleado empleado)
        {
            ML.Result ret = new ML.Result();
            try
            {

                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri("http://localhost:58228/api/Empleado/");
                    var postTask = client.PostAsJsonAsync<ML.Empleado>("Add", empleado);
                    postTask.Wait();

                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        ret.Correct = true;
                    }
                }

            }
            catch (Exception ex)
            {

                ret.Correct = false;
                ret.ErrorMessage = ex.Message;

            }

            return ret;


        }
        [NonAction]
        public static ML.Result GetByIdWebAPI(int IdEmpleado)
        {
            ML.Result result = new ML.Result();
            try
            {

                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:58228/api/Empleado/");
                    var responseTask = client.GetAsync("GetById/" + IdEmpleado);
                    responseTask.Wait();
                    var resultAPI = responseTask.Result;
                    if (resultAPI.IsSuccessStatusCode)
                    {
                        var readTask = resultAPI.Content.ReadAsAsync<ML.Result>();
                        readTask.Wait();
                        ML.Empleado resultItemList = new ML.Empleado();
                        resultItemList = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Empleado>(readTask.Result.Object.ToString());
                        result.Object = resultItemList;

                        result.Correct = true;
                    }


                }
            }

            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;

            }

            return result;

        }
        [NonAction]
        public static ML.Result UpdateRest(ML.Empleado empleado)
        {
            ML.Result ret = new ML.Result();
            try
            {

                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:58228/api/Empleado/");
                    var postTask = client.PutAsJsonAsync<ML.Empleado>("Update", empleado);
                    postTask.Wait();

                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        ret.Correct = true;
                    }
                }

            }
            catch (Exception ex)
            {

                ret.Correct = false;
                ret.ErrorMessage = ex.Message;

            }

            return ret;


        }
        [NonAction]
        public static ML.Result DeleteRest(int IdEmpleado)
        {
            ML.Result result = new ML.Result();

            try
            {


                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:58228/api/Empleado/");
                    var postTask = client.DeleteAsync("Delete/" + IdEmpleado);
                    postTask.Wait();

                    var resul = postTask.Result;
                    if (resul.IsSuccessStatusCode)
                    {
                        result.Correct = true;
                    }

                }
            }
            catch (Exception ex)
            {

                result.Correct = false;
                result.ErrorMessage = ex.Message;

            }
            return result;
        }


        //solicitudes----------------
        [NonAction]
        public static ML.Result GetAllSolicitud()
        {
            ML.Result result = new ML.Result();
            result.Objects = new List<Object>();
            //var url = ConfigurationManager.AppSettings["ClienteUrl"];
            try
            {
                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri("http://localhost:58228/api/Solicitudes/");

                    var responseTask = client.GetAsync("GetAll");
                    responseTask.Wait();

                    var resultServicio = responseTask.Result;
                    if (resultServicio.IsSuccessStatusCode)
                    {
                        var readTask = resultServicio.Content.ReadAsAsync<ML.Result>();
                        readTask.Wait();

                        ML.Result resultAPI = readTask.Result;
                        if (resultAPI.Correct && resultAPI.Objects != null)
                        {
                            foreach (var resulItem in resultAPI.Objects)
                            {
                                ML.HistorialAprobaciones resultItemList = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.HistorialAprobaciones>(resulItem.ToString());
                                result.Objects.Add(resultItemList);
                            }
                            result.Correct = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                result.Correct = false;
                result.ErrorMessage = ex.Message;

            }
            return result;
        }
        [NonAction]
        public static ML.Result AddSolicitud(ML.SolicitudVacaciones solicitud)
        {
            ML.Result ret = new ML.Result();
            try
            {

                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri("http://localhost:58228/api/Solicitudes/");
                    var postTask = client.PostAsJsonAsync<ML.SolicitudVacaciones>("Add", solicitud);
                    postTask.Wait();

                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        ret.Correct = true;
                    }
                }

            }
            catch (Exception ex)
            {

                ret.Correct = false;
                ret.ErrorMessage = ex.Message;

            }

            return ret;


        }
        [NonAction]
        public static ML.Result UpdateSolicitud(ML.SolicitudVacaciones solicitud)
        {
            ML.Result ret = new ML.Result();
            try
            {

                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:58228/api/Solicitudes/");
                    var posttask = client.PutAsJsonAsync<ML.SolicitudVacaciones>("update", solicitud);
                    posttask.Wait();

                    var result = posttask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        ret.Correct = true;
                    }
                }

            }
            catch (Exception ex)
            {

                ret.Correct = false;
                ret.ErrorMessage = ex.Message;

            }

            return ret;


        }

        [NonAction]
        public static ML.Result DeleteSolicitudAPi(int IdSolicitud)
        {
            ML.Result result = new ML.Result();

            try
            {


                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:58228/api/empleado/");
                    var posttask = client.DeleteAsync("delete/" + IdSolicitud);
                    posttask.Wait();

                    var resul = posttask.Result;
                    if (resul.IsSuccessStatusCode)
                    {
                        result.Correct = true;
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


        //Departamento y puesto----------------
        [NonAction]
        public static ML.Result GetAllDepartamento()
        {
            ML.Result result = new ML.Result();
            result.Objects = new List<Object>();
            //var url = ConfigurationManager.AppSettings["ClienteUrl"];
            try
            {
                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri("http://localhost:58228/api/Departamento/");

                    var responseTask = client.GetAsync("GetAll");
                    responseTask.Wait();

                    var resultServicio = responseTask.Result;
                    if (resultServicio.IsSuccessStatusCode)
                    {
                        var readTask = resultServicio.Content.ReadAsAsync<ML.Result>();
                        readTask.Wait();

                        ML.Result resultAPI = readTask.Result;
                        if (resultAPI.Correct && resultAPI.Objects != null)
                        {
                            foreach (var resulItem in resultAPI.Objects)
                            {
                                ML.Departamento resultItemList = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Departamento>(resulItem.ToString());
                                result.Objects.Add(resultItemList);
                            }
                            result.Correct = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                result.Correct = false;
                result.ErrorMessage = ex.Message;

            }
            return result;
        }
        [NonAction]
        public static ML.Result GetAllPuesto()
        {
            ML.Result result = new ML.Result();
            result.Objects = new List<Object>();
            //var url = ConfigurationManager.AppSettings["ClienteUrl"];
            try
            {
                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri("http://localhost:58228/api/Departamento/");

                    var responseTask = client.GetAsync("GetAllPuesto");
                    responseTask.Wait();

                    var resultServicio = responseTask.Result;
                    if (resultServicio.IsSuccessStatusCode)
                    {
                        var readTask = resultServicio.Content.ReadAsAsync<ML.Result>();
                        readTask.Wait();

                        ML.Result resultAPI = readTask.Result;
                        if (resultAPI.Correct && resultAPI.Objects != null)
                        {
                            foreach (var resulItem in resultAPI.Objects)
                            {
                                ML.Puesto resultItemList = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Puesto>(resulItem.ToString());
                                result.Objects.Add(resultItemList);
                            }
                            result.Correct = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                result.Correct = false;
                result.ErrorMessage = ex.Message;

            }
            return result;
        }


        //hidtorial----------------
        [NonAction]
        public static ML.Result AddHistorial(ML.SolicitudVacaciones solicitud)
        {
            ML.Result ret = new ML.Result();
            try
            {

                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri("http://localhost:58228/api/Solicitudes/");
                    var postTask = client.PostAsJsonAsync<ML.SolicitudVacaciones>("Add", solicitud);
                    postTask.Wait();

                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        ret.Correct = true;
                    }
                }

            }
            catch (Exception ex)
            {

                ret.Correct = false;
                ret.ErrorMessage = ex.Message;

            }

            return ret;


        }

    }
}