using System;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0) { Console.WriteLine("Использование: dotnet run -c Release -- 1|2"); return; }
        if (args[0] == "1") Exp1.Run();
        else if (args[0] == "2") Exp2.Run(args.Length > 1 ? int.Parse(args[1]) : 8192);
    }
}
