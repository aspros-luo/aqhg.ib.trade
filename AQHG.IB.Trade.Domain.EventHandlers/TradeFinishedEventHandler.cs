using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.IoC.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.DomainEvents
{
    public class TradeFinishedEventHandler :
        IEventHandler<TradeAmount>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly bool _isCommit;

        public TradeFinishedEventHandler(IHttpContextAccessor httpContextAccessor)
        {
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

        public async Task Handle(TradeAmount @event)
        {
//            var orderCommissions = await _orderCommissionRepository.GetCommissionsByTradeId(@event.TradeId).ToListAsync();
//            orderCommissions.ForEach(o=>o.Balaced());
//            orderCommissions.ForEach(async o=>await _unitOfWork.RegisterDirty(o));
            await _unitOfWork.RegisterNew(@event);
            if (_isCommit)
            {
                await _unitOfWork.CommitAsync();
            }
        }
    }
}
