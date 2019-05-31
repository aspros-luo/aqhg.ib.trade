using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.Promotion;
using AQHG.IB.Trade.ServiceAgent.Interfaces;
using AQHG.Infrastructure.Flurl.Http;

namespace AQHG.IB.Trade.ServiceAgent
{
   public class PromotionService: IPromotionService
    {
        private readonly string _serverUrl = "http://127.0.0.1:9999/promotion/v1";
//        private readonly string _serverUrl = "http://119.3.55.95:9070/promotion/v1";
        private static readonly IFlurlClient _flurlClient;

        static PromotionService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task<List<PromotionDTO>> GetPromotions(List<PostPromotionDTO> promotions)
        {
            return await $"{_serverUrl}/promotion.ump.coupon.consume.verify".WithClient(_flurlClient).PostJsonAsync(promotions).ReceiveJson<List<PromotionDTO>>();
        }

        public async Task<bool> ConfirmPromotions(List<ConfirmPromotionDTO> confirmPromotions)
        {
            return await $"{_serverUrl}/promotion.ump.coupon.consume.log".WithClient(_flurlClient).PostJsonAsync(confirmPromotions).ReceiveJson<bool>();
        }

        public async Task<bool> UnlockPromotion(List<UnlockPromotionDTO> unlockPromotions)
        {
            return await $"{_serverUrl}/promotion.ump.coupon.unlock".WithClient(_flurlClient).PostJsonAsync(unlockPromotions).ReceiveJson<bool>();
        }
    }
}
