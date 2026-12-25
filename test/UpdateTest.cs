// The version check's two pure pieces. Not part of the app: build.bat only
// compiles src\*.cs.
//
//     csc /out:UpdateTest.exe test\UpdateTest.cs src\Update.cs
using System;
using BrickCode;

static class UpdateTest
{
    static int fails;

    static void Tag(string what, string json, string want)
    {
        string got = Updates.ParseTag(json);
        if (got == want) Console.WriteLine("ok   " + what);
        else { Console.WriteLine("FAIL " + what + ": got " + (got ?? "(nothing)")); fails++; }
    }

    static void Newer(string found, string mine, bool want)
    {
        if (Updates.IsNewer(found, mine) == want) Console.WriteLine("ok   " + found + " vs " + mine);
        else { Console.WriteLine("FAIL " + found + " vs " + mine); fails++; }
    }

    static void Judge(string what, string found, bool manual, UpdState want)
    {
        UpdState got = Updates.Judge(found, "2.6.0", manual);
        if (got == want) Console.WriteLine("ok   " + what);
        else { Console.WriteLine("FAIL " + what + ": " + got); fails++; }
    }

    static int Main()
    {
        Tag("the tag of a release", "{\"url\":\"x\",\"tag_name\": \"v2.7.0\",\"name\":\"n\"}", "2.7.0");
        Tag("without the v", "{\"tag_name\":\"2.7\"}", "2.7");
        Tag("notes that mention tag_name", "{\"body\":\"see \\\"tag_name\\\": 9\",\"tag_name\":\"v3.0.0\"}", "3.0.0");
        Tag("no release yet", "{\"message\":\"Not Found\"}", null);
        Tag("not a version", "{\"tag_name\":\"nightly\"}", null);
        Tag("markup in the tag", "{\"tag_name\":\"v2.7<b>\"}", null);
        Tag("cut off", "{\"tag_name\":\"v2.7", null);
        Tag("empty", "", null);

        Newer("2.7.0", "2.6.0", true);
        Newer("2.6.1", "2.6.0", true);
        Newer("3.0", "2.6.0", true);
        Newer("2.10.0", "2.9.0", true);
        Newer("2.6.0", "2.6.0", false);
        Newer("2.6", "2.6.0", false);
        Newer("2.5.0", "2.6.0", false);

        Judge("a newer release", "2.7.0", false, UpdState.Newer);
        Judge("the same release", "2.6.0", true, UpdState.Current);
        Judge("startup check with no answer stays quiet", null, false, UpdState.Idle);
        Judge("the button with no answer says so", null, true, UpdState.Failed);

        Console.WriteLine("\nFAILS: " + fails);
        return fails == 0 ? 0 : 1;
    }
}
