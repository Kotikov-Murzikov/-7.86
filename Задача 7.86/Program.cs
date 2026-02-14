
using System;
class Program
{
    static void Main()
    {
        Console.Write("Kolichestvo n: ");
        int n = int.Parse(Console.ReadLine());

        int h = 0;
        for (int i = 1; i <= n; i++)
        {
            double c = double.Parse(Console.ReadLine());
            if (c < 20)
                h++;
        }
        bool e = h == 0;
        Console.WriteLine($"{h}, {e}");


    }
}