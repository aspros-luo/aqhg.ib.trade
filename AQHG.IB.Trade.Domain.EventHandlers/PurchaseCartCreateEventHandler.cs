using AQHG.IB.Trade.Domain.Events;
using AQHG.IB.Trade.Domain.Purchase;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.IoC.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.EventHandlers
{
    public class PurchaseCartCreateEventHandler:IEventHandler<PurchaseCartCreateEvent>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly bool _isCommit;
        private readonly IPurchaseCartRepository _purchaseCartRepository;
        public PurchaseCartCreateEventHandler(IHttpContextAccessor httpContextAccessor, IPurchaseCartRepository purchaseCartRepository)
        {
            _purchaseCartRepository = purchaseCartRepository;
            if (httpContextAccessor.HttpContext == null)
            {
                _unitOfWork = ServiceLocator.Instance.GetService<IUnitOfWork>();
                _isCommit = true;
            }
            else
            {
                _unitOfWork = httpContextAccessor.HttpContext.RequestServices.GetService<IUnitOfWork>();
                _isCommit = false;
            }
        }
        public async Task Handle(PurchaseCartCreateEvent @event)
        {
            var sellerPurchaseCarts =
                await _purchaseCartRepository.GetBySellerAndSkuId(@event.SellerId, @event.SkuId).FirstOrDefaultAsync();
            if (sellerPurchaseCarts != null)
            {
                sellerPurchaseCarts.AddOrUpdateNum(@event.Num);
                await _unitOfWork.RegisterDirty(sellerPurchaseCarts);
            }
            else
            {
                var entity=new PurchaseCart(@event.SellerId,@event.CatId,@event.BrandId,@event.BrandName,@event.SkuId,@event.PicUrl,
                    @event.Title,@event.PropName,@event.Price,@event.Num);
                await _unitOfWork.RegisterNew(entity);
            }
            if (_isCommit)
            {
                await _unitOfWork.CommitAsync();
            }
        }
    }
}
