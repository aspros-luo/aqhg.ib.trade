using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using AQHG.Infrastructure.Flurl.Http;
using Newtonsoft.Json;
using Swashbuckle.AspNetCore.Swagger;

namespace AQHG.IB.Trade.WebApi.Controllers
{
    [Route(Program.TradeServiceName + "/" + Program.Version)]
    public class SwaggerController : Controller
    {
        private ISwaggerProvider _swaggerProvider;

        public SwaggerController(ISwaggerProvider swaggerProvider)
        {
            _swaggerProvider = swaggerProvider;
        }

        [HttpGet("trade.inside.swagger.get")]
        public IActionResult GetJson()
        {
            var settings = new Newtonsoft.Json.JsonSerializerSettings()
            {
                NullValueHandling = NullValueHandling.Ignore
            };

            var response = _swaggerProvider.GetSwagger("v1");
            return Json(response, settings);
        }
    }
}
