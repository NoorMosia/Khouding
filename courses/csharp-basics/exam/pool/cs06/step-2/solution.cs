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
        Console.WriteLine($"Total saved: {total}");
        Console.WriteLine($"Interest: {interest}");
        Console.WriteLine($"Final balance: {total + interest}");
    }
}
