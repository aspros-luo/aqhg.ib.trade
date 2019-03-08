using System;
using System.Threading.Tasks;
using AQHG.Infrastructure.Interfaces.Core;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AQHG.IB.Trade.Infrastructure
{
    public class TradeDbContext : DbContext, IDbContext
    {
        public TradeDbContext()
        { }

        public TradeDbContext(DbContextOptions<TradeDbContext> options)
            : base(options)
        {
            Database.AutoTransactionsEnabled = false;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.AddEntityConfigurationsFromAssembly(GetType().GetTypeInfo().Assembly); 
        }
    }    
}
