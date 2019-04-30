using AQHG.Infrastructure.Configuration;
using AQHG.Infrastructure.Consul;
using AQHG.Infrastructure.ServiceDiscovery;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Net;

namespace AQHG.IB.Trade.WebApi
{
    public class Program
    {
        public const string TradeServiceName = "trade";
        public const string RefundServiceName = "refund";
        public const string Version = "v1";
        public static readonly IConfigurationRegistry ConfigurationRegistry = new ConfigurationRegistry();
        public static IServiceRegistry ServiceRegistry;

        public static void Main(string[] args)
        {
            ServiceRegister(TradeServiceName);
            ServiceRegister(RefundServiceName);
//            InitConfiguration();

            var host = new WebHostBuilder()
                .UseKestrel()
                .UseContentRoot(Directory.GetCurrentDirectory())
                .ConfigureServices(services =>
                {
                    services.AddSingleton<IServiceRegistry>(Program.ServiceRegistry);
                    services.AddSingleton<IConfigurationRegistry>(Program.ConfigurationRegistry);
                })
                .UseUrls($"http://*:{ServiceRegistry.ServicePort}")
                //.UseUrls($"http://*:8088")
                .UseIISIntegration()
                .UseStartup<Startup>()
                .UseApplicationInsights()
                .Build();
            host.Run();
        }

        /// <summary>
        /// config setp 1
        /// </summary>
        public static void InitConfiguration()
        {
//            IConfigurationRegistry configurationRegistry = Program.ConfigurationRegistry;
//            ConsulConfig consulConfig = new ConsulConfig()
//            {
//                Setting = "consul"
//            };
//
//            configurationRegistry.SetKeyJsonAsync($"{TradeServiceName}/ConsulConfig", consulConfig).Wait();
//            configurationRegistry.AddUpdatingPathAsync($"{Program.TradeServiceName}").Wait();

            ConfigurationRegistry.AddUpdatingPathAsync("user").Wait();
        }

        /// <summary>
        /// service registry setp 1
        /// </summary>
        /// <exception cref="Exception"></exception>
        public static void ServiceRegister(string serviceName)
        {
            string ipAddress = ServiceRegistryExtensions.GetLocalIPAddress();
            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                throw new Exception("can't get server ip address.");
            }

            Program.ServiceRegistry = new ServiceRegistry(new ConsulClient(cfg => cfg.Address = new Uri("http://localhost:18500")), ConsulNameResolution.HttpApi, IPAddress.Parse(ipAddress), 24532);
            Program.ServiceRegistry.AddHttpHealthCheck("health", 10)
                .AddApiUrl(serviceName)
                .WithDeregisterIfCriticalAfterMinutes(30)
                .RegisterServiceAsync(serviceName)
                .Wait();
        }
    }
}
