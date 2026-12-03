using System;

namespace MathAndComparisonAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
             Console.WriteLine("Anonymous Income Comparison Program");
             Console.ReadLine(); //Keeps the console window open until you press enter

            // Print Person 1 to the screen
            Console.WriteLine("Person 1");

            // Get Hourly Rate
            Console.Write("Enter Hourly Rate: ");
            double rate1 = Convert.ToDouble(Console.ReadLine());

            //Get Hours Worked per Week
            Console.WriteLine("Enter Hours worked per week: ");
            double hours1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(); // Adds a blank line for readability

            // Print Person 2 to the screen
            Console.WriteLine("Person 2");

            // Get Hourly Rate
            Console.Write("Enter Hourly Rate: ");
            double rate2 = Convert.ToDouble(Console.ReadLine());

            //Get Hours Worked per Week
            Console.WriteLine("Enter Hours worked per week: ");
            double hours2 = Convert.ToDouble(Console.ReadLine());

            // Calculations (52 weeks in a year)
            double annualSalary1 = rate1 * hours1 * 52;
            double annualSalary2 = rate2 * hours2 * 52;

            Console.WriteLine("annual salary of Person 1");
            Console.WriteLine(annualSalary1);
            Console.WriteLine("annual salary of Person 2");
            Console.WriteLine(annualSalary2);

            // Compare Salaries and print True/False
            Console.WriteLine("Does Person 1 make more money than Person 2?");
            bool isPerson1MakingMore = annualSalary1 > annualSalary2;
            Console.WriteLine(isPerson1MakingMore);

            // Keeps the console window open until a key is pressed
            Console.ReadLine();

            
        }

    }       
}

