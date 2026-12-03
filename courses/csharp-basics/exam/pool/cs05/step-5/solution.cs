using System;
class Program
{
    static void Main()
    {
        int n        = int.Parse(Console.ReadLine());
        int total    = 0;
        int onTime   = 0;
        int overdue  = 0;
        for (int i = 0; i < n; i++)
        {
            string title = Console.ReadLine();
            int days     = int.Parse(Console.ReadLine());
            int fine     = days * 5;
            if (fine < 0)   fine = 0;
            if (fine > 500) fine = 500;
            total += fine;
            if (days <= 0) onTime++;
            else           overdue++;
            Console.WriteLine($"{title}: {fine} cents");
        }
        Console.WriteLine($"Total: {total} cents");
        Console.WriteLine($"Books returned on time: {onTime}");
        Console.WriteLine($"Books overdue: {overdue}");
    }
}
