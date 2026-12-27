// Saving files from the NXT never writes over one that is already there.
//
//     csc /out:NxtFilesTest.exe test\NxtFilesTest.cs src\NxtFiles.cs && NxtFilesTest.exe
using System;
using System.IO;
using BrickCode;

class NxtFilesTest
{
    static int fails = 0;

    static void Check(string what, string got, string want)
    {
        if (got == want) Console.WriteLine("ok   " + what);
        else { Console.WriteLine("FAIL " + what + ": got " + got); fails++; }
    }

    static int Main()
    {
        string dir = Path.Combine(Path.GetTempPath(), "nxtfiles-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string plain = Path.Combine(dir, "datalog.csv");
        Check("a free name is used as is", NxtFiles.FreePath(dir, "datalog.csv"), plain);
        File.WriteAllText(plain, "x");
        Check("then (2)", NxtFiles.FreePath(dir, "datalog.csv"), Path.Combine(dir, "datalog (2).csv"));
        File.WriteAllText(Path.Combine(dir, "datalog (2).csv"), "x");
        Check("then (3)", NxtFiles.FreePath(dir, "datalog.csv"), Path.Combine(dir, "datalog (3).csv"));
        Directory.Delete(dir, true);
        Console.WriteLine("FAILS: " + fails);
        return fails == 0 ? 0 : 1;
    }
}
