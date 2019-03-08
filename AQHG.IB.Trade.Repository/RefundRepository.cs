using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.Repository.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace AQHG.IB.Trade.Repository
{
    public class RefundRepository : BaseRepository<Domain.Refund>, IRefundRepository
    {
        public RefundRepository(IDbContext dbContext)
            : base(dbContext)
        { }

        public IQueryable<Domain.Refund> Get(long id)
        {
            return _entities.Where(x => x.RefundId == id);
        }

        public IQueryable<Domain.Refund> GetByTradeId(long tradeId)
        {
            return _entities.Where(x => x.TradeId == tradeId);
        }

        public IQueryable<Domain.Refund> GetByBuyer(long buyerId)
        {
            return _entities.Where(x => x.BuyerId == buyerId);
        }

        public IQueryable<Domain.Refund> GetByBuyer(long buyerId, long refundId)
        {
            return _entities.Where(x => x.BuyerId == buyerId && x.RefundId == refundId);
        }

        public IQueryable<Domain.Refund> GetByDistributor(long distributorId)
        {
            return _entities.Where(x => (x.BuyerId == distributorId || x.DistributorId == distributorId));
        }

        public IQueryable<Domain.Refund> GetByDistributor(long distributorId, long refundId)
        {
            return _entities.Where(x => (x.BuyerId == distributorId || x.DistributorId == distributorId) && x.RefundId == refundId);
        }

        public IQueryable<Domain.Refund> GetBySeller(long sellerId)
        {
            return _entities.Where(x => x.SellerId == sellerId);
        }

        public IQueryable<Domain.Refund> GetBySeller(long sellerId, long refundId)
        {
            return _entities.Where(x => (sellerId == 0 || x.SellerId == sellerId) && x.RefundId == refundId);
        }

        public IQueryable<Domain.Refund> GetBySeller(long sellerId, string title, long refundId, RefundType? refundType, RefundStatus? refundStatus, DateTime startCreateTime, DateTime endCreateTime)
        {
            Expression<Func<Domain.Refund, bool>> rfundFunc = x =>(sellerId == 0 || x.SellerId == sellerId) &&
                           (string.IsNullOrWhiteSpace(title) || x.Title.Contains(title)) &&
                           (!refundType.HasValue || x.RefundType == refundType.Value) &&
                           (refundId == 0 || x.RefundId == refundId) &&
                           (!refundStatus.HasValue || x.RefundStatus == refundStatus.Value) &&
                           (startCreateTime == default(DateTime) || x.GmtCreated >= startCreateTime) &&
                           (endCreateTime == default(DateTime) || x.GmtCreated <= endCreateTime);

            return _entities.Where(rfundFunc);
        }
    }
}
