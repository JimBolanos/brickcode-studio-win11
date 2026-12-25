using System;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;

namespace BrickCode
{
    // Is there a newer release? Asks GitHub for the latest one and compares
    // its tag with this build. Nothing is downloaded or installed: all the app
    // does with the answer is say so and offer the download page.
    enum UpdState { Idle, Checking, Current, Newer, Failed }

    static class Updates
    {
        // what the app knows so far; HOME and About draw from these
        public static UpdState State = UpdState.Idle;
        public static string Found = "";

        // What an answer means. No answer (found == null) is only worth saying
        // when somebody pressed the button: being offline at startup is not news.
        public static UpdState Judge(string found, string mine, bool manual)
        {
            if (found == null) return manual ? UpdState.Failed : UpdState.Idle;
            return IsNewer(found, mine) ? UpdState.Newer : UpdState.Current;
        }

        public const string LatestUrl = "https://api.github.com/repos/JimBolanos/brickcode-studio-win11/releases/latest";
        public const string DownloadPage = "https://github.com/JimBolanos/brickcode-studio-win11/releases/latest";

        // The "tag_name" of the answer without its leading v, or null. Only
        // digits and dots come out: the result is shown to the user.
        public static string ParseTag(string json)
        {
            // the lookbehind skips a \"tag_name\" quoted inside the release notes
            Match m = Regex.Match(json ?? "", "(?<!\\\\)\"tag_name\"\\s*:\\s*\"[vV]?([0-9][0-9.]{0,30})\"");
            return m.Success ? m.Groups[1].Value : null;
        }

        // Number by number, so 2.10 is after 2.9; a missing number counts as 0.
        public static bool IsNewer(string found, string mine)
        {
            string[] f = found.Split('.'), m = mine.Split('.');
            for (int i = 0; i < 4; i++)
            {
                int a = Part(f, i), b = Part(m, i);
                if (a != b) return a > b;
            }
            return false;
        }

        static int Part(string[] v, int i)
        {
            int n;
            return i < v.Length && int.TryParse(v[i], out n) ? n : 0;
        }

        // Asks on a background thread; done gets the latest version, or null
        // when GitHub could not be reached. It runs on that thread.
        public static void Ask(string version, Action<string> done)
        {
            Thread t = new Thread(delegate()
            {
                string found = null;
                try
                {
                    // TLS 1.2: .NET Framework 4.0 does not turn it on by itself
                    ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
                    HttpWebRequest rq = (HttpWebRequest)WebRequest.Create(LatestUrl);
                    rq.UserAgent = "BrickCodeStudio/" + version;   // GitHub refuses requests without one
                    rq.Accept = "application/vnd.github+json";
                    rq.Timeout = 10000;
                    rq.ReadWriteTimeout = 10000;
                    using (WebResponse rs = rq.GetResponse())
                    using (StreamReader r = new StreamReader(rs.GetResponseStream()))
                        found = ParseTag(r.ReadToEnd());
                }
                catch (Exception) { }
                done(found);
            });
            t.IsBackground = true;
            t.Start();
        }
    }
}
