using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        string[] names = new string[n];
        int[]    times = new int[n];
        for (int i = 0; i < n; i++)
        {
            names[i] = Console.ReadLine();
            times[i] = int.Parse(Console.ReadLine());
            int mins  = times[i] / 60;
            int secs  = times[i] % 60;
            string ss = secs < 10 ? "0" + secs : "" + secs;
            Console.WriteLine($"{names[i]}: {mins}:{ss}");
        }
        List<int> used = new List<int>();
        for (int rank = 1; rank <= n; rank++)
        {
            int minIdx = -1;
            for (int i = 0; i < n; i++)
            {
                if (used.Contains(i)) continue;
                if (minIdx == -1 || times[i] < times[minIdx]) minIdx = i;
            }
            used.Add(minIdx);
            int m  = times[minIdx] / 60;
            int s  = times[minIdx] % 60;
            string ss = s < 10 ? "0" + s : "" + s;
            Console.WriteLine($"{rank}. {names[minIdx]} - {m}:{ss}");
        }
    }
}
