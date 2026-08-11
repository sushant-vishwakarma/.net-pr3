using System;

class ExpenseTracker
{
    static void Main()
    {
        try
        {
            // Get the number of expenses from the user
            Console.Write("Enter number of expenses: ");
            int n = Convert.ToInt32(Console.ReadLine());

            // Validate input
            if (n <= 0)
            {
                throw new Exception("Number of expenses must be greater than 0.");
            }

            // Arrays to store expense names and amounts
            string[] place = new string[n];
            double[] amount = new double[n];

            double total = 0;
            double highestExpense = 0;
            string highestExpensePlace = "";

            // Input expense details
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nExpense #{i + 1}");

                // Get expense location/category
                Console.Write("Enter where you spent money: ");
                place[i] = Console.ReadLine();

                // Check if input is empty
                if (string.IsNullOrWhiteSpace(place[i]))
                {
                    throw new Exception("Expense name cannot be empty.");
                }

                // Get amount spent
                Console.Write("Enter amount spent (₹): ");
                amount[i] = Convert.ToDouble(Console.ReadLine());

                // Validate amount
                if (amount[i] < 0)
                {
                    throw new Exception("Amount cannot be negative.");
                }

                total += amount[i];

                // Find highest expense
                if (amount[i] > highestExpense)
                {
                    highestExpense = amount[i];
                    highestExpensePlace = place[i];
                }
            }

            // Calculate average expense
            double average = total / n;

            // Display report
            Console.WriteLine("\n=================================");
            Console.WriteLine("         EXPENSE REPORT");
            Console.WriteLine("=================================");

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(
                    $"Expense {i + 1}: {place[i],-15} ₹{amount[i]:F2}"
                );
            }

            Console.WriteLine("---------------------------------");
            Console.WriteLine($"Total Spent      : ₹{total:F2}");
            Console.WriteLine($"Average Expense  : ₹{average:F2}");
            Console.WriteLine($"Highest Expense  : {highestExpensePlace} (₹{highestExpense:F2})");
            Console.WriteLine("=================================");
        }

        // Handles invalid numeric input
        catch (FormatException)
        {
            Console.WriteLine("\nError: Please enter valid numeric values.");
        }

        // Handles custom exceptions
        catch (Exception ex)
        {
            Console.WriteLine("\nError: " + ex.Message);
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}