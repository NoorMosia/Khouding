using System;
using System.Collections.Generic;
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
        List<string> scorers  = new List<string>();
        List<int>    scoreCnt = new List<int>();
        for (int i = 0; i < goals; i++)
        {
            string team   = Console.ReadLine();
            string scorer = Console.ReadLine();
            int minute    = int.Parse(Console.ReadLine());
            string name   = team == "A" ? teamA : teamB;
            Console.WriteLine($"{minute}' {scorer} ({name})");
            if (team == "A") goalsA++;
            else             goalsB++;
            int idx = scorers.IndexOf(scorer);
            if (idx == -1) { scorers.Add(scorer); scoreCnt.Add(1); }
            else           { scoreCnt[idx]++; }
        }
        Console.WriteLine($"Score: {teamA} {goalsA} - {goalsB} {teamB}");
        if (goals == 0)
        {
            Console.WriteLine("Top scorer: none");
        }
        else
        {
            int topIdx = 0;
            for (int i = 1; i < scorers.Count; i++)
                if (scoreCnt[i] > scoreCnt[topIdx]) topIdx = i;
            Console.WriteLine($"Top scorer: {scorers[topIdx]} ({scoreCnt[topIdx]})");
        }
        if      (goalsA > goalsB) Console.WriteLine($"Result: {teamA} wins");
        else if (goalsB > goalsA) Console.WriteLine($"Result: {teamB} wins");
        else                      Console.WriteLine("Result: Draw");
    }
}
