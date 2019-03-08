using Microsoft.Extensions.DependencyInjection;
using System;
using Xunit;
using Xunit.Abstractions;
using AQHG.IB.Trade.BootStrapper;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.IoC.Core;

namespace AQHG.IB.Trade.BaseTests
{
    public class BaseTest
    {
        protected IUnitOfWork _unitOfWork;
        protected long buyerId = 1;
        protected long sellerId = 2;

        public BaseTest()
        {
            var connectionString = @"server=10.9.25.67;database=aqhg_wl_trade;user id=root;password=EGm9PFzLbb!DSya.KH;";
            var services = new ServiceCollection();
            services.Configure(connectionString);
            ServiceLocator.Instance = services.BuildServiceProvider();

            _unitOfWork = ServiceLocator.Instance.GetService<IUnitOfWork>();
        }
    }
}
