using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Routing;

namespace SL_APi.Controllers
{
    [RoutePrefix("api/Historial")]
    public class HistorialController : ApiController
    {
        [HttpPost]
        [Route("Add")]
        public IHttpActionResult Add([FromBody]ML.HistorialAprobaciones historialAprobaciones)
        {
            ML.Result result = BL.Historial.Add(historialAprobaciones);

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
