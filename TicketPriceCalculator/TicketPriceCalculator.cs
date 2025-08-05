using System;

class TicketPriceCalculator
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        string input = Console.ReadLine();

        // Convert the input to an integer
        bool isValid = int.TryParse(input, out int age);

        if (!isValid || age < 0)
        {
            Console.WriteLine("Invalid age entered. Please enter a positive whole number.");
            return;
        }

        double ticketPrice;

        if (age <= 12 || age >= 65)
        {
            ticketPrice = 7.0;
        }
        else
        {
            ticketPrice = 10.0;
        }

        Console.WriteLine($"Your ticket price is: GHC{ticketPrice}");
    }
}
