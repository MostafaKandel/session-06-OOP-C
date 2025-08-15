using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_06_OOP_C
{
    internal class FlatDiscount: Discount
    {
        public int Amount {  get; set; }

        public FlatDiscount(int amount)
        {
            Amount = amount;
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return Amount * Math.Min(quantity, 1);
        }
    }
}
