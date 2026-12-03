using System;
class Program
{
    static void Main()
    {
        string name = Console.ReadLine();
        int amount  = int.Parse(Console.ReadLine());
        string unit = Console.ReadLine();
        Console.WriteLine($"{amount} {unit} {name}");
    }
}
