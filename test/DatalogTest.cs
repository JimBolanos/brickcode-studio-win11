// The datalog export's pure pieces: reading one line of "nqc -datalog_full"
// (rcx_tool.py prints the same ones) and writing the CSV file.
//
//     csc /out:DatalogTest.exe test\DatalogTest.cs src\Datalog.cs && DatalogTest.exe
using System;
using System.Collections.Generic;
using BrickCode;

class DatalogTest
{
    static int fails = 0;

    static void Line(string input, string want)
    {
        DatalogRow row;
        string got = null;
        if (Datalog.ParseLine(input, out row))
            got = Datalog.Csv(new List<DatalogRow> { row }).Split('\n')[1].TrimEnd('\r');
        if (got == want) Console.WriteLine("ok   \"" + input + "\"");
        else { Console.WriteLine("FAIL \"" + input + "\": got " + (got ?? "(nothing)")); fails++; }
    }

    static int Main()
    {
        Line("Sensor 1: 45", "1,Sensor,1,45");
        Line("Variable 3: 10", "1,Variable,3,10");
        Line("Timer 0: 128", "1,Timer,0,128");
        Line("Sensor 2: -20", "1,Sensor,2,-20");
        Line("Watch: 754", "1,Watch,,754");
        Line("60: 5", "1,0x60,,5");
        Line("Sensor 3: 7\r", "1,Sensor,3,7");

        Line("", null);
        Line("Fetching Datalog......", null);
        Line("Uploading 5 datalog entries ...", null);
        Line("Sensor 1: ", null);
        Line("Sensor 1: 45 extra", null);
        Line("Error: 5", null);

        DatalogRow a, b, c;
        Datalog.ParseLine("Sensor 1: 45", out a);
        Datalog.ParseLine("Watch: 754", out b);
        string csv = Datalog.Csv(new List<DatalogRow> { a, b });
        if (csv == "entry,source,number,value\r\n1,Sensor,1,45\r\n2,Watch,,754\r\n")
            Console.WriteLine("ok   whole file");
        else { Console.WriteLine("FAIL whole file: " + csv); fails++; }

        // the text file: the lines as nqc prints them and BricxCC saves them
        Datalog.ParseLine("60: 5", out c);
        string text = Datalog.Text(new List<DatalogRow> { a, b, c });
        if (text == "Sensor 1: 45\r\nWatch: 754\r\n60: 5\r\n") Console.WriteLine("ok   text file");
        else { Console.WriteLine("FAIL text file: " + text); fails++; }

        Console.WriteLine("FAILS: " + fails);
        return fails == 0 ? 0 : 1;
    }
}
