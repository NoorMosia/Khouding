using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            string name = Console.ReadLine();
            int time    = int.Parse(Console.ReadLine());
            int mins    = time / 60;
            int secs    = time % 60;
            string ss   = secs < 10 ? "0" + secs : "" + secs;
            Console.WriteLine($"{name}: {mins}:{ss}");
        }
    }
}
