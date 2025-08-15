using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_06_OOP_C
{
    internal abstract class User
    {
        public string Name { get; set; }

        public User(string name) { 
            Name = name;
        }

        public abstract Discount GetDiscount();
    }
    internal class RegularUser : User
    {
        public RegularUser(string name) : base(name) { }

        public override Discount GetDiscount()
        {
            return new PercentageDiscount(5);
        }
    }
    
    internal class PremiumUser : User
    {
        public PremiumUser(string name) : base(name) { }

        public override Discount GetDiscount()
        {
            return new FlatDiscount(100); 
        }

    }

    internal class GuestUser : User
    {
        public GuestUser(string name) : base(name) { }

        public override Discount GetDiscount()
        {
            return null; 
        }
    }
}
