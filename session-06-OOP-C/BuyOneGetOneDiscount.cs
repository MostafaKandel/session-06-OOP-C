using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_06_OOP_C
{
    internal class BuyOneGetOneDiscount: Discount
    {
       
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            if(quantity>1)
                return (price / 2) * (quantity / 2);
            return price;
        }
    }
}
