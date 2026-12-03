using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        string[] names = new string[n];
        int[] marks    = new int[n];
        int sum = 0;
        for (int i = 0; i < n; i++)
        {
            names[i] = Console.ReadLine();
            marks[i] = int.Parse(Console.ReadLine());
            sum += marks[i];
            Console.WriteLine($"{names[i]}: {marks[i]}/100");
        }
        int average = sum / n;
        Console.WriteLine($"Average: {average}");
        string result = average >= 50 ? "Pass" : "Fail";
        Console.WriteLine($"Result: {result}");
        int highIdx = 0;
        int lowIdx  = 0;
        for (int i = 1; i < n; i++)
        {
            if (marks[i] > marks[highIdx]) highIdx = i;
            if (marks[i] < marks[lowIdx])  lowIdx  = i;
        }
        Console.WriteLine($"Highest: {names[highIdx]} ({marks[highIdx]})");
        Console.WriteLine($"Lowest: {names[lowIdx]} ({marks[lowIdx]})");
    }
}
