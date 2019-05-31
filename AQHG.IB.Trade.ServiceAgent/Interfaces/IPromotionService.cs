using AQHG.IB.Trade.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQHG.IB.Trade.Application.DTOs.Promotion;

namespace AQHG.IB.Trade.ServiceAgent.Interfaces
{
    public interface IPromotionService
    {
        Task<List<PromotionDTO>> GetPromotions(List<PostPromotionDTO> promotions);

        Task<bool> ConfirmPromotions(List<ConfirmPromotionDTO> confirmPromotions);

        Task<bool> UnlockPromotion(List<UnlockPromotionDTO> unlockPromotions);
    }
}
