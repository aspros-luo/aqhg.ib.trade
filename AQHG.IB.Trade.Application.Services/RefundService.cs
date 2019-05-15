using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.IB.Trade.Domain.DomainServices;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.Infrastructure.Common.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.IB.ValueObjects;

namespace AQHG.IB.Trade.Application.Services
{
    public class RefundService : IRefundService
    {
        private readonly IRefundRepository _refundRepository;
        private readonly IApplyRefundService _applyRefundService;
        private readonly IRefundFinishedService _refundFinishedService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWorkContext _workContext;

        public RefundService(IUnitOfWork unitOfWork,
            IRefundRepository refundRepository,
            IApplyRefundService applyRefundService,
            IRefundFinishedService refundFinishedService,
            IWorkContext workContext)
        {
            _unitOfWork = unitOfWork;
            _refundRepository = refundRepository;
            _applyRefundService = applyRefundService;
            _refundFinishedService = refundFinishedService;
            _workContext = workContext;
        }

        #region 退款状态操作
        public async Task<SubmitResult> Apply(PostRefundDTO refundDTO)
        {
            try
            {
                var refund = await _applyRefundService.Apply(refundDTO);
                await _unitOfWork.RegisterNew(refund);
                if (!await _unitOfWork.CommitAsync()) return SubmitResult.Fail("申请退款失败");
                await _applyRefundService.Applyed(refund.RefundId, refund.TradeId, refund.OrderId, refund.RefundFee, refund.Num, OrderRefundStatus.Refunding);
                return SubmitResult.Success(refund.Id);
            }
            catch (Exception e)
            {
                _unitOfWork.Rollback();
                return SubmitResult.Fail(e.Message);
            }
        }

        public async Task<SubmitResult> Update(PutRefundDTO refundDTO)
        {
            var refund = await _refundRepository.Get(refundDTO.RefundId).Include(x => x.Messages).FirstOrDefaultAsync();
            if (refund == null)
            {
                return SubmitResult.Fail("退款申请不存在");
            }

            refund.Update(refundDTO.RefundFee, refundDTO.Num, (RefundType)Enum.Parse(typeof(RefundType), refundDTO.RefundType.Replace("_", ""), true), refundDTO.Reason, refundDTO.Description, refundDTO.PicUrls);
            await _unitOfWork.RegisterDirty(refund);
            return await _unitOfWork.CommitAsync() ? SubmitResult.Success() :
                SubmitResult.Fail("更新退款申请失败");
        }

        public async Task<SubmitResult> Cancel(long refundId)
        {
            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            if (refund == null)
            {
                return SubmitResult.Fail("退款申请不存在");
            }

            await refund.Cancel();
            await _unitOfWork.RegisterDirty(refund);
            if (!await _unitOfWork.CommitAsync()) return SubmitResult.Fail("取消退款申请失败");
            await _applyRefundService.Applyed(refund.RefundId, refund.TradeId, refund.OrderId, refund.RefundFee, refund.Num, OrderRefundStatus.RefundClosed);
            return SubmitResult.Success(refund.Id);
        }

        public async Task<SubmitResult> AgreeWithReturnGoods(long refundId, string receiverName, string phone, string address, string zip, string remark)
        {
            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            if (refund == null)
            {
                return SubmitResult.Fail("退货退款申请不存在");
            }

            refund.AgreeWithReturnGoods(receiverName, phone, address, zip, remark);
            await _unitOfWork.RegisterDirty(refund);
            return await _unitOfWork.CommitAsync() ? SubmitResult.Success() :
                SubmitResult.Fail("同意退货退款申请失败");
        }

        public async Task<SubmitResult> RefuseWithReturnGoods(long refundId, string remark)
        {
            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            if (refund == null)
            {
                return SubmitResult.Fail("退货退款申请不存在");
            }

            await refund.RefuseWithReturnGoods(remark);
            await _unitOfWork.RegisterDirty(refund);
            if (!await _unitOfWork.CommitAsync()) return SubmitResult.Fail("拒绝退货退款申请失败");
            if (refund.RefundStatus == RefundStatus.Closed)
            {
                await _applyRefundService.Applyed(refund.RefundId, refund.TradeId, refund.OrderId, refund.RefundFee, refund.Num, OrderRefundStatus.RefundClosed);
            }
            return SubmitResult.Success();
        }

        public async Task<SubmitResult> Refuse(long refundId, string remark)
        {
            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            if (refund == null)
            {
                return SubmitResult.Fail("退款申请不存在");
            }

            await refund.Refuse(remark);
            await _unitOfWork.RegisterDirty(refund);
            if (!await _unitOfWork.CommitAsync()) return SubmitResult.Fail("拒绝退款申请失败");
            if (refund.RefundStatus == RefundStatus.Closed)
            {
                await _applyRefundService.Applyed(refund.RefundId, refund.TradeId, refund.OrderId, refund.RefundFee, refund.Num, OrderRefundStatus.RefundClosed);
            }
            return SubmitResult.Success();
        }

        public async Task<SubmitResult> ReturnGoods(long refundId, string shippingNo, string companyName, string shippingPicUrls)
        {
            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            if (refund == null)
            {
                return SubmitResult.Fail("退货退款申请不存在");
            }

            refund.ReturnGoods(shippingNo, companyName, shippingPicUrls);
            await _unitOfWork.RegisterDirty(refund);
            return await _unitOfWork.CommitAsync() ? SubmitResult.Success() :
                SubmitResult.Fail("寄回商品失败");
        }

        public async Task<SubmitResult> AgreeWithReturnPayment(long refundId)
        {
            var refund = await _refundFinishedService.RefundWithReturnPayment(refundId);
            await _unitOfWork.RegisterDirty(refund);
            if (await _unitOfWork.CommitAsync())
            {
                await _applyRefundService.Applyed(refund.RefundId, refund.TradeId, refund.OrderId, refund.RefundFee, refund.Num, OrderRefundStatus.RefundSuccessed);
                return SubmitResult.Success();
            }
            return SubmitResult.Fail("退款数据持久化失败");
        }
        #endregion

        public async Task<List<RefundMessageDTO>> GetRefundMessages(long refundId)
        {
            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            if (refund != null)
            {
                return Mapper.Map<List<RefundMessageDTO>>(refund.Messages.OrderByDescending(x => x.GmtCreated));
            }
            return null;
        }



        public async Task<PagingResult<RefundDTO>> GetRefunds(int pageIndex, int pageSize)
        {
            var pagingParams = new PagingParams(pageIndex, pageSize);
            var query = _refundRepository.GetByBuyer(await _workContext.GetUserId());
            var refunds = await query.Include(x => x.Messages).OrderByDescending(x => x.GmtCreated).Skip(pagingParams.Skip).Take(pagingParams.PageSize).ToListAsync();
            var totalCount = await query.CountAsync();
            var userId = await _workContext.GetUserId();
            var refundDTOs = Mapper.Map<List<RefundDTO>>(refunds);

            refundDTOs.ForEach(x => x.IsBought = userId == x.BuyerId);

            return new PagingResult<RefundDTO>(refundDTOs, totalCount, pagingParams.PageSize);
        }

       public  async Task<PagingResult<RefundDTO>> GetSellerRefunds(bool refunding, int pageIndex, int pageSize)
        {
            var pagingParams = new PagingParams(pageIndex, pageSize);
            var query = _refundRepository.GetBySeller(await _workContext.GetUserId());
            if (refunding)
            {
                var refundedStatus = new List<RefundStatus>() { RefundStatus.Finished, RefundStatus.Closed };
                query = query.Where(r => !refundedStatus.Contains(r.RefundStatus));
            }
            var refunds = await query.Include(x => x.Messages).OrderByDescending(x => x.GmtCreated).Skip(pagingParams.Skip).Take(pagingParams.PageSize).ToListAsync();
            var totalCount = await query.CountAsync();
            var userId = await _workContext.GetUserId();
            var refundDTOs = Mapper.Map<List<RefundDTO>>(refunds);

            refundDTOs.ForEach(x => x.IsBought = userId == x.BuyerId);

            return new PagingResult<RefundDTO>(refundDTOs, totalCount, pagingParams.PageSize);
        }

        public async Task<RefundDeatilDTO> GetRefundDetail(long refundId)
        {
            var query = _refundRepository.GetByBuyer(await _workContext.GetUserId(), refundId);

            query = _refundRepository.GetByDistributor(await _workContext.GetUserId(), refundId);


            var refund = await query.Include(x => x.Messages).FirstOrDefaultAsync();
            var refundDTO = Mapper.Map<RefundDeatilDTO>(refund);
            if (refundDTO != null)
            {
                refundDTO.IsBought = await _workContext.GetUserId() == refundDTO.BuyerId;
            }
            refundDTO.Remark = refund.Messages.OrderByDescending(x => x.GmtCreated).Select(x => x.Content).FirstOrDefault();
            return refundDTO;
        }

        public async Task<PagingResult<RefundSellerDTO>> GetRefundsWithSeller(string title, long refundId, RefundType? refundType, RefundStatus? refundStatus, DateTime startCreateTime, DateTime endCreateTime, int pageIndex, int pageSize)
        {
            var pagingParams = new PagingParams(pageIndex, pageSize);
            var query = _refundRepository.GetBySeller(await _workContext.GetUserId(), title, refundId, refundType, refundStatus, startCreateTime, endCreateTime);
            var refunds = await query.Include(x => x.Messages).OrderByDescending(x => x.GmtCreated).Skip(pagingParams.Skip).Take(pagingParams.PageSize).ToListAsync();
            var totalCount = await query.CountAsync();
            var refundDTOs = Mapper.Map<List<RefundSellerDTO>>(refunds);
            return new PagingResult<RefundSellerDTO>(refundDTOs, totalCount, pagingParams.PageSize);
        }

        public async Task<RefundDetailSellerDTO> GetRefundDetailWithSeller(long refundId)
        {
            var refund = await _refundRepository.GetBySeller(await _workContext.GetUserId(), refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            return Mapper.Map<RefundDetailSellerDTO>(refund);
        }

        public async Task<Tuple<int,int>> GetStatistics()
        {
            var userId = await _workContext.GetUserId();
            var userType = await _workContext.Get<UserType>("role");
            var query = _refundRepository.GetAll();

            if (userType == UserType.Buyer)
            {
                query = query.Where(x => x.BuyerId == userId);
            }
            else if (userType == UserType.Seller)
            {
                query = query.Where(x => x.SellerId == userId);
            }
            var refundCount = await query.CountAsync();

            var refundedStatus = new List<RefundStatus>(){RefundStatus.Finished,RefundStatus.Closed};

            var refundingCount = await query.Where(r =>!refundedStatus.Contains(r.RefundStatus)).CountAsync();
            return new Tuple<int, int>(refundCount, refundingCount);
        }
    }
}
