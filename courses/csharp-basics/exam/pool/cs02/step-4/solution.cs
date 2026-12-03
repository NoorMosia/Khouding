using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int sum = 0;
        for (int i = 0; i < n; i++)
        {
            string subject = Console.ReadLine();
            int mark       = int.Parse(Console.ReadLine());
            sum += mark;
            Console.WriteLine($"{subject}: {mark}/100");
        }
        int average = sum / n;
        Console.WriteLine($"Average: {average}");
        string result = average >= 50 ? "Pass" : "Fail";
        Console.WriteLine($"Result: {result}");
    }
}
