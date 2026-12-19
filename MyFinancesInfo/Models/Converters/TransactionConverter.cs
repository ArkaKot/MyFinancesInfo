using MyFinancesInfo.Models.Domains;
using MyFinancesInfo.Models.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyFinancesInfo.Models.Converters
{
    public static class TransactionConverter
    {
        public static TransactionWrapper ToWrapper(this Transaction model)
        {
            return new TransactionWrapper
            {
                Id = model.Id,
                Date = model.Date,
                Name = model.Name,
                Description = model.Description,
                Cost = model.Cost,
                TransactionType = model.TransactionType,
                Category = new CategoryWrapper
                {
                    Id = model.Category.Id,
                    Name = model.Category.Name
                }

            };
        }

        public static Transaction ToDao(this TransactionWrapper model)
        {
            return new Transaction
            {
                Id = model.Id,
                Date = model.Date,
                Name = model.Name,
                Description = model.Description,
                Cost = model.Cost,
                CategoryId = model.Category.Id,
                TransactionType = model.TransactionType

            };
        }
    }
}
