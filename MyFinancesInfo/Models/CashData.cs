using System;
using System.Collections.Generic;
using System.Text;

namespace MyFinancesInfo.Models
{
    public class CashData
    {
        public string Month {  get; set; }
        public string CategoryName { get; set; }

        public decimal Outgoings { get; set; }
        public decimal Earnings { get; set; }

        public decimal Cost { get; set; }

        public double BarHeight { get; set; }

        public double EarningsHeight { get; set; }
        public double OutgoingsHeight { get; set; }
    }
}
