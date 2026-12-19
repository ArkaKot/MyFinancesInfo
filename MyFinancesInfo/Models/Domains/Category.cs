using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MyFinancesInfo.Models.Domains
{
    public class Category
    {
        public Category()
        {
            Transactions = new Collection<Transaction>();
        }
        public int Id { get; set; }

        public string Name { get; set; }

        public ICollection<Transaction> Transactions { get; set; }
    }
}
