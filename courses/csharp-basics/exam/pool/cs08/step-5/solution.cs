using System;
class Program
{
    static void Main()
    {
        int baseServ    = int.Parse(Console.ReadLine());
        int desiredServ = int.Parse(Console.ReadLine());
        int n           = int.Parse(Console.ReadLine());
        Console.WriteLine($"Serves: {desiredServ}");
        for (int i = 0; i < n; i++)
        {
            string name = Console.ReadLine();
            int amount  = int.Parse(Console.ReadLine());
            string unit = Console.ReadLine();
            int scaled  = amount * desiredServ / baseServ;
            if (scaled == 0 && amount > 0)
                Console.WriteLine($"{name}: trace amount");
            else
                Console.WriteLine($"{scaled} {unit} {name}");
        }
    }
}
