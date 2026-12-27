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

        [STAThread]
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
            Has("tools-panel", "Remote", "VLL", "Datalog", "Firmware…", "Test brick", "Test tools",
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

            // NXC
            int repainted = 0;
            W("mode-nqc").Invalidated += delegate { repainted++; };
            Click("mode-nxc");
            Check(repainted > 0, "the mode pills repaint when the language changes");
            Check(((DropButton)Field(Field(form, "settings"), "Target")).SelectedItem == "NXT", "NXC picks the NXT");
            Check(!Shown("slot"), "no program slot on the NXT");
            Click("tools-button");
            Has("tools-panel", "NXT Explorer", "NXT Screen", "NXT datalog", "Stop program",
                "Test brick", "Test tools");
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

            Click("home-button");
            Check((string)Field(form, "screen") == "home", "the house goes to the dashboard");
            Check(Shown("nav") && Shown("status"), "and its menu comes back");

            Console.WriteLine("FAILS " + fails);
            form.Dispose();
            return fails == 0 ? 0 : 1;
        }
    }
}
