using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

static unsafe class Exp1
{
    const int PROT_READ = 1, PROT_WRITE = 2;
    const int MAP_PRIVATE = 0x02, MAP_ANONYMOUS = 0x20; 

    [DllImport("libc", SetLastError = true)]
    static extern IntPtr mmap(IntPtr addr, UIntPtr length, int prot, int flags, int fd, long offset);

    [DllImport("libc", SetLastError = true)]
    static extern int munmap(IntPtr addr, UIntPtr length);

    public static void Run()
    {
        const long size = 256L * 1024 * 1024;   
        long page = Environment.SystemPageSize;
        long pages = size / page;
        Console.WriteLine($"Размер страницы: {page} Б, страниц в блоке: {pages}");

        Stopwatch.StartNew().Stop();
        var prev = MemInfo.Take();
        var start = prev;
        Console.WriteLine($"Начало: VmSize={start.VmSizeMiB:F1}, RSS={start.RssMiB:F1}, faults={start.MinorFaults}");

        IntPtr addr = mmap(IntPtr.Zero, (UIntPtr)(ulong)size, PROT_READ | PROT_WRITE,
                           MAP_PRIVATE | MAP_ANONYMOUS, -1, 0);
        if (addr == new IntPtr(-1)) throw new Exception("mmap failed, errno=" + Marshal.GetLastWin32Error());
        byte* p = (byte*)addr;
        var s1 = Report("После выделения", prev, null); prev = s1;

        long sum = 0;
        var sw = Stopwatch.StartNew();
        for (long i = 0; i < size; i += page) sum += Volatile.Read(ref p[i]);
        sw.Stop();
        double tRead = sw.Elapsed.TotalMilliseconds;
        Console.WriteLine($"Контрольная сумма чтения = {sum}");
        var s2 = Report("После первого чтения", prev, tRead); prev = s2;

        sw.Restart();
        for (long i = 0; i < size; i += page) Volatile.Write(ref p[i], 1);
        sw.Stop();
        var s3 = Report("После первой записи", prev, sw.Elapsed.TotalMilliseconds); prev = s3;

        sw.Restart();
        for (long i = 0; i < size; i += page) Volatile.Write(ref p[i], 2);
        sw.Stop();
        var s4 = Report("После повторной записи", prev, sw.Elapsed.TotalMilliseconds); prev = s4;

        long last = (pages - 1) * page;
        long[] check = { 0, page, 2 * page, last };
        foreach (var pos in check)
            Console.WriteLine($"p[{pos}] = {Volatile.Read(ref p[pos])} (ожидалось 2)");

        if (munmap(addr, (UIntPtr)(ulong)size) != 0) throw new Exception("munmap failed");
        var s5 = Report("После освобождения", prev, null);

        Console.WriteLine("\n| Этап | VmSize, МиБ | RSS, МиБ | Прирост minor faults | Время, мс |");
        Console.WriteLine("|---|---:|---:|---:|---:|");
        Console.WriteLine($"| Начало | {start.VmSizeMiB:F1} | {start.RssMiB:F1} | — | — |");
        Row("После выделения", s1, start, null);
        Row("После первого чтения", s2, s1, tRead);
        Row("После первой записи", s3, s2, times[0]);
        Row("После повторной записи", s4, s3, times[1]);
        Row("После освобождения", s5, s4, null);
    }

    static readonly System.Collections.Generic.List<double> times = new();

    static MemInfo.Snap Report(string stage, MemInfo.Snap prev, double? ms)
    {
        var s = MemInfo.Take();  
        if (ms.HasValue && stage != "После первого чтения") times.Add(ms.Value);
        Console.WriteLine($"[{stage}] VmSize={s.VmSizeMiB:F1}, RSS={s.RssMiB:F1}, +faults={s.MinorFaults - prev.MinorFaults}" +
                          (ms.HasValue ? $", время={ms.Value:F2} мс" : ""));
        return s;
    }

    static void Row(string name, MemInfo.Snap s, MemInfo.Snap prev, double? ms) =>
        Console.WriteLine($"| {name} | {s.VmSizeMiB:F1} | {s.RssMiB:F1} | {s.MinorFaults - prev.MinorFaults} | {(ms.HasValue ? ms.Value.ToString("F2") : "—")} |");
}
