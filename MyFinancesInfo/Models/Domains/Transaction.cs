using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MyFinancesInfo.Models.Domains
{
    public class Transaction
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public decimal Cost { get; set; }

        public int CategoryId { get; set; }

        public TransactionType TransactionType { get; set; }


        public Category Category { get; set; }
    }
}
