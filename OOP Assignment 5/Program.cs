using OOP_Assignment_5.First_Project;
using OOP_Assignment_5.Second_Project;
using OOP_Assignment_5.Third_Project;
using OOP_Assignment_5.Third_Project.User;

namespace OOP_Assignment_5
{
    internal class Program
    {
        #region 1st
        static Point3D ReadPointFromUser()
        {
            double x, y, z;

            Console.Write("Enter X: ");
            while (!double.TryParse(Console.ReadLine(), out x))
                Console.WriteLine("invalid input, try again");

            Console.Write("Enter Y: ");
            while (!double.TryParse(Console.ReadLine(), out y))
                Console.WriteLine("invalid input, try again");

            Console.Write("Enter Z: ");
            while (!double.TryParse(Console.ReadLine(), out z))
                Console.WriteLine("invalid input, try again");

            return new Point3D(x, y, z);
        } 
        #endregion
        static void Main(string[] args)
        {
            #region 1st
            //Console.WriteLine("Enter coordinates for Point P1 (X Y Z): ");
            //Point3D p1 = ReadPointFromUser();

            //Console.WriteLine("Enter coordinates for Point P2 (X Y Z): ");
            //Point3D p2 = ReadPointFromUser();

            //Console.WriteLine($"P1 : {p1}");
            //Console.WriteLine($"P2 : {p2}");


            //if (p1 == p2)
            //    Console.WriteLine("P1 and P2 are equal");
            //else
            //    Console.WriteLine("P1 and P2 are not equal");


            //Point3D[] points = {
            //    new Point3D(3,4,5),
            //    new Point3D(1,2,3),
            //    new Point3D(6,6,6),
            //    new Point3D(9,2,1)
            //};

            //Array.Sort(points);

            //Console.WriteLine("Sorted Points");
            //foreach (var point in points) Console.WriteLine(point); 
            #endregion

            #region 2nd
            //Console.WriteLine("Enter first number: ");
            //double.TryParse(Console.ReadLine(), out double num1);

            //Console.WriteLine("Enter second number: ");
            //double.TryParse(Console.ReadLine(), out double num2);

            //Console.WriteLine("\n--- Results ---");
            //Console.WriteLine($"Addition: {Maths.Add(num1, num2)}");
            //Console.WriteLine($"Subtraction: {Maths.Subtract(num1,num2)}");
            //Console.WriteLine($"Multiplication: {Maths.Multiply(num1,num2)}");
            //Console.WriteLine($"Division: {Maths.Divide(num1,num2)}"); 
            #endregion


            #region 3rd
            Console.WriteLine("Enter your name: ");
            string userName = Console.ReadLine();

            Console.WriteLine("Enter user type (Regular / Premium / Guest): ");
            string userType = Console.ReadLine();

            User user;

            switch (userType)
            {
                case "regular":
                    user = new RegularUser(userName);
                    break;
                case "Premium":
                    user = new PremiumUser(userName);
                    break;
                case "guest":
                    user = new GuestUser(userName);
                    break;
                default:
                    Console.WriteLine("Invalid user type. Defaulting to Guest...");
                    user = new GuestUser(userName);
                    break;
            }

            Console.WriteLine();

            Console.WriteLine("Enter Product price: ");
            decimal.TryParse(Console.ReadLine(), out decimal price);

            Console.WriteLine("Enter quantity: ");
            int.TryParse(Console.ReadLine(), out int quantity);

            Discount discount = user.GetDiscount();

            decimal discountAmount = 0;

            if (discount != null)
            {
                discountAmount = discount.CalculateDiscount(price, quantity);
                Console.WriteLine($"\nApplied Discount: {discount.Name}");
                Console.WriteLine($"Discount Amount: ${discountAmount:F2}");
            }
            else
                Console.WriteLine("\nNo discount applied for guest users");

            decimal totalPrice = (price * quantity) - discountAmount;
            Console.WriteLine($"Final Price After Discount: ${totalPrice:F2}"); 
            #endregion
        }
    }
}
