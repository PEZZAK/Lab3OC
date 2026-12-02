using System;
using System.IO;

static class MemInfo
{
    public struct Snap { public double VmSizeMiB, RssMiB; public long MinorFaults; }

    public static Snap Take()
    {
        var s = new Snap();
        foreach (var line in File.ReadLines("/proc/self/status"))
        {
            if (line.StartsWith("VmSize:")) s.VmSizeMiB = ParseKb(line) / 1024.0;
            else if (line.StartsWith("VmRSS:")) s.RssMiB = ParseKb(line) / 1024.0;
        }
        string stat = File.ReadAllText("/proc/self/stat");
        string tail = stat.Substring(stat.LastIndexOf(')') + 1).Trim();
        var f = tail.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        s.MinorFaults = long.Parse(f[7]);
        return s;
    }

    static double ParseKb(string line)
    {
        var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        return double.Parse(parts[1]);
    }

    public static void Print(string stage)
    {
        var s = Take();
        Console.WriteLine($"[{stage}] VmSize={s.VmSizeMiB:F1} МиБ, RSS={s.RssMiB:F1} МиБ, minor faults={s.MinorFaults}");
    }
}
