using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using AQHG.Infrastructure.ServiceDiscovery;
using AQHG.Infrastructure.Configuration;
using AQHG.Infrastructure.Consul;

namespace AQHG.IB.Trade.Hangfire.WebApi
{
    public class Program
    {
        public const string ServiceName = "trade_hangfire";
        public const string Version = "v1";
        public static readonly IConfigurationRegistry ConfigurationRegistry = new ConfigurationRegistry(new ConsulClient(cfg => cfg.Address = new Uri("http://localhost:18500")));
        public static IServiceRegistry ServiceRegistry;

        public static void Main(string[] args)
        {
            ServiceRegister();

            var host = new WebHostBuilder()
                .UseKestrel()
                .UseContentRoot(Directory.GetCurrentDirectory())
                .ConfigureServices(services =>
                {
                    services.AddSingleton<IServiceRegistry>(Program.ServiceRegistry);
                    services.AddSingleton<IConfigurationRegistry>(Program.ConfigurationRegistry);
                })
                .UseUrls($"http://*:{ServiceRegistry.ServicePort}")
                //.UseUrls($"http://*:8089")
                .UseIISIntegration()
                .UseStartup<Startup>()
                .UseApplicationInsights()
                .Build();

            host.Run();
        }

        /// <summary>
        /// service registry setp 1
        /// </summary>
        /// <exception cref="Exception"></exception>
        public static void ServiceRegister()
        {
            string ipAddress = ServiceRegistryExtensions.GetLocalIPAddress();
            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                throw new Exception("can't get server ip address.");
            }

            Program.ServiceRegistry = new ServiceRegistry(new ConsulClient(cfg => cfg.Address = new Uri("http://localhost:18500")), ConsulNameResolution.EbayFabio, IPAddress.Parse(ipAddress));
            Program.ServiceRegistry.AddHttpHealthCheck("health", 30)
                .AddApiUrl(ServiceName)
                .WithDeregisterIfCriticalAfterMinutes(30)
                .RegisterServiceAsync(ServiceName)
                .Wait();
        }
    }
}
