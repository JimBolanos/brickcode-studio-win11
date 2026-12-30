// ---------------------------------------------------------------------------
// Drives the real window: the code screen, its panels and the tool windows.
//
//     csc /out:UiTest.exe /main:BrickCode.UiTest test\UiTest.cs src\*.cs
//     copy UiTest.exe package\BrickCodeStudio\
//     package\BrickCodeStudio\UiTest.exe
//
// It reads your own settings and never writes them. Delete the copy afterwards.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace BrickCode
{
    static class UiTest
    {
        static int fails;
        static MainForm form;

        static void Check(bool ok, string what)
        {
            if (ok) return;
            fails++;
            Console.WriteLine("FAIL " + what);
        }

        static void Settle()
        {
            for (int i = 0; i < 20; i++) { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
        }

        static Control Find(Control root, string name)
        {
            if (root.Name == name) return root;
            foreach (Control c in root.Controls)
            {
                Control r = Find(c, name);
                if (r != null) return r;
            }
            return null;
        }

        static Control Button(Control root, string text)
        {
            if (root == null) return null;
            if (root is FlatButton && root.Text == text) return root;
            foreach (Control c in root.Controls)
            {
                Control r = Button(c, text);
                if (r != null) return r;
            }
            return null;
        }

        static Control W(string name) { return Find(form, name); }

        static bool Shown(string name)
        {
            Control c = W(name);
            return c != null && c.Visible;
        }

        const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        static object Field(object o, string name)
        {
            FieldInfo f = o.GetType().GetField(name, Any);
            return f == null ? null : f.GetValue(o);
        }

        static void Call(object o, string method, params object[] args)
        {
            o.GetType().GetMethod(method, Any).Invoke(o, args);
        }

        static void Click(Control c, string what)
        {
            Check(c != null, "no control: " + what);
            if (c == null) return;
            typeof(Control).GetMethod("OnClick", Any).Invoke(c, new object[] { EventArgs.Empty });
            Settle();
        }

        static void Click(string name) { Click(W(name), name); }

        static void Has(string panel, params string[] texts)
        {
            foreach (string t in texts)
                Check(Button(W(panel), t) != null, panel + " has no button " + t);
        }

        static Color Tint(Control c)
        {
            object v = c == null ? null : Field(c, "Tint");
            return v == null ? Color.Empty : (Color)v;
        }

        /// Opens a tool from the panel and hands back the window it made.
        static Form Tool(string text)
        {
            Click("tools-button");
            Click(Button(W("tools-panel"), text), text);
            Check(!Shown("tools-panel"), "the panel stays open after " + text);
            foreach (Form f in Application.OpenForms)
                if (f != form) return f;
            Check(false, "no window for " + text);
            return null;
        }

        const string OnDisk = "task main() { /* on disk */ }\n";
        const string Typed = "task main() { /* typed, not saved */ }\n";
        const string Other = "task main() { /* other */ }\n";

        static int asked;
        static readonly Queue<DialogResult> answers = new Queue<DialogResult>();

        static int Count(MainForm f) { return ((System.Collections.IList)Field(f, "tabs")).Count; }
        static int Front { get { return (int)Field(form, "front"); } }
        static CodeEditor Editor(MainForm f) { return (CodeEditor)Field(f, "editor"); }
        static string Code { get { return Editor(form).Code; } }
        static string FileNow { get { return (string)Field(form, "filePath"); } }
        static bool Dirty { get { return (bool)Field(form, "dirty"); } }
        static bool Nxt
        {
            get { return ((DropButton)Field(Field(form, "settings"), "Target")).SelectedItem == "NXT"; }
        }

        static void Type(string text) { Editor(form).Box.Text = text; Settle(); }
        static void Select(int i) { Call(form, "SelectTab", i); Settle(); }
        static void CloseTab(int i) { Call(form, "CloseTab", i); Settle(); }

        static bool Open(string path)
        {
            object r = form.GetType().GetMethod("OpenPath", Any).Invoke(form, new object[] { path });
            Settle();
            return (bool)r;
        }

        static void MouseAt(Control c, Point p)
        {
            Check(c != null, "no chip");
            if (c == null) return;
            Call(c, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, p.X, p.Y, 0));
            Settle();
        }

        static Point CloseSpot(Control chip)
        {
            Rectangle r = (Rectangle)chip.GetType().GetProperty("CloseRect", Any).GetValue(chip, null);
            return new Point(r.X + r.Width / 2, r.Y + r.Height / 2);
        }

        /// + and Open add tabs, x asks before discarding, closing the window
        /// asks for every unsaved tab, tabs with files come back.
        // The Firmware tool opens its own window, as on Mac and Linux, with the
        // files that come with the app. Nothing here talks to a tower.
        static void Firmware()
        {
            Call(form, "SelectTarget", "RCX2");
            Settle();
            Compiles();
            System.Reflection.FieldInfo flash = typeof(MainForm).GetField("Flash", Any);
            Check(flash != null, "there is a firmware window");
            if (flash == null) return;
            string sent = null;
            flash.SetValue(form, new Func<string, bool>(delegate(string path) { sent = path; return true; }));

            Call(form, "SideAction", "firmware");
            Settle();
            Form w = (Form)Field(form, "fwForm");
            Check(w != null && w.Visible, "Firmware opens its window");
            Check(Option(w, "fw-0").Checked && !Option(w, "fw-1").Checked, "firm0328 is offered first");

            Click(Find(w, "fw-1"), "fw-1");
            Check(Option(w, "fw-1").Checked && !Option(w, "fw-0").Checked, "one file at a time");
            Click(Find(w, "fw-install"), "fw-install");
            Check(sent != null && System.IO.File.Exists(sent) && sent.EndsWith("firm0309.lgo"),
                  "it sends the file that comes with the app, without looking for it");
            object settings = Field(form, "settings");
            Check(((DropButton)Field(settings, "Target")).SelectedItem == "RCX", "and picks its target");

            Call(w, "Line", "  [ 40%] chunk 50/125 (seq=50, 10000/24944)");
            Check(Find(w, "fw-progress").Text.StartsWith("40%") && Find(w, "fw-progress").Text.Contains("125"),
                  "the progress follows the tool");
            w.Close();
            Settle();
            Check(w.Visible, "it does not close while sending");
            Call(w, "Done", false);
            Check(Find(w, "fw-title").Text == "Firmware stopped" && Find(w, "fw-again").Visible, "closing stops it, and it can be retried");
            Click(Find(w, "fw-again"), "fw-again");
            Click(Find(w, "fw-install"), "fw-install");
            Call(w, "Done", false);
            Check(Find(w, "fw-title").Text == "Firmware failed", "a failure says so");
            Click(Find(w, "fw-again"), "fw-again");
            Check(Find(w, "fw-install").Visible, "back to the files");
            Click(Find(w, "fw-0"), "fw-0");
            Click(Find(w, "fw-install"), "fw-install");
            Call(w, "Done", true);
            Check(Find(w, "fw-title").Text == "Firmware installed" && sent.EndsWith("firm0328.lgo"), "and then it is installed");
            Call(form, "SideAction", "firmware");
            Check((Form)Field(form, "fwForm") != w || w.Visible, "one window at a time");
            ((Form)Field(form, "fwForm")).Close();
            Settle();
        }

        static bool Running()
        {
            System.Diagnostics.Process p = (System.Diagnostics.Process)Field(form, "proc");
            return p != null && !p.HasExited;
        }

        static void Idle()
        {
            for (int i = 0; i < 25; i++) { Settle(); if (!Running()) break; }
            Settle();
        }

        // Datalog is also in the console bar, beside Clear
        static void DatalogButton()
        {
            Call(form, "SelectTarget", "RCX2");
            Idle();
            Check(Shown("datalog-read"), "Datalog in the console bar for the RCX");
            Click("console-toggle");
            Click("datalog-read");
            Check(Shown("console"), "the Datalog button opens the console");
            Idle();
            Control log = (Control)Field(W("console"), "Log");
            Check(log.Text.Contains("rcx_tool.py datalog"), "and downloads the datalog");
            if (Shown("save-text"))
            {
                Check(W("datalog-read").Right <= W("save-csv").Left && W("save-text").Right <= W("console-head").Width,
                      "Datalog, Save CSV, Save text and Clear side by side");
            }
            foreach (string other in new string[] { "Scout", "Spy", "NXT" })
            {
                Call(form, "SelectTarget", other);
                Idle();
                Check(!Shown("datalog-read"), "no datalog button for " + other);
            }
            Call(form, "SelectTarget", "RCX");
            Idle();
            Check(Shown("datalog-read"), "the RCX 1.0 has it too");
            Call(form, "SelectTarget", "RCX2");
            Idle();
        }

        static OptionRow Option(Form w, string name) { return (OptionRow)Find(w, name); }

        // the real nqc takes the compile step as the app builds it
        static void Compiles()
        {
            string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "bc-nqc-" + Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(dir);
            string source = System.IO.Path.Combine(dir, "a.nqc"), rcx = System.IO.Path.Combine(dir, "a.rcx");
            System.IO.File.WriteAllText(source, "task main() { OnFwd(OUT_A); }\n");
            System.Reflection.MethodInfo make = typeof(MainForm).GetMethod("CompileStep", Any);
            Check(make != null, "there is a compile step to check");
            if (make == null) return;
            object step = make.Invoke(form, new object[] { rcx, source });
            string args = "";
            foreach (string a in (System.Collections.Generic.List<string>)step.GetType().GetField("Args", Any).GetValue(step))
                args += " \"" + a + "\"";
            System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo(
                (string)step.GetType().GetField("Exe", Any).GetValue(step), args);
            psi.UseShellExecute = false;
            using (System.Diagnostics.Process nqc = System.Diagnostics.Process.Start(psi)) nqc.WaitForExit();
            Check(System.IO.File.Exists(rcx), "nqc accepts the way the output file is named");
        }

        static void Tabs()
        {
            typeof(MainForm).GetField("Ask", Any).SetValue(form,
                new Func<string, DialogResult>(delegate
                {
                    asked++;
                    return answers.Count > 0 ? answers.Dequeue() : DialogResult.Cancel;
                }));
            string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "bc-tabs-" + Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(dir);
            string program = System.IO.Path.Combine(dir, "robot.nqc"), other = System.IO.Path.Combine(dir, "other.nxc");
            string ansi = System.IO.Path.Combine(dir, "ansi.nqc"), binary = System.IO.Path.Combine(dir, "binary.nqc");
            System.IO.File.WriteAllText(program, OnDisk);
            System.IO.File.WriteAllText(other, Other);
            System.IO.File.WriteAllBytes(ansi, new byte[] { 47, 47, 32, 115, 101, 0xF1, 111, 114, 10 });
            System.IO.File.WriteAllBytes(binary, new byte[] { 1, 0, 2, 0xF1 });

            // start from one untouched tab
            while (Count(form) > 1 || Dirty || FileNow != null) { answers.Enqueue(DialogResult.No); CloseTab(0); }
            answers.Clear();
            asked = 0;
            string sample = Code;

            Type(Typed);
            Click("new-program");
            Check(Count(form) == 2 && asked == 0, "+ adds a tab and asks nothing");
            Check(!Dirty && Code.Contains("OnFwd"), "the new tab holds the sample");
            MouseAt(W("tab-0"), new Point(20, 20));
            Check(Front == 0 && Code == Typed && Dirty, "clicking a tab shows its own text");

            Select(1);
            Click("mode-nxc");
            Select(0);
            Check(!Nxt && Code == Typed, "the first tab is still NQC");
            Select(1);
            Check(Nxt, "the second tab is still NXC");

            Select(0);
            System.Reflection.FieldInfo proc = typeof(MainForm).GetField("proc", Any);
            using (System.Diagnostics.Process busy = System.Diagnostics.Process.Start("sleep", "20"))
            {
                proc.SetValue(form, busy);
                object console = typeof(MainForm).GetField("console", Any).GetValue(form);
                RichTextBox log = (RichTextBox)console.GetType().GetField("Log").GetValue(console);
                log.Clear();
                Select(1);
                Settle();
                Check(!log.Text.Contains("already running"), "switching tabs while a command runs complains about nothing");
                proc.SetValue(form, null);
                busy.Kill();
            }

            Check(Open(program), "opens");
            Check(Count(form) == 2 && FileNow == program && Code == OnDisk, "Open reuses an untouched tab");
            Check(!Nxt && !Dirty && !Editor(form).Box.CanUndo, "NQC, saved, nothing to undo");
            Select(0);
            Open(program);
            Check(Count(form) == 2 && Front == 1, "a file already open is shown, not opened twice");
            Open(other);
            Check(Count(form) == 3 && Nxt && Code == Other, "otherwise Open adds a tab");

            Select(1);
            CloseTab(2);
            Check(Count(form) == 2 && Front == 1 && asked == 0, "closing a saved tab asks nothing");

            answers.Enqueue(DialogResult.Cancel);
            MouseAt(W("tab-0"), CloseSpot(W("tab-0")));
            Check(asked == 1 && Count(form) == 2 && Front == 0 && Code == Typed, "x asks, Cancel keeps");
            answers.Enqueue(DialogResult.No);
            MouseAt(W("chip"), CloseSpot(W("chip")));
            Check(Count(form) == 1 && FileNow == program && Code == OnDisk, "don't save drops the tab");

            Type(Typed);
            answers.Enqueue(DialogResult.Yes);
            CloseTab(0);
            Check(System.IO.File.ReadAllText(program) == Typed, "Save writes the file");
            Check(Count(form) == 1 && FileNow == null && !Dirty, "closing the last tab leaves a new one");

            Check(Open(ansi) && Code.Contains("se\u00f1or"), "an ANSI file opens with its accents");
            Check(!Open(binary) && FileNow == ansi, "a binary file is not opened");
            CloseTab(0);

            asked = 0;
            Type(Typed);
            Click("new-program");
            Type(Other);
            answers.Enqueue(DialogResult.No);
            answers.Enqueue(DialogResult.Cancel);
            form.Close();
            Settle();
            Check(asked == 2 && form.Visible && Count(form) == 2 && Dirty, "the window asks for every unsaved tab");
            answers.Enqueue(DialogResult.No);
            CloseTab(0);
            answers.Enqueue(DialogResult.No);
            CloseTab(0);
            Check(Count(form) == 1 && !Dirty, "all closed");

            // next start: your own settings are put back afterwards
            string saved = (string)typeof(MainForm).GetProperty("SettingsPath", Any).GetValue(form, null);
            byte[] before = System.IO.File.Exists(saved) ? System.IO.File.ReadAllBytes(saved) : null;
            try
            {
                Open(program);
                Open(other);
                Click("new-program");
                Select(0);
                Call(form, "SaveSettings");
                MainForm again = new MainForm();
                again.Show();
                Settle();
                Check(Count(again) == 2 && (int)Field(again, "front") == 0, "the tabs with files come back");
                Check((string)Field(again, "filePath") == program && Editor(again).Code == Typed, "in front, with its text");
                Call(again, "SelectTab", 1);
                Settle();
                Check((string)Field(again, "filePath") == other && Editor(again).Code == Other, "and the other one");
                again.Dispose();
            }
            finally
            {
                if (before != null) System.IO.File.WriteAllBytes(saved, before);
                else System.IO.File.Delete(saved);
                System.IO.Directory.Delete(dir, true);
            }
            while (Count(form) > 1) CloseTab(0);
            CloseTab(0);
        }

        [STAThread]
        static void Pick(string target) { Call(form, "SelectTarget", target); Settle(); }

        // Picking the NXT with a saved .nqc in front must not hand that file
        // to nbc, nor the other way round.
        static void ForeignFile()
        {
            string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "bc-brick-" + Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(dir);
            string rcx = System.IO.Path.Combine(dir, "robot.nqc"), nxt = System.IO.Path.Combine(dir, "rover.nxc");
            System.IO.File.WriteAllText(rcx, OnDisk);
            System.IO.File.WriteAllText(nxt, Other);

            Pick("RCX2");
            while (Count(form) > 1 || Dirty || FileNow != null) { answers.Enqueue(DialogResult.No); CloseTab(0); }
            answers.Clear();

            Open(rcx);
            Pick("NXT");
            Check(Nxt && FileNow == null && Count(form) == 2, "NXT with a .nqc in front opens an NXC tab: " + FileNow);
            Select(0);
            Check(!Nxt && FileNow == rcx && Code == OnDisk, "the .nqc tab stays NQC");
            Pick("NXT");
            Check(Nxt && FileNow == null && Count(form) == 2, "and reuses the NXC tab it has");
            Pick("RCX2");
            Check(!Nxt && FileNow == null && Count(form) == 2 && Front == 1, "an untitled tab just changes language");
            Open(nxt);
            Pick("RCX2");
            Check(!Nxt && FileNow != nxt, "RCX with a .nxc in front leaves it: " + FileNow);
            while (Count(form) > 1 || Dirty || FileNow != null) { answers.Enqueue(DialogResult.No); CloseTab(0); }
            answers.Clear();
            System.IO.Directory.Delete(dir, true);
        }

        // "Operation not supported" means the tower has no driver: say what to do.
        static void TowerHint()
        {
            MethodInfo hint = typeof(MainForm).GetMethod("DriverHint", BindingFlags.Static | BindingFlags.NonPublic);
            Check(hint != null, "there is a driver hint");
            if (hint == null) return;
            const string error = "[ERROR] Operation not supported or unimplemented on this platform";
            Check(((string)hint.Invoke(null, new object[] { error, "ARM64", false })).Contains("arm-driver.bat"), "ARM gets the script");
            Check(((string)hint.Invoke(null, new object[] { error, "ARM64", true })).Contains("arm-driver.bat"), "also for the NXT");
            Check(hint.Invoke(null, new object[] { error, "AMD64", true }) == null, "on a PC the NXT keeps its own message");
            Check(((string)hint.Invoke(null, new object[] { error, "AMD64", false })).Contains("README-driver.txt"), "a PC gets the Zadig steps");
            Check(hint.Invoke(null, new object[] { "[ERROR] LEGO USB Tower not found!", "ARM64", false }) == null, "no hint for other errors");
            Pick("RCX2");
            Call(form, "Post", error, false);
            Settle();
            Check(((Control)Field(W("console"), "Log")).Text.Contains("README-driver.txt"), "the hint reaches the console");
        }

        // What the Watch window shows for what the tools print. The lines go straight
        // in, and are checked before anything from a real tool process can arrive.
        static void WatchNxt()
        {
            WatchForm w = Tool("NXT Watch") as WatchForm;
            Check(w != null, "NXT Watch opens");
            if (w == null) return;
            Check(!form.Enabled, "the app waits while Watch has the brick");
            w.OnLine("DATA 7900 0 0 90 75 32 -30 0 0 0 1 100 1 -1 0 1023 0 -1 5 500 64 -1 11 0 0 23");
            Check(w.ValueOf("A") == "90°" && w.DetailOf("A") == "stopped", "NXT motor A: degrees");
            Check(w.ValueOf("B") == "-30°" && w.DetailOf("B") == "power 75", "NXT motor B: power");
            Check(w.ValueOf("1") == "Pressed", "NXT touch");
            Check(w.ValueOf("2") == "—" && w.DetailOf("2") == "choose the sensor", "NXT empty port");
            Check(w.ValueOf("3") == "64 %" && w.DetailOf("3") == "light", "NXT light");
            Check(w.ValueOf("4") == "23 cm", "NXT ultrasonic");
            Check(w.Footer == "Battery 7.9 V" && w.Status == "● live" && !w.CanStop, "NXT battery, live");
            w.OnLine("RUNNING");
            Check(w.CanStop && w.Status.StartsWith("A program is running"), "a running program offers Stop");
            w.OnLine("NOBRICK");
            Check(w.Status.StartsWith("NXT not found") && !w.CanStop, "no NXT is said");
            w.Close();
            Settle();
            Check(form.Enabled, "the app is back after Watch");
        }

        static void WatchRcx()
        {
            WatchForm w = Tool("Watch") as WatchForm;
            Check(w != null, "RCX Watch opens");
            if (w == null) return;
            w.OnLine("DATA 1 1 48 3 -5 0 143 0 64 8200");
            Check(w.ValueOf("1") == "Pressed", "RCX touch");
            Check(w.ValueOf("2") == "48 %" && w.DetailOf("2") == "light", "RCX light");
            Check(w.ValueOf("3") == "-5" && w.DetailOf("3") == "choose the sensor", "RCX sensor not set");
            Check(w.ValueOf("A") == "On" && w.DetailOf("A") == "forward · power 7", "RCX motor on");
            Check(w.ValueOf("B") == "Float" && w.ValueOf("C") == "Off", "RCX motors floating and off");
            Check(w.Footer == "Battery 8.2 V", "RCX battery");
            w.OnLine("DATA 215 2 17 4 0 0 0 0 0 8200");
            Check(w.ValueOf("1") == "21.5°" && w.ValueOf("2") == "17", "RCX temperature and rotation");
            w.OnLine("NOREPLY");
            Check(w.Status.StartsWith("The RCX does not answer"), "a silent RCX is said");
            w.OnLine("[ERROR] LEGO USB Tower not found!");
            Check(w.Status == "LEGO USB Tower not found!", "no tower is said");
            w.Close();
            Settle();

            Pick("Scout");
            Click("tools-button");
            Click(Button(W("tools-panel"), "Watch"), "Watch");
            Check(Application.OpenForms.Count == 1, "no Watch for the Scout");
            Call(form, "ClosePanels");
            Pick("RCX2");
        }

        static int Main()
        {
            Application.EnableVisualStyles();
            form = new MainForm();
            form.ClientSize = new Size(1280, 800);
            form.Show();
            Settle();
            ((DropButton)Field(form, "langDd")).Select(0, true);

            Check((string)Field(form, "screen") == "home", "starts on the dashboard");
            Check(Shown("nav") && Shown("status"), "the dashboard keeps its menu and status strip");

            Call(form, "BrickPicked", "rcx");
            Settle();
            Check((string)Field(form, "screen") == "code", "RCX opens the code screen");
            Check(!Shown("nav") && !Shown("status"), "the code screen has its own bars");
            Check(Shown("bottom-bar"), "bottom bar");
            // the app icon: turquoise frame, white face, green play button
            using (Bitmap icon = BrickIcon.Bitmap(512))
            {
                Check(icon.GetPixel(76, 256).ToArgb() == Color.FromArgb(20, 200, 180).ToArgb(), "icon frame is turquoise");
                Check(icon.GetPixel(140, 140).ToArgb() == Color.FromArgb(244, 246, 248).ToArgb(), "icon face is white");
                Check(icon.GetPixel(350, 362).ToArgb() == Color.FromArgb(0, 176, 68).ToArgb(), "icon has the play button");
            }
            Check(Fonts.HasOrbitron, "Orbitron is loaded");

            // someone who closed the console before keeps it closed
            string saved = (string)typeof(MainForm).GetProperty("SettingsPath",
                BindingFlags.NonPublic | BindingFlags.Instance).GetValue(form, null);
            if (System.IO.File.Exists(saved) && System.IO.File.ReadAllText(saved).Contains("console=0"))
                Click("console-toggle");
            Check(Shown("console"), "console open by default");
            Click("console-toggle");
            Check(!Shown("console"), "console closes");
            Check(Shown("console-toggle"), "its tab stays");
            Click("console-toggle");
            Check(Shown("console"), "console opens again");

            Check(W("run") != null && W("run").Enabled, "run ready");
            Check(W("download") != null && W("download").Enabled, "download ready");
            Check(W("stop") != null && !W("stop").Enabled, "stop waits");
            Check(Shown("slot"), "program slot for the RCX");

            Click("tools-button");
            Check(Shown("tools-panel"), "tools panel opens");
            Has("tools-panel", "Remote", "VLL", "Watch", "Datalog", "Firmware…", "Test brick", "Test tools",
                "Run program", "Clear brick", "IR near", "IR far");
            Click("settings-button");
            Check(Shown("settings-panel") && !Shown("tools-panel"), "one panel at a time");
            Click("settings-button");
            Check(!Shown("settings-panel"), "the button closes its panel");
            Click("brick-button");
            Check(Shown("brick-panel"), "brick status panel");
            Call(form, "ClosePanels");
            Check(!Shown("brick-panel"), "panels close");

            Form remote = Tool("Remote");
            if (remote != null)
            {
                Check(Tint(Button(remote, "Stop")) == Ui.P.Stop, "Remote Stop is red");
                Check(Tint(Button(remote, "▲")) == Ui.P.Green, "Remote arrows are green");
                Check(Tint(Button(remote, "1")) == Color.Empty, "Remote messages are grey");
                remote.Close();
                Settle();
            }
            Form vll = Tool("VLL");
            if (vll != null) { vll.Close(); Settle(); }
            WatchRcx();

            // NXC
            int repainted = 0;
            W("mode-nqc").Invalidated += delegate { repainted++; };
            Click("mode-nxc");
            Check(repainted > 0, "the mode pills repaint when the language changes");
            Check(((DropButton)Field(Field(form, "settings"), "Target")).SelectedItem == "NXT", "NXC picks the NXT");
            Check(!Shown("slot"), "no program slot on the NXT");
            Click("tools-button");
            Has("tools-panel", "NXT Explorer", "NXT Screen", "NXT Watch", "NXT datalog",
                "Stop program", "Test brick", "Test tools");
            Check(Button(W("tools-panel"), "Remote") == null || !Button(W("tools-panel"), "Remote").Visible,
                  "no RCX tools on the NXT");
            Call(form, "ClosePanels");

            Form screen = Tool("NXT Screen");
            if (screen != null)
            {
                Size s = screen.ClientSize;
                for (int i = 0; i < 4; i++)
                    Check(NxtScreenForm.KeyAt(s, NxtScreenForm.KeyCentre(s, i)) == i + 1, "screen key " + (i + 1));
                Check(NxtScreenForm.KeyAt(s, new Point(3, 3)) == 0, "no key in the corner");
                screen.Close();
                Settle();
            }
            WatchNxt();
            Form explorer = Tool("NXT Explorer");
            if (explorer != null)
            {
                Check(Tint(Button(explorer, "Delete")) == Ui.P.Stop, "Delete is red");
                Check(Tint(Button(explorer, "Save to computer…")) == Ui.P.Blue, "Save is blue");
                explorer.Close();
                Settle();
            }

            Click("mode-nqc");
            Check(Shown("slot"), "back to the RCX");

            Check(Tint(W("download")) == Ui.P.Blue, "Download is blue");
            Check(Tint(W("run")) == Ui.P.Green, "Run is green");

            Click("new-program");
            Check(!(bool)Field(form, "dirty"), "a new program is not dirty");

            // Spanish reaches the panels
            ((DropButton)Field(form, "langDd")).Select(1, true);
            Settle();
            Has("tools-panel", "Ejecutar programa");
            ((DropButton)Field(form, "langDd")).Select(0, true);
            Settle();

            // the smallest window still holds everything
            form.ClientSize = new Size(1000, 600);
            Settle();
            Check(W("editor") != null && W("editor").Height >= 200, "editor keeps room");
            Click("settings-button");
            Control p = W("settings-panel");
            Check(p != null && p.Left >= 0 && p.Bottom <= form.ClientSize.Height, "settings fit a small window");
            Call(form, "ClosePanels");

            Tabs();
            ForeignFile();
            TowerHint();
            Firmware();
            DatalogButton();

            Click("home-button");
            Check((string)Field(form, "screen") == "home", "the house goes to the dashboard");
            Check(Shown("nav") && Shown("status"), "and its menu comes back");

            Console.WriteLine("FAILS " + fails);
            form.Dispose();
            return fails == 0 ? 0 : 1;
        }
    }
}
