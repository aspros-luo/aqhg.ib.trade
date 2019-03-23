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
            var connectionString = @"server=119.3.55.95;database=aqhg_ib_trade;user id=ibuybuy;password=ibuybuy_123456;";
            var services = new ServiceCollection();
            services.Configure(connectionString);
            ServiceLocator.Instance = services.BuildServiceProvider();

            _unitOfWork = ServiceLocator.Instance.GetService<IUnitOfWork>();
        }
    }
}
