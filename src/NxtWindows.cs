// ---------------------------------------------------------------------------
// The NXT Explorer, the NXT Screen and the VLL window.
//
// None of them touches USB itself: each one starts nxt_tool.py (or rcx_tool.py)
// and reads what it prints, the same way the main window does. The Screen keeps
// one nxt_tool.py running and talks to it through stdin and stdout.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace BrickCode
{
    /// Runs one nxt_tool.py command off the UI thread and hands back its output.
    static class ToolRun
    {
        public static bool Start(MainForm owner, string[] args, Action<List<string>, int> done)
        {
            ProcessStartInfo psi = owner.ToolPsi(true, false, args);
            if (psi == null) return false;
            List<string> lines = new List<string>();
            Process p = new Process();
            p.StartInfo = psi;
            p.EnableRaisingEvents = true;
            p.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data != null) lock (lines) lines.Add(e.Data);
            };
            p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data != null) lock (lines) lines.Add(e.Data);
            };
            p.Exited += delegate
            {
                p.WaitForExit();          // lets the last lines arrive
                int code = p.ExitCode;
                p.Dispose();
                List<string> copy;
                lock (lines) copy = new List<string>(lines);
                owner.BeginInvoke(new MethodInvoker(delegate { done(copy, code); }));
            };
            try
            {
                p.Start();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
            }
            catch (Exception ex)
            {
                owner.LogError(ex.Message);
                return false;
            }
            return true;
        }
    }

    // -----------------------------------------------------------------------
    // Files from the NXT: nxt_tool.py copies them to a temporary folder, the
    // USB cable is free again, and then the person says where they go.
    // -----------------------------------------------------------------------
    static class NxtFetch
    {
        /// pattern: a file name, or "*.csv". `say` gets each line to show.
        public static bool Start(MainForm main, IWin32Window window, string pattern,
                                 Action<string, bool> say, Action finished)
        {
            string temp = Path.Combine(Path.GetTempPath(),
                                       "brickcode-nxt-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            bool started = ToolRun.Start(main, new string[] { "fetch", pattern, temp },
                delegate(List<string> lines, int code)
                {
                    try
                    {
                        if (code != 0) say(string.Join(" ", lines.ToArray()).Trim(), false);
                        string[] files = Directory.GetFiles(temp);
                        if (files.Length == 0 && code == 0)
                            say(I18n.T("There are no .csv files on the NXT."), true);
                        else if (files.Length > 0)
                            Save(window, files, say);
                    }
                    catch (Exception ex) { say(ex.Message, false); }
                    finally
                    {
                        try { Directory.Delete(temp, true); } catch (IOException) { }
                        if (finished != null) finished();
                    }
                });
            if (!started) Directory.Delete(temp);
            return started;
        }

        static void Save(IWin32Window window, string[] files, Action<string, bool> say)
        {
            Form f = window as Form;
            if (f != null && f.IsDisposed) return;
            if (files.Length == 1)
            {
                using (SaveFileDialog d = new SaveFileDialog())
                {
                    d.Title = I18n.T("Save from the NXT");
                    d.FileName = Path.GetFileName(files[0]);
                    d.DefaultExt = Path.GetExtension(files[0]).TrimStart('.');
                    if (d.ShowDialog(window) == DialogResult.OK) Copy(files[0], d.FileName, say);
                }
                return;
            }
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                d.Description = I18n.T("Choose a folder for the NXT files");
                if (d.ShowDialog(window) != DialogResult.OK) return;
                for (int i = 0; i < files.Length; i++)
                    Copy(files[i], NxtFiles.FreePath(d.SelectedPath, Path.GetFileName(files[i])), say);
            }
        }

        static void Copy(string from, string to, Action<string, bool> say)
        {
            File.Copy(from, to, true);    // the save dialog has already asked
            say(I18n.T("Saved from the NXT: {0} ({1} bytes)", to, new FileInfo(to).Length), true);
        }
    }

    // -----------------------------------------------------------------------
    // NXT Explorer: name, firmware, battery and the files on the brick.
    // -----------------------------------------------------------------------
    class NxtExplorerForm : Form
    {
        readonly MainForm owner;
        readonly ListView list = new ListView();
        readonly Label head = new Label();
        readonly Label note = new Label();
        readonly FlatButton bRefresh = new FlatButton();
        readonly FlatButton bRun = new FlatButton();
        readonly FlatButton bSend = new FlatButton();
        readonly FlatButton bDelete = new FlatButton();
        readonly FlatButton bSave = new FlatButton();
        bool busy;

        public NxtExplorerForm(MainForm main)
        {
            owner = main;
            Text = I18n.T("NXT Explorer");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Ui.P.Bg;
            ForeColor = Ui.P.Fg;
            Font = Ui.F(9.75f);
            ClientSize = new Size(460, 518);
            Icon = BrickIcon.WindowIcon();

            head.Font = Ui.B(10f);
            head.ForeColor = Ui.P.Fg;
            head.SetBounds(18, 14, 424, 40);
            head.Text = I18n.T("Not connected");
            Controls.Add(head);

            list.View = View.Details;
            list.HeaderStyle = ColumnHeaderStyle.None;
            list.FullRowSelect = true;
            list.MultiSelect = false;
            list.HideSelection = false;
            list.BorderStyle = BorderStyle.None;
            list.BackColor = Ui.P.Field;
            list.ForeColor = Ui.P.Fg;
            list.Font = Ui.F(10f);
            list.Columns.Add("name", 270);
            list.Columns.Add("size", 130, HorizontalAlignment.Right);
            list.SetBounds(18, 60, 424, 290);
            list.SelectedIndexChanged += delegate { UpdateButtons(); };
            Controls.Add(list);

            note.ForeColor = Ui.P.Muted;
            note.Font = Ui.F(8.75f);
            note.SetBounds(18, 356, 424, 36);
            Controls.Add(note);

            Style(bRefresh, I18n.T("Refresh"), Color.Empty, new Rectangle(18, 400, 100, 40));
            Style(bRun, I18n.T("Run"), Color.Empty, new Rectangle(126, 400, 80, 40));
            Style(bSend, I18n.T("Send file…"), Color.Empty, new Rectangle(214, 400, 120, 40));
            Style(bDelete, I18n.T("Delete"), Ui.P.Stop, new Rectangle(342, 400, 100, 40));
            Style(bSave, I18n.T("Save to computer…"), Ui.P.Blue, new Rectangle(18, 448, 424, 40));
            bRefresh.Click += delegate { Reload(); };
            bSave.Click += delegate { SaveSelected(); };
            bRun.Click += delegate { RunSelected(); };
            bSend.Click += delegate { SendFile(); };
            bDelete.Click += delegate { DeleteSelected(); };
            UpdateButtons();

            Shown += delegate { Reload(); };
        }

        void Style(FlatButton b, string text, Color tint, Rectangle r)
        {
            b.Text = text;
            b.Tint = tint;
            b.Bounds = r;
            Controls.Add(b);
        }

        string Selected()
        {
            return list.SelectedItems.Count == 0 ? null : list.SelectedItems[0].Text;
        }

        void UpdateButtons()
        {
            string n = Selected();
            bool rxe = n != null && n.EndsWith(".rxe", StringComparison.OrdinalIgnoreCase);
            bRefresh.Enabled = !busy;
            bSend.Enabled = !busy;
            bRun.Enabled = !busy && rxe;
            bDelete.Enabled = !busy && n != null;
            bSave.Enabled = !busy && n != null;
        }

        void SetBusy(bool b, string text)
        {
            busy = b;
            if (text != null) note.Text = text;
            UpdateButtons();
        }

        static string After(string line)
        {
            int i = line.IndexOf(':');
            return i < 0 ? line.Trim() : line.Substring(i + 1).Trim();
        }

        static string Errors(List<string> lines)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < lines.Count; i++)
            {
                string t = lines[i].Trim();
                if (t.Length == 0) continue;
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(t);
            }
            return sb.ToString();
        }

        void Reload()
        {
            if (busy) return;
            SetBusy(true, I18n.T("Reading the NXT…"));
            bool ok = ToolRun.Start(owner, new string[] { "info" }, delegate(List<string> lines, int code)
            {
                if (IsDisposed) return;
                if (code != 0)
                {
                    head.Text = I18n.T("Not connected");
                    list.Items.Clear();
                    SetBusy(false, Errors(lines));
                    return;
                }
                string name = "", fw = "", bat = "", free = "";
                for (int i = 0; i < lines.Count; i++)
                {
                    string l = lines[i].Trim();
                    if (l.StartsWith("Name")) name = After(l);
                    else if (l.StartsWith("Firmware")) fw = After(l);
                    else if (l.StartsWith("Battery")) bat = After(l);
                    else if (l.StartsWith("Free")) free = After(l);
                }
                head.Text = name + "\n" + fw + "  ·  " + bat + "  ·  " + free;
                LoadFiles();
            });
            if (!ok) SetBusy(false, I18n.T("Could not start python. Press Test tools."));
        }

        void LoadFiles()
        {
            bool ok = ToolRun.Start(owner, new string[] { "files" }, delegate(List<string> lines, int code)
            {
                if (IsDisposed) return;
                list.Items.Clear();
                int count = 0;
                for (int i = 0; i < lines.Count; i++)
                {
                    int tab = lines[i].IndexOf('\t');
                    if (tab <= 0) continue;
                    long size;
                    if (!long.TryParse(lines[i].Substring(tab + 1).Trim(), out size)) continue;
                    ListViewItem it = new ListViewItem(lines[i].Substring(0, tab));
                    it.SubItems.Add(size.ToString("N0") + " " + I18n.T("bytes"));
                    list.Items.Add(it);
                    count++;
                }
                SetBusy(false, code != 0 ? Errors(lines) : count + " " + I18n.T("file(s)."));
            });
            if (!ok) SetBusy(false, null);
        }

        void SaveSelected()
        {
            string n = Selected();
            if (n == null || busy) return;
            SetBusy(true, I18n.T("Reading the NXT…"));
            string last = "";
            bool ok = NxtFetch.Start(owner, this, n,
                delegate(string text, bool good)
                {
                    last = text;
                    owner.LogNxt(text, good);
                },
                delegate { if (!IsDisposed) SetBusy(false, last); });
            if (!ok) SetBusy(false, null);
        }

        void DeleteSelected()
        {
            string n = Selected();
            if (n == null || busy) return;
            if (MessageBox.Show(this, string.Format(I18n.T("Delete {0} from the NXT?"), n),
                    I18n.T("Delete"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            SetBusy(true, null);
            bool ok = ToolRun.Start(owner, new string[] { "delete", n }, delegate(List<string> lines, int code)
            {
                busy = false;
                if (IsDisposed) return;
                if (code != 0) note.Text = Errors(lines);
                Reload();
            });
            if (!ok) SetBusy(false, null);
        }

        void RunSelected()
        {
            string n = Selected();
            if (n == null || busy) return;
            SetBusy(true, null);
            bool ok = ToolRun.Start(owner, new string[] { "run", n }, delegate(List<string> lines, int code)
            {
                if (IsDisposed) return;
                SetBusy(false, code == 0 ? I18n.T("Running on the brick.") : Errors(lines));
            });
            if (!ok) SetBusy(false, null);
        }

        void SendFile()
        {
            if (busy) return;
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Filter = I18n.T("NXT programs") + " (*.rxe)|*.rxe";
                if (d.ShowDialog(this) != DialogResult.OK) return;
                string path = d.FileName;
                SetBusy(true, I18n.T("Sending…"));
                bool ok = ToolRun.Start(owner, new string[] { "upload", path }, delegate(List<string> lines, int code)
                {
                    busy = false;
                    if (IsDisposed) return;
                    if (code != 0) note.Text = Errors(lines);
                    Reload();
                });
                if (!ok) SetBusy(false, null);
            }
        }
    }

    // -----------------------------------------------------------------------
    // NXT Screen: the brick's display, live, with its four buttons.
    // -----------------------------------------------------------------------
    class NxtScreenForm : Form
    {
        // The keys in the units of the NXT drawing: left, enter, right, exit.
        static readonly RectangleF[] Keys4 =
        {
            new RectangleF(280, 636, 80, 92), new RectangleF(401, 636, 91, 93),
            new RectangleF(531, 636, 80, 92), new RectangleF(400, 767, 91, 62)
        };

        /// Where the drawing lands in a window of this size: scale and origin.
        static double Fit(Size client, out double ox, out double oy)
        {
            int w = client.Width - 40, h = client.Height - 90;
            double s = Math.Min(w / 210.0, h / 272.0) * 266.0 / (Bk.NxtY1 - Bk.NxtY0);
            ox = 20 + w / 2.0 - s * (Bk.NxtX0 + Bk.NxtX1) / 2;
            oy = 10 + h / 2.0 - s * (Bk.NxtY0 + Bk.NxtY1) / 2;
            return s;
        }

        /// The NXT button under a point, 1-4, or 0.
        internal static int KeyAt(Size client, Point p)
        {
            double ox, oy, s = Fit(client, out ox, out oy);
            float x = (float)((p.X - ox) / s), y = (float)((p.Y - oy) / s);
            for (int i = 0; i < 4; i++)
                if (RectangleF.Inflate(Keys4[i], 10, 10).Contains(x, y)) return i + 1;
            return 0;
        }

        internal static Point KeyCentre(Size client, int i)
        {
            double ox, oy, s = Fit(client, out ox, out oy);
            return new Point((int)(ox + s * (Keys4[i].X + Keys4[i].Width / 2)),
                             (int)(oy + s * (Keys4[i].Y + Keys4[i].Height / 2)));
        }

        readonly MainForm owner;
        readonly FlatButton bConnect = new FlatButton();
        readonly Label status = new Label();
        readonly byte[] pixels = new byte[800];
        Process proc;
        int held;
        bool closing;

        public NxtScreenForm(MainForm main)
        {
            owner = main;
            Text = I18n.T("NXT Screen");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Ui.P.Bg;
            Font = Ui.F(9.75f);
            KeyPreview = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint, true);
            ClientSize = new Size(460, 634);
            Icon = BrickIcon.WindowIcon();

            bConnect.Text = I18n.T("Connect");
            bConnect.Tint = Ui.P.Green;
            bConnect.Bounds = new Rectangle(20, ClientSize.Height - 60, 130, 38);
            bConnect.Click += delegate { Connect(); };
            Controls.Add(bConnect);

            status.ForeColor = Ui.P.Muted;
            status.Font = Ui.F(8.75f);
            status.SetBounds(162, ClientSize.Height - 66, ClientSize.Width - 180, 48);
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.Text = I18n.T("Not connected");
            Controls.Add(status);

            Shown += delegate { Connect(); };
            FormClosing += delegate { Disconnect(); };
        }

        void Say(string text)
        {
            if (!IsDisposed) status.Text = text;
        }

        void Connect()
        {
            Disconnect();
            closing = false;
            ProcessStartInfo psi = owner.ToolPsi(true, true, new string[] { "screen" });
            if (psi == null) { Say(I18n.T("Could not start python. Press Test tools.")); return; }
            Process p = new Process();
            p.StartInfo = psi;
            p.EnableRaisingEvents = true;
            p.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data != null) OnLine(e.Data);
            };
            p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data != null && e.Data.Trim().Length > 0) Post(e.Data.Trim());
            };
            p.Exited += delegate
            {
                if (!closing && !IsDisposed)
                    try { BeginInvoke(new MethodInvoker(delegate { if (proc == p) Say(I18n.T("Disconnected. Press Connect.")); })); }
                    catch (Exception) { }
            };
            try
            {
                p.Start();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                proc = p;
                Say(I18n.T("Connecting…"));
            }
            catch (Exception ex)
            {
                Say(ex.Message);
            }
        }

        void Post(string text)
        {
            if (IsDisposed || closing) return;
            try { BeginInvoke(new MethodInvoker(delegate { Say(text); })); }
            catch (Exception) { }
        }

        void OnLine(string line)
        {
            if (line.StartsWith("FRAME ") && line.Length >= 6 + 1600)
            {
                byte[] b = new byte[800];
                for (int i = 0; i < 800; i++)
                    b[i] = Convert.ToByte(line.Substring(6 + i * 2, 2), 16);
                if (IsDisposed || closing) return;
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        Array.Copy(b, pixels, 800);
                        Say(I18n.T("Connected"));
                        Invalidate();
                    }));
                }
                catch (Exception) { }
            }
            else if (line.StartsWith("ERROR "))
                Post(line.Substring(6));
            else if (line.StartsWith("[ERROR]") || line.StartsWith("  [USB]"))
                Post(line.Trim());
        }

        void Disconnect()
        {
            closing = true;
            Process p = proc;
            proc = null;
            if (p == null) return;
            try
            {
                p.StandardInput.WriteLine("quit");
                p.StandardInput.Flush();
                if (!p.WaitForExit(1500)) p.Kill();
            }
            catch (Exception)
            {
                try { if (!p.HasExited) p.Kill(); } catch (Exception) { }
            }
            held = 0;
        }

        void SendCmd(string text)
        {
            Process p = proc;
            if (p == null) return;
            try { p.StandardInput.WriteLine(text); p.StandardInput.Flush(); }
            catch (Exception) { }
        }

        void Press(int btn)
        {
            if (held != 0) return;
            held = btn;
            Invalidate();
            SendCmd("press " + btn);
        }

        void Release()
        {
            if (held == 0) return;
            int b = held;
            held = 0;
            Invalidate();
            SendCmd("release " + b);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int b = KeyAt(ClientSize, e.Location);
            if (b != 0) Press(b);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            Release();
        }

        static int KeyToButton(Keys k)
        {
            if (k == Keys.Left) return 1;
            if (k == Keys.Return) return 2;
            if (k == Keys.Right) return 3;
            if (k == Keys.Escape) return 4;
            return 0;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            int b = KeyToButton(e.KeyCode);
            if (b != 0) { Press(b); e.Handled = true; e.SuppressKeyPress = true; return; }
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (KeyToButton(e.KeyCode) != 0) { Release(); e.Handled = true; return; }
            base.OnKeyUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            double ox, oy, k = Fit(ClientSize, out ox, out oy);

            // the brick as the dashboard draws it, at full size
            int w = ClientSize.Width - 40, h = ClientSize.Height - 90;
            int vw = (int)(w / Bk.BkScale), vh = (int)(h / Bk.BkScale);
            Bk.DrawNxt(new Cr(g, 20 + (w - vw) / 2.0, 10 + (h - vh) / 2.0), vw, vh);

            // the 100 x 64 display, centred on the drawing's screen
            int z = Math.Max(1, (int)(k * 3.65));
            int lx = (int)(ox + 448 * k) - 50 * z, ly = (int)(oy + 414 * k) - 32 * z;
            g.SmoothingMode = SmoothingMode.None;
            using (SolidBrush ink = new SolidBrush(Color.FromArgb(13, 20, 13)))
                for (int y = 0; y < 64; y++)
                    for (int x = 0; x < 100; x++)
                        if (((pixels[(y / 8) * 100 + x] >> (y % 8)) & 1) != 0)
                            g.FillRectangle(ink, lx + x * z, ly + y * z, z, z);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (held == 0) return;                      // darken the pressed key
            RectangleF key = Keys4[held - 1];
            float px = (float)(ox + k * key.X), py = (float)(oy + k * key.Y);
            float pw = (float)(k * key.Width), ph = (float)(k * key.Height);
            using (SolidBrush shade = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
            {
                if (held == 1 || held == 3)             // the arrows point outward
                {
                    // the arrow of the drawing: its tip and its flat end
                    float tip = (float)(ox + k * (held == 1 ? 285 : 606));
                    float back = (float)(ox + k * (held == 1 ? 356 : 535));
                    g.FillPolygon(shade, new PointF[] { new PointF(tip, (float)(oy + k * 682)),
                                                        new PointF(back, py), new PointF(back, py + ph) });
                }
                else g.FillRectangle(shade, px, py, pw, ph);
            }
        }
    }

    // -----------------------------------------------------------------------
    // VLL: the Scout sends a code to a Micro Scout.
    // -----------------------------------------------------------------------
    class VllForm : Form
    {
        readonly MainForm owner;

        public VllForm(MainForm main)
        {
            owner = main;
            Text = I18n.T("VLL (Micro Scout)");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Ui.P.Bg;
            ForeColor = Ui.P.Fg;
            Font = Ui.F(9.75f);
            ClientSize = new Size(330, 230);
            Icon = BrickIcon.WindowIcon();

            Label hint = new Label();
            hint.Text = I18n.T("Point the Scout's light at the Micro Scout.");
            hint.ForeColor = Ui.P.Muted;
            hint.SetBounds(16, 14, 298, 20);
            Controls.Add(hint);

            Add(new Rectangle(94, 48, 64, 38), "▲", Ui.P.Green, 0);
            Add(new Rectangle(172, 48, 64, 38), "▼", Ui.P.Green, 1);

            Label beep = new Label();
            beep.Text = I18n.T("Beep");
            beep.Font = Ui.B(8.25f);
            beep.ForeColor = Ui.P.Muted;
            beep.SetBounds(16, 104, 200, 16);
            Controls.Add(beep);
            for (int i = 0; i < 5; i++)
                Add(new Rectangle(28 + i * 56, 128, 48, 38), (i + 1).ToString(), Color.Empty, 4 + i);
        }

        void Add(Rectangle r, string text, Color fill, int code)
        {
            FlatButton b = new FlatButton();
            b.Text = text;
            b.Tint = fill;
            b.Bounds = r;
            b.Click += delegate { owner.RunVll(code); };
            Controls.Add(b);
        }
    }
}
