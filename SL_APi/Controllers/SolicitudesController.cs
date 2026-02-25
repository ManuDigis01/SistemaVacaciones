using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SL_APi.Controllers
{
    [RoutePrefix("api/Solicitudes")]
    public class SolicitudesController : ApiController
    {
        [HttpGet]
        [Route("GetAll")]
        public IHttpActionResult GetAll()
        {
            ML.Result result = BL.Solicitudes.GetAll();

            if (result.Correct)
            {
                return Ok (result);
            }
            else
            {
                return Content(HttpStatusCode.BadRequest, result);
            }
        }

        [HttpDelete]
        [Route("Delete/{IdSolicitud}")]
        public IHttpActionResult Delete(int IdSolicitud) {
        
            ML.Result result = BL.Solicitudes.Delete(IdSolicitud);
            if(result.Correct)
            {
                return Ok (result);
            }
            else
            {
                return Content(HttpStatusCode.BadRequest, result);
            }
        }
        [HttpPut]
        [Route("Update/{idEstatus}")]
        public IHttpActionResult Update([FromBody] int IdSolicitud, int idEstatus)
        {
            ML.Result result = BL.Solicitudes.Update(IdSolicitud, idEstatus);
            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return Content(HttpStatusCode.BadRequest, result);
            }
        }

        [HttpPost]
        [Route("Add")]
        public IHttpActionResult Add([FromBody] ML.SolicitudVacaciones solicitudVacaciones)
        {
            ML.Result result = BL.Solicitudes.Add(solicitudVacaciones);
            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return Content(HttpStatusCode.BadRequest, result);
            }
        }

    }
}
