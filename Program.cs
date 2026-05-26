using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(" Namibian Tax Calculator ");
        Console.WriteLine("Ministry of Finance Payroll Tool");
        Console.WriteLine("\n");

        string answer;

        do
        {
            // --- Input ---
            Console.Write("Enter annual salary (NAD): N$ ");
            double salary = double.Parse(Console.ReadLine());

            // --- Tax calculation ---
            double tax;
            string bracket;

            if (salary <= 50000)
            {
                tax = 0;
                bracket = "0%  (up to N$50,000)";
            }
            else if (salary <= 100000)
            {
                tax = (salary - 50000) * 0.18;
                bracket = "18% (N$50,001 - N$100,000)";
            }
            else
            {
                tax = (salary - 100000) * 0.25 + 9000;
                bracket = "25% (over N$100,000)";
            }

            double netIncome = salary - tax;

            // --- Output ---
            Console.WriteLine("\n------ Tax Summary ------");
            Console.WriteLine("Annual Salary : N$ " + salary.ToString("N2"));
            Console.WriteLine("Tax Bracket   : " + bracket);
            Console.WriteLine("Tax Amount    : N$ " + tax.ToString("N2"));
            Console.WriteLine("Net Income    : N$ " + netIncome.ToString("N2"));
            Console.WriteLine("-------------------------\n");

            // --- Loop prompt ---
            Console.Write("Calculate another salary? (yes/no): ");
            answer = Console.ReadLine().Trim().ToLower();
            Console.WriteLine();

        } while (answer == "yes");

        Console.WriteLine("Thank you. Goodbye!");
    }
}