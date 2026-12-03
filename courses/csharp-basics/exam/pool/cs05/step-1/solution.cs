using System;
class Program
{
    static void Main()
    {
        string title = Console.ReadLine();
        int days     = int.Parse(Console.ReadLine());
        int fine     = days * 5;
        if (fine < 0) fine = 0;
        Console.WriteLine($"{title}: {fine} cents");
    }
}
