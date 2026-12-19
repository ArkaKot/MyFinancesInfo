using Microsoft.EntityFrameworkCore;
using MyFinancesInfo.Data;
using MyFinancesInfo.Models.Converters;
using MyFinancesInfo.Models.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyFinancesInfo.Data
{
    public class StatisticRepository
    {
        public List<TransactionWrapper> GetTransactions()
        {
            using (var context = new ApplicationDbContext())
            {
                var transactions = context.Transactions
                    .Include(x => x.Category);

                return transactions.ToList().Select(x => x.ToWrapper()).ToList();
            }
        }
    }
}
