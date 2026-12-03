using System;
class Program
{
    static void Main()
    {
        string name  = Console.ReadLine();
        int price    = int.Parse(Console.ReadLine());
        int qty      = int.Parse(Console.ReadLine());
        int total    = price * qty;
        Console.WriteLine($"{name}: {qty} x {price} = {total}");
    }
}
