namespace session_06_OOP_C
{
    internal class Program
    {
        public static double ValidInputCoordinateByTryParse(string coordinateName)
        {
            double coordinate;
            while (true)
            {
                Console.Write($"Enter {coordinateName} coordinate: ");
                string input = Console.ReadLine();
                if (double.TryParse(input, out coordinate))
                {
                    return coordinate;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }
       public static double ValidInputCoordinateByConvert(string coordinateName)
        {
            double coordinate;
            while (true)
            {
                Console.Write($"Enter {coordinateName} coordinate: ");
                string input = Console.ReadLine();
                try
                {
                    coordinate = Convert.ToDouble(input);
                    return coordinate;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }
        public static double ValidInputCoordinateByParse(string coordinateName)
        {
            double coordinate;
            while (true)
            {
                Console.Write($"Enter {coordinateName} coordinate: ");
                string input = Console.ReadLine();
                try
                {
                    coordinate = double.Parse(input);
                    return coordinate;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }
        static void Main(string[] args)
        {

            #region Q1.3
            

            Point3D point1 = new Point3D(ValidInputCoordinateByConvert("x"), ValidInputCoordinateByParse("y"),ValidInputCoordinateByTryParse("z"));
            Point3D point2= new Point3D(ValidInputCoordinateByConvert("x"), ValidInputCoordinateByParse("y"), ValidInputCoordinateByTryParse("z"));
            Console.Clear();
            Console.WriteLine(point1.ToString());
            Console.WriteLine(point2.ToString());
            #endregion

        }
    }
}
