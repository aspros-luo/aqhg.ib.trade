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
using Microsoft.EntityFrameworkCore;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Repository
{
    public class TradeRepository : BaseRepository<Domain.Trade.Trade>, ITradeRepository
    {
        private readonly IQueryable<Domain.Trade.Trade> _trades;

        public TradeRepository(IDbContext dbContext)
            : base(dbContext)
        {
            _trades = _entities.Where(x => x.Status != TradeStatus.Invalid);
        }

        public IQueryable<Domain.Trade.Trade> Get(long id)
        {
            return _trades.Where(x => x.TradeId == id);
        }

        public IQueryable<Domain.Trade.Trade> Get(List<long> ids)
        {
            return _trades.Where(x => ids.Contains(x.TradeId));
        }

        public IQueryable<Domain.Trade.Trade> GetByGlobalId(long buyerId, string globalId)
        {
            return _trades.Where(x => x.BuyerId == buyerId && x.GlobalId == globalId);
        }

        public IQueryable<Domain.Trade.Trade> GetByBuyer(long buyerId)
        {
            return _trades.Where(x => x.BuyerId == buyerId && !x.BuyerDeleted);
        }

        public IQueryable<Domain.Trade.Trade> GetByBuyer(long buyerId, TradeTabCode tradeTabCode)
        {
            var query = _trades.Where(x => x.BuyerId == buyerId && !x.BuyerDeleted);

            var tradeTabCodeFunc = GetTradeTabCodeFunc(tradeTabCode);
            if (tradeTabCodeFunc != null)
            {
                query = query.Where(tradeTabCodeFunc);
            }
            return query;
        }

        public IQueryable<Domain.Trade.Trade> GetByBuyer(long buyerId, long tradeId)
        {
            return _trades.Where(x => x.BuyerId == buyerId && x.TradeId == tradeId && !x.BuyerDeleted && !x.SellerDeleted);
        }

        public IQueryable<Domain.Trade.Trade> GetBySeller(long sellerId, long tradeId)
        {
            return _trades.Where(x => (sellerId == 0 || x.SellerId == sellerId) && x.TradeId == tradeId && !x.BuyerDeleted && !x.SellerDeleted);
        }

        public IQueryable<Domain.Trade.Trade> GetBySeller(long sellerId, TradeTabCode tradeTabCode)
        {
            var query = _trades.Where(x => (sellerId == 0 || x.SellerId == sellerId) && !x.SellerDeleted && !x.SellerDeleted);

            var tradeTabCodeFunc = GetTradeTabCodeFunc(tradeTabCode);
            if (tradeTabCodeFunc != null)
            {
                query = query.Where(tradeTabCodeFunc);
            }
            return query;
        }

        public IQueryable<Domain.Trade.Trade> GetByQuery( TradeTabCode tradeTabCode, long tradeId, string title, string outerTradeId, TradeModel? tradeModel,
           DateTime startConsignTime, DateTime endConsignTime, DateTime startEndtime, DateTime endEndtime, int ownDelivery, long sellerId=0)
        {
            Expression<Func<Domain.Trade.Trade, bool>> tradeFunc = x =>  !x.BuyerDeleted &&
                (string.IsNullOrWhiteSpace(title) || x.Orders.Any(o => o.Title.Contains(title))) &&
                (string.IsNullOrWhiteSpace(outerTradeId) || x.OuterTradeId == outerTradeId) &&
                (tradeId == 0 || x.TradeId == tradeId) &&
                (sellerId == 0 || x.SellerId == sellerId) &&
                (!tradeModel.HasValue || x.TradeModel == tradeModel.Value) &&
                (startConsignTime == default(DateTime) || x.ConsignTime >= startConsignTime) &&
                (endConsignTime == default(DateTime) || x.ConsignTime <= endConsignTime) &&
                (startEndtime == default(DateTime) || x.EndTime >= startEndtime) &&
                (endEndtime == default(DateTime) || x.EndTime >= endEndtime);
            var query = _trades.Include(x => x.Orders).Where(tradeFunc);

            var tradeTabCodeFunc = GetTradeTabCodeFunc(tradeTabCode);
            if (tradeTabCodeFunc != null)
            {
                query = query.Where(tradeTabCodeFunc);
            }
            if (ownDelivery == 1)
            {
                query = query.Where(x => x.OwnDelivery);
            }
            else if (ownDelivery == 0)
            {
                query = query.Where(x => !x.OwnDelivery);
            }
            return query;
        }


        public Expression<Func<Domain.Trade.Trade, bool>> GetTradeTabCodeFunc(TradeTabCode tradeTabCode)
        {
            Expression<Func<Domain.Trade.Trade, bool>> tradeStatusFunc = null;
            switch (tradeTabCode)
            {
                case TradeTabCode.wait_pay:
                    tradeStatusFunc = x => x.Status == TradeStatus.WaitBuyerPay;
                    break;
                case TradeTabCode.wait_consign:
                    tradeStatusFunc = x => x.Status == TradeStatus.WaitSellerSendGoods || x.Status == TradeStatus.SellerConsignedPart;
                    break;
                case TradeTabCode.wait_sign:
                    tradeStatusFunc = x => x.Status == TradeStatus.WaitBuyerConfirmGoods;
                    break;  
                case TradeTabCode.trade_successed:
                    tradeStatusFunc = x => x.Status == TradeStatus.TradeFinished;
                    break;
                case TradeTabCode.trade_failed:
                    tradeStatusFunc = x => x.Status == TradeStatus.TradeClosedAutomatical || x.Status == TradeStatus.TradeColsedByUser;
                    break;
                case TradeTabCode.all:
                default:
                    break;
            }
            return tradeStatusFunc;
        }

        public IQueryable<Domain.Trade.Trade> GetByOuterTradeId(string outerTradeId)
        {
            return _trades.Where(x => x.OuterTradeId == outerTradeId);
        }

	}
}
