using System;
class Program
{
    static void Main()
    {
        int units  = int.Parse(Console.ReadLine());
        int prev   = int.Parse(Console.ReadLine());
        int total  = 0;
        int tier1  = units <= 100 ? units : 100;
        int cost1  = tier1 * 10;
        total     += cost1;
        Console.WriteLine($"Tier 1: {tier1} units x 10 = {cost1}");
        if (units > 100)
        {
            int tier2 = units <= 300 ? units - 100 : 200;
            int cost2 = tier2 * 15;
            total    += cost2;
            Console.WriteLine($"Tier 2: {tier2} units x 15 = {cost2}");
        }
        if (units > 300)
        {
            int tier3 = units - 300;
            int cost3 = tier3 * 25;
            total    += cost3;
            Console.WriteLine($"Tier 3: {tier3} units x 25 = {cost3}");
        }
        Console.WriteLine($"Total: {total} cents");
        int diff = units - prev;
        if      (diff > 0) Console.WriteLine($"Change: {diff} units up");
        else if (diff < 0) Console.WriteLine($"Change: {-diff} units down");
        else               Console.WriteLine("Change: none");
    }
}
