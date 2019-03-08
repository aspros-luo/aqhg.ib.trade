using AQHG.IB.Trade.Domain;
using AQHG.Framework.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AQHG.IB.Trade.Domain.ValueObjects;

namespace AQHG.IB.Trade.Repository.Interfaces
{
    public interface IRefundRepository : IRepository<Domain.Refund>
    {
        IQueryable<Domain.Refund> Get(long id);

        IQueryable<Domain.Refund> GetByTradeId(long tradeId);

        IQueryable<Domain.Refund> GetByBuyer(long buyerId);

        IQueryable<Domain.Refund> GetByBuyer(long buyerId, long refundId);

        IQueryable<Domain.Refund> GetByDistributor(long distributorId);

        IQueryable<Domain.Refund> GetByDistributor(long distributorId, long refundId);

        IQueryable<Domain.Refund> GetBySeller(long sellerId);

        IQueryable<Domain.Refund> GetBySeller(long sellerId, long refundId);

        IQueryable<Domain.Refund> GetBySeller(long sellerId, string title, long refundId, RefundType? refundType, RefundStatus? refundStatus, DateTime startCreateTime, DateTime endCreateTime);
    }
}
