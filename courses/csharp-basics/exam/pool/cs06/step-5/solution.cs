using System;
class Program
{
    static void Main()
    {
        int deposit  = int.Parse(Console.ReadLine());
        int months   = int.Parse(Console.ReadLine());
        int rate     = int.Parse(Console.ReadLine());
        int goal     = int.Parse(Console.ReadLine());
        int total    = deposit * months;
        int interest = total * rate / 100;
        int running  = 0;
        for (int m = 1; m <= months; m++)
        {
            running += deposit;
            if (m < months)
            {
                Console.WriteLine($"Month {m}: {running}");
            }
            else
            {
                Console.WriteLine($"Month {m}: {running} + {interest} interest = {running + interest}");
            }
        }
        Console.WriteLine($"Total saved: {total}");
        Console.WriteLine($"Interest: {interest}");
        int finalBalance = total + interest;
        Console.WriteLine($"Final balance: {finalBalance}");
        Console.WriteLine($"Goal: {goal}");
        if (finalBalance < goal)
        {
            Console.WriteLine("Not reached");
        }
        else
        {
            int reached = 0;
            int r = 0;
            for (int m = 1; m <= months; m++)
            {
                r += deposit;
                if (r >= goal)
                {
                    reached = m;
                    break;
                }
            }
            Console.WriteLine($"Reached in {reached} months");
        }
    }
}
