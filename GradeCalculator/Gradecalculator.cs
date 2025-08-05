using System;

class GradeCalculator
{
    static void Main()
    {
        while (true)
        {
            try
            {
                Console.Write("Enter your grade (0-100):  ");
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double grade))
                {
                    Console.WriteLine("Invalid input. Please enter a numeric value (e.g., 87.5).");
                    continue;
                }

                if (grade < 0 || grade > 100)
                {
                    Console.WriteLine("Grade must be between 0 and 100.");
                    continue;
                }

                if (grade >= 90)
                    Console.WriteLine("Grade: A");
                else if (grade >= 80)
                    Console.WriteLine("Grade: B");
                else if (grade >= 70)
                    Console.WriteLine("Grade: C");
                else if (grade >= 60)
                    Console.WriteLine("Grade: D");
                else
                    Console.WriteLine("Grade: F");

                break; // Exit the loop after successful input
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred: " + ex.Message);
                // Loop will continue
            }
        }
    }
}
