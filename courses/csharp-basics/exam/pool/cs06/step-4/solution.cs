using System;
class Program
{
    static void Main()
    {
        int deposit  = int.Parse(Console.ReadLine());
        int months   = int.Parse(Console.ReadLine());
        int rate     = int.Parse(Console.ReadLine());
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
        Console.WriteLine($"Final balance: {total + interest}");
    }
}
