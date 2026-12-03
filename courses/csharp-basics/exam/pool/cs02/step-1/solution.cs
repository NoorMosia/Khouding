using System;
class Program
{
    static void Main()
    {
        string subject = Console.ReadLine();
        int mark       = int.Parse(Console.ReadLine());
        Console.WriteLine($"{subject}: {mark}/100");
    }
}
