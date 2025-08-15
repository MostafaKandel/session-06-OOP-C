using System.Globalization;

namespace session_06_OOP_C
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("please enter the name");
            string name= Console.ReadLine();
            string userType;
            do
            {
                Console.Write("Please Enter the user type (Regular, Premium, Guest): ");
                userType = Console.ReadLine().Trim().ToLower();
                if (userType == "regular" || userType == "premium" || userType == "guest")
                    break;
                else
                    Console.Write("Please Enter a valid type (Regular, Premium, Guest): ");
            } while (true);
            

            User user;
            switch (userType) {

                case "regular":
                    user = new RegularUser(name);
                    break;
                case "premium":
                    user = new PremiumUser(name);
                    break;
                case "guest":
                    user = new GuestUser(name);
                    break;
                default:
                    user = new GuestUser(name);
                    break;
            }
            decimal price;
            int quantity;
            
            do
            {
                Console.WriteLine("enter product price");
                bool isParsed= decimal.TryParse(Console.ReadLine(), out price);
                if(isParsed && price>0)
                    break;
                Console.WriteLine("Invalid price. Please enter a valid number.");

            } while (true);
            Console.WriteLine(" enter product quantity");
            do
            {
                
                bool isParsed = int.TryParse(Console.ReadLine(), out quantity);
                if (isParsed && quantity > 0)
                    break;
                Console.WriteLine("Invalid quantity. Please enter a valid numvber.");

            } while (true);

            Discount discount = user.GetDiscount();
            decimal discountPrice = discount is not null ? discount.CalculateDiscount(price, quantity):0;
            decimal finalPrice= (price*quantity)- discountPrice;

            Console.WriteLine($"Original Price: {(price* quantity).ToString("C", CultureInfo.GetCultureInfo("en-US"))}");
            Console.WriteLine($"Discount: {discountPrice.ToString("C", CultureInfo.GetCultureInfo("en-US"))}");
            Console.WriteLine($"Final Price: {finalPrice.ToString("C", CultureInfo.GetCultureInfo("en-US"))}");



        }
    }
}
