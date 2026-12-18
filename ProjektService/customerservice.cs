using System;

namespace ProjektService
{
    public class CustomerService
    {
        public void BookService()
        {
            Console.WriteLine("Booking service...");
            // Implement booking logic here

            // "När jag har bokat vill jag få en bekräftelse där allt står: dag, 
            // tid och vad jag har bokat.
            // Annars ringer jag och dubbelkollar ändå."

            Console.WriteLine("Date: [Insert Date]");
            string date = Console.ReadLine();
            Console.WriteLine("Time: [Insert Time]");
            string time = Console.ReadLine();
            Console.WriteLine("Service: [Insert Service]");
            string service = Console.ReadLine();
            Console.WriteLine("Thank you for booking with us!");
            Console.WriteLine(date + " " + time + " " + service); // Display the confirmation message with date, time, and service  
        }

        public void SearchAvailableTimes()
        {
            Console.WriteLine("Searching for available future times...");
            // Implement search logic here
        }
    }
}