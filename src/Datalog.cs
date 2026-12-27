// The RCX datalog, as a spreadsheet can take it. "nqc -datalog_full" prints one
// line per entry ("Sensor 1: 45") and rcx_tool.py prints the same ones; this
// reads those lines and writes the CSV file. Nothing here touches the window,
// so test\DatalogTest.cs builds it on its own.
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace BrickCode
{
    struct DatalogRow
    {
        public string Source;   // Sensor, Variable, Timer, Watch, or 0xNN
        public int? Number;     // null: the source has none
        public int Value;
    }

    static class Datalog
    {
        static readonly Regex Numbered = new Regex(@"^(Sensor|Variable|Timer) (\d{1,3}): (-?\d{1,6})\s*$");
        static readonly Regex Watch = new Regex(@"^Watch: (-?\d{1,6})\s*$");
        static readonly Regex Unnamed = new Regex(@"^([0-9a-f]{2}): (-?\d{1,6})\s*$");

        /// True when the line is exactly one datalog entry.
        public static bool ParseLine(string line, out DatalogRow row)
        {
            row = new DatalogRow();
            Match m = Numbered.Match(line);
            if (m.Success)
            {
                row.Source = m.Groups[1].Value;
                row.Number = int.Parse(m.Groups[2].Value);
                row.Value = int.Parse(m.Groups[3].Value);
                return true;
            }
            m = Watch.Match(line);
            if (m.Success)
            {
                row.Source = "Watch";
                row.Value = int.Parse(m.Groups[1].Value);
                return true;
            }
            m = Unnamed.Match(line);
            if (m.Success)
            {
                row.Source = "0x" + m.Groups[1].Value;
                row.Value = int.Parse(m.Groups[2].Value);
                return true;
            }
            return false;
        }

        /// The lines as "nqc -datalog_full" prints them and BricxCC saves them.
        public static string Text(List<DatalogRow> rows)
        {
            StringBuilder s = new StringBuilder();
            foreach (DatalogRow r in rows)
            {
                if (r.Number != null) s.Append(r.Source).Append(' ').Append(r.Number);
                else s.Append(r.Source.StartsWith("0x") ? r.Source.Substring(2) : r.Source);
                s.Append(": ").Append(r.Value).Append("\r\n");
            }
            return s.ToString();
        }

        public static string Csv(List<DatalogRow> rows)
        {
            StringBuilder s = new StringBuilder("entry,source,number,value\r\n");
            for (int i = 0; i < rows.Count; i++)
                s.Append(i + 1).Append(',').Append(rows[i].Source).Append(',')
                 .Append(rows[i].Number).Append(',').Append(rows[i].Value).Append("\r\n");
            return s.ToString();
        }
    }
}
