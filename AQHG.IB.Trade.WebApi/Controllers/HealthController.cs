using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AQHG.IB.Trade.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using AQHG.IB.Trade.Application.DTOs;
using System.Net.Http;
using AQHG.Infrastructure.Flurl.Http;

namespace AQHG.IB.Trade.WebApi.Controllers
{
    [Route("[controller]")]
    public class HealthController : Controller
    {
        private static readonly IFlurlClient _flurlClient;

        static HealthController()
        {
            _flurlClient = "http://127.0.0.1:9998/health".WithHeader("KeepAlive", "True")
                .WithTimeout(5);
        }

        [HttpGet]
        public async Task<IActionResult> Get(bool useLocalFabio)
        {
            if (!useLocalFabio)
                return Ok("ok");

            HttpResponseMessage message = await _flurlClient.HeadAsync();
            if (message.IsSuccessStatusCode)
            {
                return Ok("ok");
            }
            return BadRequest("fabio error");
        }
    }
}
