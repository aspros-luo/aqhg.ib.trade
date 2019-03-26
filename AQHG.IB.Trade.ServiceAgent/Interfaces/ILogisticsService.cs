using System.Threading.Tasks;
using AQHG.IB.MessageModels.Logistics;
using AQHG.Infrastructure.Common.Core;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface ILogisticsService
    {
        Task AddTrace();

        Task<SubmitResult> CreateLogisticsOrder(CreateLogisticsOrderModel data);
    }
}
