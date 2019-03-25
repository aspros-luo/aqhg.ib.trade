using AQHG.IB.Trade.Application.DTOs;
using AQHG.Infrastructure.Common.Core;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.Interfaces
{
    public interface ICartService
    {
        Task<SubmitResult> AddCart(long itemId, long skuId, int num, decimal price, string itemTittle,long shopId= 0);

        Task<SubmitResult> RemoveCart(List<long> cartIds);

        Task<SubmitResult> UpdateCartItemNum(long cartId, int num);

        Task<SubmitResult> UpdateCartItemSku(long cartId, long destSkuId, int num);

        Task<CartDTO> GetItemList();

        Task<int> GetItemCount();
    }
}
