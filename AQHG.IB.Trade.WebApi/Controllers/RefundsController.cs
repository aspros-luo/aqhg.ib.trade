using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AQHG.IB.Trade.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.Infrastructure.Common.Core;
using Newtonsoft.Json.Linq;
using AQHG.Infrastructure.Middleware.Core;
using Microsoft.AspNetCore.Authorization;
using AQHG.Infrastructure.Swagger.Core;
using AQHG.IB.Trade.Application.DTOs.Refund;

namespace AQHG.IB.Trade.WebApi.Controllers
{
    [Authorize]
    [Route(Program.RefundServiceName + "/" + Program.Version)]
    public class RefundsController : WebApiController
    {
        private readonly IRefundService _refundService;

        public RefundsController(IRefundService refundService)
        {
            _refundService = refundService;
        }

        #region 退款操作
        [Route("refund.page.apply")]
        [HttpPost]
        [CustomSwaggerResponse("refund_id", typeof(long))]
        public async Task<IActionResult> PostRefund([FromBody]PostRefundDTO refundDTO)
        {
            var result = await _refundService.Apply(refundDTO);
            if (result.IsSuccess)
            {
                return Ok(new { refund_id = result.Data, is_success = true });
            }
            return Fail(result.Message);
        }

        [Route("refund.page.update")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> UpdateRefund([FromBody]PutRefundDTO refundDTO)
        {
            var result = await _refundService.Update(refundDTO);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Route("refund.page.cancel")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> Cancel([FromBody]PutRefundIdDTO data)
        {
            var result = await _refundService.Cancel(data.RefundId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Route("refund.page.returngoods.agree")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> AgreeWithReturnGoods([FromBody]AgreeWithReturnGoodsDTO dto)
        {
            var result = await _refundService.AgreeWithReturnGoods(dto.RefundId, dto.ReceiverName, dto.Phone, dto.Address, dto.Zip, dto.Remark);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Route("refund.page.returngoods.refuse")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> RefuseWithReturnGoods([FromBody]PostRefundRefuseDTO data)
        {
            var result = await _refundService.RefuseWithReturnGoods(data.RefundId, data.Remark);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Route("refund.page.refuse")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> Refuse([FromBody]PostRefundRefuseDTO data)
        {
            var result = await _refundService.Refuse(data.RefundId, data.Remark);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Route("refund.page.returngoods.fill")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> ReturnGoods([FromBody]PostRefundFillAddressDTO data)
        {
            var result = await _refundService.ReturnGoods(data.RefundId, data.ShippingNo, data.CompanyName, data.ShippingPicUrls);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Route("refund.page.agree")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> Agree([FromBody]PutRefundIdDTO data)
        {
            var result = await _refundService.AgreeWithReturnPayment(data.RefundId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }
        #endregion

        [Route("refund.page.apply.detail.get")]
        [HttpGet]
        [CustomSwaggerResponse("refund", typeof(RefundDeatilDTO))]
        public async Task<IActionResult> GetRefundDetail(long refundId)
        {
            var refund = await _refundService.GetRefundDetail(refundId);
            return Ok(new { refund = refund });
        }

        [Route("refund.page.receive.list.get")]
        [HttpGet]
        [CustomSwaggerResponse("refunds", typeof(RefundSellerDTO), IsPage =true)]
        public async Task<IActionResult> GetRefundsWithSeller(string q, long refundId, RefundType? refundType, RefundStatus? refundStatus, DateTime startCreateTime, DateTime endCreateTime, int pageNo, int pageSize)
        {
            var result = await _refundService.GetRefundsWithSeller(q, refundId, refundType, refundStatus, startCreateTime, endCreateTime, pageNo, pageSize);
            return Ok(new { page_no = pageNo, page_size = pageSize, total_count = result.TotalCount, total_page = result.TotalPage, refunds = result.Data });
        }

        [Route("refund.page.receive.detail.get")]
        [HttpGet]
        [CustomSwaggerResponse("refund", typeof(RefundDetailSellerDTO))]
        public async Task<IActionResult> GetRefundDetailWithSeller(long refundId)
        {
            var refund = await _refundService.GetRefundDetailWithSeller(refundId);
            return Ok(new { refund = refund });
        }

        /// <summary>
        /// 买家申请退款列表
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Route("refund.page.apply.list.get")]
        [HttpGet]
        [CustomSwaggerResponse("refunds", typeof(RefundDTO), IsPage = true)]
        public async Task<IActionResult> GetRefunds(int pageNo, int pageSize)
        {
            var result = await _refundService.GetRefunds(pageNo, pageSize);
            return Ok(new { page_no = pageNo, page_size = pageSize, total_count = result.TotalCount, total_page = result.TotalPage, refunds = result.Data });
        }
        /// <summary>
        /// 商家退款申请列表
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Route("refund.page.apply.seller.list")]
        [HttpGet]
        [CustomSwaggerResponse("refunds", typeof(RefundDTO), IsPage = true)]
        public async Task<IActionResult> GetSellerRefunds(int pageNo, int pageSize)
        {
            var result = await _refundService.GetSellerRefunds(pageNo, pageSize);
            return Ok(new { page_no = pageNo, page_size = pageSize, total_count = result.TotalCount, total_page = result.TotalPage, refunds = result.Data });
        }

        [Route("refund.page.message.list.get")]
        [HttpGet]
        [CustomSwaggerResponse("messages", typeof(RefundMessageDTO), IsList =true)]
        public async Task<IActionResult> GetRefundMessages(long refundId)
        {
            var messages = await _refundService.GetRefundMessages(refundId);
            return Ok(new { messages = messages });
        }
    }
}
