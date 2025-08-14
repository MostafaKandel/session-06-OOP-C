namespace session_06_OOP_C
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x = 25;
            double y = 3;

            Console.WriteLine($"Add: {Maths.Add(x, y)}");
            Console.WriteLine($"Substract: {Maths.Subtract(x, y)}");
            Console.WriteLine($"Multiply: {Maths.Multiply(x, y)}");
            Console.WriteLine($"Divide: {Maths.Divide(x, y)}");
        }
    }
}
