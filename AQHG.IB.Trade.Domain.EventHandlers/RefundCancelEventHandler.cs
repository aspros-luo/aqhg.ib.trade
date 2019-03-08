using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.IoC.Core;
using AQHG.IB.Trade.Domain.Events;
using AQHG.IB.Trade.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.EventHandlers
{
    public class RefundCancelEventHandler : IEventHandler<RefundCancelEvent>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRefundRepository _refundRepository;
        private readonly bool _isCommit;

        public RefundCancelEventHandler(IRefundRepository refundRepository, IHttpContextAccessor httpContextAccessor)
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
            _refundRepository = refundRepository;
        }

        public async Task Handle(RefundCancelEvent @event)
        {
            var refund = await _refundRepository.Get(@event.RefundId).Include(x => x.Messages).FirstOrDefaultAsync();
            await refund.Cancel();
            await _unitOfWork.RegisterDirty(refund);
            if (_isCommit)
            {
                await _unitOfWork.CommitAsync();
            }
        }
    }
}
