using AQHG.Infrastructure.Common.Core;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.Cart;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.Interfaces
{
    public interface ICartService
    {
        Task<SubmitResult> PostCart(long itemId, long skuId, long shopId, int num,decimal price,string itemTittle);

        Task<SubmitResult> DeleteItem(List<long> skuIds);

        Task<SubmitResult> UpdateCartItemNum(long cartId, int num);

        Task<SubmitResult> UpdateCartItemSku(long cartId, long destSkuId, int num);

        Task<CartDTO> GetItemList();

        Task<CartModel> GetCarts();

        Task<SplitCartDTO> GetSpliteCarts();

        Task<int> GetItemCount();
    }
}
