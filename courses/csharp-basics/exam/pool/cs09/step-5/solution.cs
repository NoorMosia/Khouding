using System;
class Program
{
    static void Main()
    {
        int[] months = new int[12];
        int total    = 0;
        int highIdx  = 0;
        for (int i = 0; i < 12; i++)
        {
            months[i] = int.Parse(Console.ReadLine());
            total    += months[i];
            if (months[i] > months[highIdx]) highIdx = i;
        }
        Console.WriteLine($"Highest month: {highIdx + 1} ({months[highIdx]} units)");
        Console.WriteLine($"Annual total: {total} units");
    }
}
