using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.BaseTests;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.Infrastructure.IoC.Core;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.IB.ValueObjects;
using Xunit;

namespace AQHG.IB.Trade.Repository.Tests
{
    public class CartRepositoryTest : BaseTest
    {
        private ICartRepository _cartRepository;
        private ICommodityService _commodityService;

        public CartRepositoryTest()
        {
            _cartRepository = ServiceLocator.Instance.GetService<ICartRepository>();
            _commodityService = ServiceLocator.Instance.GetService<ICommodityService>();
        }
    }
}
