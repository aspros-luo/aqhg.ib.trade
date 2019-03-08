using AQHG.IB.Trade.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Query.Interfaces
{
    public interface ICartQuerySerivce
    {
        Task<IEnumerable<Cart>> GetList();
    }
}
