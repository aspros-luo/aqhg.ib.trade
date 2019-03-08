using AQHG.Infrastructure.Interfaces.Core;
using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Query.Interfaces;
using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Query.Sevices
{
    public class CartQuerySerivce : ICartQuerySerivce
    {
        public IDbConnection _dbConnection;

        public CartQuerySerivce(IUnitOfWork unitOfWork)
        {
            _dbConnection = unitOfWork.Connection;
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        }

        public async Task<IEnumerable<Cart>> GetList()
        {
            return await _dbConnection.QueryAsync<Cart>("select buyer_id, item_id from carts");
        }
    }
}
