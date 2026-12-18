using System.Linq.Expressions;

namespace ProjektService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the customer area, user!");
            Console.WriteLine("1. Book service as a customer");
            Console.WriteLine("2. Log in as a mechanic");
            Console.WriteLine("3. End applilcation");

            string choice = Console.ReadLine();
            bool looper = true;
            while (looper)
            {
                switch (choice)
                {
                    case "1":
                        CustomerApp();
                        break;

                    case "2":
                        MechanicApp();
                        break;

                    case "3":
                        Console.WriteLine("Goodbye and thank you for coming!");
                        looper = false;
                        break;

                    default:
                        Console.WriteLine("Please choose a different option!");

                        break;

                }
            }

        }

        static void CustomerApp()
        {
            Console.WriteLine("Welcome Customer!");
            Console.WriteLine("1. Book a time");
            Console.WriteLine("2. Search for avaiable future times");
            Console.WriteLine("3. End applilcation");
        }
        static void MechanicApp()
        {
            Console.WriteLine("Welcome Mechanic!");
            Console.WriteLine("1. Manage bookings");
            Console.WriteLine("2. Today's bookings!");
            Console.WriteLine("3. Log history");
            Console.WriteLine("4. Warehouse");
            Console.WriteLine("5. Return to the customer area");
            string choice = Console.ReadLine();
            bool looper = true;
            while (looper)
            {
                switch (choice)
                {
                    case "1":
                       // ManageBookings();
                        break;

                    case "2":
                        //TodayBookings();
                        break;

                    case "3":
                        //LogAndHistory();
                        break;

                    case "4":
                        //Warehouse();
                        break;

                    case "5":
                        Console.WriteLine("Returning to customer area");
                        looper = false;
                        return;
                        

                    default:
                        Console.WriteLine("Please choose a different option!");

                        break;

                }
            }
        }
    }
}
