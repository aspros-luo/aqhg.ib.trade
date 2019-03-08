using System.Collections.Generic;

namespace AQHG.IB.Trade.Application.DTOs.Cart
{
    public class SplitCartDTO
    {
        public List<SpliteSupplier> SpliteSuppliers { get; set; }
        public decimal TotalCashCommission { get; set; }
    }

    public class SpliteSupplier
    {
        public long SupplierId { get; set; }
        public string SupplierName { get; set; }
        public List<ItemInCartModel> Items { get; set; }
    }
}
