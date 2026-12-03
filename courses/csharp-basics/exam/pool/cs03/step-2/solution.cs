using System;
class Program
{
    static void Main()
    {
        string teamA = Console.ReadLine();
        string teamB = Console.ReadLine();
        int goals    = int.Parse(Console.ReadLine());
        Console.WriteLine($"{teamA} vs {teamB}");
        for (int i = 0; i < goals; i++)
        {
            string team   = Console.ReadLine();
            string scorer = Console.ReadLine();
            int minute    = int.Parse(Console.ReadLine());
            string name   = team == "A" ? teamA : teamB;
            Console.WriteLine($"{minute}' {scorer} ({name})");
        }
    }
}
