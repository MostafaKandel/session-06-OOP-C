using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_06_OOP_C
{
    internal class PercentageDiscount: Discount
    {
        private decimal percentage;
        public decimal Percentage {  
            get => percentage ; 
            set { 
                if(value < 0 || value>100)
                
                    throw new ArgumentException("this is out of range, it should be from 0 to 100");
                
                percentage = value;
            
            } 
        }

        public PercentageDiscount(decimal percentage)
        {
            this.percentage = percentage;
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (Percentage / 100);
        }
    }
}
