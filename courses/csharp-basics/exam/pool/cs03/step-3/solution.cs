using System;
class Program
{
    static void Main()
    {
        string teamA = Console.ReadLine();
        string teamB = Console.ReadLine();
        int goals    = int.Parse(Console.ReadLine());
        Console.WriteLine($"{teamA} vs {teamB}");
        int goalsA = 0;
        int goalsB = 0;
        for (int i = 0; i < goals; i++)
        {
            string team   = Console.ReadLine();
            string scorer = Console.ReadLine();
            int minute    = int.Parse(Console.ReadLine());
            string name   = team == "A" ? teamA : teamB;
            Console.WriteLine($"{minute}' {scorer} ({name})");
            if (team == "A") goalsA++;
            else             goalsB++;
        }
        Console.WriteLine($"Score: {teamA} {goalsA} - {goalsB} {teamB}");
    }
}
