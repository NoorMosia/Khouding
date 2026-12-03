using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            string subject = Console.ReadLine();
            int mark       = int.Parse(Console.ReadLine());
            Console.WriteLine($"{subject}: {mark}/100");
        }
    }
}
