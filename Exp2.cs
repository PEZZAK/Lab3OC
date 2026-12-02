using System;
using System.Diagnostics;

static unsafe class Exp2
{
    public static void Run(int N = 8192)  
    {
        long total = (long)N * N;
        int[] a = new int[total];
        for (long k = 0; k < total; k++) a[k] = (int)k;   

        double rowSum = 0, colSum = 0;
        long rowChk = 0, colChk = 0;
        var sw = new Stopwatch();

        for (int run = 1; run <= 3; run++)
        {
            sw.Restart();
            rowChk = SumRows(a, N);
            sw.Stop();
            double tr = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            colChk = SumCols(a, N);
            sw.Stop();
            double tc = sw.Elapsed.TotalMilliseconds;

            Console.WriteLine($"Запуск {run}: по строкам {tr:F1} мс, по столбцам {tc:F1} мс");
            rowSum += tr; colSum += tc;
        }

        Console.WriteLine($"Сумма по строкам   = {rowChk}");
        Console.WriteLine($"Сумма по столбцам  = {colChk}  (совпадают: {rowChk == colChk})");
        double avgR = rowSum / 3, avgC = colSum / 3;
        Console.WriteLine("\n| Обход | Время, мс (среднее) |\n|---|---|");
        Console.WriteLine($"| По строкам | {avgR:F1} |");
        Console.WriteLine($"| По столбцам | {avgC:F1} |");
        Console.WriteLine($"| Во сколько раз медленнее | {avgC / avgR:F1} |");
    }

    static long SumRows(int[] arr, int n)
    {
        long sum = 0;
        fixed (int* a = arr)
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    sum += a[i * n + j];
        return sum;
    }

    static long SumCols(int[] arr, int n)
    {
        long sum = 0;
        fixed (int* a = arr)
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                    sum += a[i * n + j];
        return sum;
    }
}
