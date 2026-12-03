using System;
class Program
{
    static void Main()
    {
        int deposit = int.Parse(Console.ReadLine());
        int months  = int.Parse(Console.ReadLine());
        int total   = deposit * months;
        Console.WriteLine($"Total saved: {total}");
    }
}
