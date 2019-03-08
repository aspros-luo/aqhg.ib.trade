using AQHG.Infrastructure.Common.Core;
using AQHG.WL.Kaola.CreateTrade.MessageModels;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.BuildTrade;
using AQHG.IB.Trade.Application.DTOs.Trade;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public interface ICreateTradeService
    {
        Task<List<Trade.Trade>> Create(PostTradeDTO tradeDTO);

        Task Created(Trade.Trade trade);

        Task<List<StorageDTO>> SplitTrades(List<PostItemTradeWithSplitDTO> itemDTOs, int supplierId = 0);

//        Task<List<Trade>> CreateWithKaola(CreateTradeModel tradeDTO);

        Task<SubmitResult> SplitBuildTrade(List<BuildTrade> buildTrades);

        Task<List<Trade.Trade>> CreateTrade(PostCreateTrade createTrade);

    }
}
