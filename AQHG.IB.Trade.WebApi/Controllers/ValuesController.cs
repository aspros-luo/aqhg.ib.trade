using AQHG.IB.Trade.ServiceAgent;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.Swagger.Core;
using AQHG.WL.Fund.MessageModels;
using AQHG.WL.Log.MessageModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using RawRabbit;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.WebApi.Controllers
{
    [Route(Program.TradeServiceName + "/" + Program.Version)]
    [HiddenSwaggerApi]
    public class ValuesController : Controller
    {
        private readonly IOptions<ConsulConfig> _consulConfig;
        private readonly ILogger<ValuesController> _logger;
        private readonly ICommodityService _commodityService;
        private readonly Random _random;

        //public ValuesController(IBusClient busClient, IOptions<ConsulConfig> consulConfig,
        //    ILoggerFactory loggerFactory,
        //    ICommodityService commodityService)
        //{
        //    _busClient = busClient;
        //    _consulConfig = consulConfig;
        //    _logger = loggerFactory.CreateLogger<ValuesController>();
        //    _commodityService = commodityService;
        //    _random = new Random();
        //}

        private readonly IHostingEnvironment _env;
        private IHttpContextAccessor _httpContextAccessor;
        private IWorkContext _workContext;
        private readonly IBusClient _busClient;

        public ValuesController(IHostingEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IBusClient busClient,
            IWorkContext workContext)
        {
            _env = env;
            _httpContextAccessor = httpContextAccessor;
            _busClient = busClient;
            _workContext = workContext;
        }

        [Authorize()]
        [Route("trade.page.env.get")]
        [HttpGet]
        public IActionResult GetEnv()
        {
            var values = new StringValues();
            _httpContextAccessor?.HttpContext?.Request.Headers.TryGetValue("X-User-Id", out values);

            return Ok(_env.EnvironmentName);
        }

        [Authorize(Roles = "manager")]
        [Route("trade.page.env2.get")]
        [HttpGet]
        public IActionResult GetEnv2()
        {
            var values = new StringValues();
            _httpContextAccessor?.HttpContext?.Request.Headers.TryGetValue("X-User-Id", out values);

            return Ok(_env.EnvironmentName);
        }

        [Authorize(Roles ="admin")]
        [Route("trade.page.context.get")]
        [HttpGet]
        public IActionResult GetContext()
        {
            var values = new StringValues();
            _httpContextAccessor?.HttpContext?.Request.Headers.TryGetValue("X-User-Id", out values);
            if (!string.IsNullOrWhiteSpace(values))
            {
                return Ok(values[0]);
            }
            return Ok("no find");
        }

        [Route("trade.page.log.test")]
        [HttpGet]
        public async Task<IActionResult> GetLog()
        {
            await _busClient.PublishAsync(new OperationLogModel { EntityId = "123", Memo = "错误日志测试", ErrorMsg = "test error" });
            return Ok();
        }

        [Route("trade.page.log.test2")]
        [HttpPut]
        public async Task<IActionResult> GetLog2([FromBody]long id=0)
        {
            return Ok(id);
        }

        [Route("trade.page.fund.test")]
        [HttpGet]
        public async Task<IActionResult> GetFundTest()
        {
            await _busClient.PublishAsync(new BalanceDeductModel { UserId = 5 });
            return Ok();
        }

        [Authorize(Roles = "distributor,anonymous")]
        [Route("trade.page.oauth.test")]
        [HttpGet]
        public async Task<IActionResult> GetOauthTest()
        {
            return Ok("ok");
        }

        [Route("values")]
        [HttpGet]
        public string[] Get()
        {
            return new string[] { "value1", "value2" };
        }

        [HttpGet]
        [Route("consul_config")]
        public string GetConsulConfig()
        {
            try
            {
                return _consulConfig.Value.Setting.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpGet]
        [Route("consul_service")]
        public async Task<string> GetByConsulService()
        {
            //return await _commodityService.GetValuesTest();
            return "";
        }

        [HttpGet("rabbit_rpc")]
        public async Task<string> GetByRabbitRpc()
        {
            //return await _busClient
            //    .RequestAsync<ValueRequest, ValueResponse>(new ValueRequest { Value = 1 })
            //    .ContinueWith(tResponse =>
            //    {
            //        if (tResponse.Exception != null)
            //        {
            //            //test rethrow.
            //            //throw new Exception("rethrow response exception",tResponse.Exception);
            //            //hadler the exception or send the excepton to default error exchange.
            //            //return result
            //            return tResponse.Exception.ToString();
            //        }
            //        return tResponse.Result.Value;
            //    });
            return null;
        }

        [HttpGet("rabbit_publish")]
        public async Task<List<string>> GetByRabbitPublish()
        {
            //try
            //{
            //    var valueSequence = _busClient.ExecuteSequence(s => s
            //    .PublishAsync<ValuesRequested>(new ValuesRequested
            //    {
            //        NumberOfValues = _random.Next(1, 10)
            //    })
            //    .When<ValueCreationFailed>(
            //        (failed, context) =>
            //        {
            //            _logger.LogWarning("Unable to create Values. Exception: {0}", failed.Exception);
            //            return Task.FromResult(true);
            //        }, it => it.AbortsExecution())
            //    .Complete<ValuesCalculated>()
            //);

            //    return await valueSequence.Task.ContinueWith(tResponse =>
            //    {
            //        if (tResponse.IsFaulted)
            //            throw new Exception("No response recieved. Is the Console App started?");

            //        _logger.LogInformation("Successfully created {valueCount} values", tResponse.Result.Values.Count);
            //        return valueSequence.Aborted
            //            ? new List<string>()
            //            : tResponse.Result.Values;
            //    });
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            return null;
        }

        // POST api/values
        [HttpPost]
        public void Post([FromBody]string value)
        {
        }

        // PUT api/values/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE api/values/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
