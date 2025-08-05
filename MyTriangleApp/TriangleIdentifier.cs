// See https://aka.ms/new-console-template for more information
using System;

class TriangleTypeIdentifier
{
    static void Main()
    {
        Console.WriteLine("Enter the lengths of the three sides of the triangle:");

        double side1 = GetPositiveDouble("Side 1: ");
        double side2 = GetPositiveDouble("Side 2: ");
        double side3 = GetPositiveDouble("Side 3: ");

        // Check for triangle validity using the triangle inequality theorem
        if (!IsValidTriangle(side1, side2, side3))
        {
            Console.WriteLine("The given sides do not form a valid triangle.");
            return;
        }

        // Determine triangle type
        if (side1 == side2 && side2 == side3)
        {
            Console.WriteLine("The triangle is Equilateral.");
        }
        else if (side1 == side2 || side1 == side3 || side2 == side3)
        {
            Console.WriteLine("The triangle is Isosceles.");
        }
        else
        {
            Console.WriteLine("The triangle is Scalene.");
        }
    }

    static double GetPositiveDouble(string prompt)
    {
        double value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (double.TryParse(input, out value) && value > 0)
                return value;

            Console.WriteLine("Invalid input. Please enter a positive number.");
        }
    }

    static bool IsValidTriangle(double a, double b, double c)
    {
        return (a + b > c) && (a + c > b) && (b + c > a);
    }
}

