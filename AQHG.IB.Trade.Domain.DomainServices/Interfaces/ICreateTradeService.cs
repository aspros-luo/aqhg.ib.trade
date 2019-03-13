using AQHG.IB.Trade.Application.DTOs.BuildTrade;
using AQHG.IB.Trade.Application.DTOs.Trade;
using AQHG.Infrastructure.Common.Core;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public interface ICreateTradeService
    {
        Task<SubmitResult> SplitBuildTrade(List<BuildTrade> buildTrades);

        Task<List<Trade.Trade>> CreateTrade(PostCreateTrade createTrade);
    }
}
