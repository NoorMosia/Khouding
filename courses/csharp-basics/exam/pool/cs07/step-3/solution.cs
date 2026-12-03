using System;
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
        int winIdx = 0;
        for (int i = 1; i < n; i++)
            if (times[i] < times[winIdx]) winIdx = i;
        int wm = times[winIdx] / 60;
        int ws = times[winIdx] % 60;
        string wss = ws < 10 ? "0" + ws : "" + ws;
        Console.WriteLine($"Winner: {names[winIdx]} ({wm}:{wss})");
    }
}
