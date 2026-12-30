// ---------------------------------------------------------------------------
// Watch for the NXT (over its USB cable) and the RCX (through the USB tower):
// what is on each port, live, with the ports where they are on the brick.
//
// nxt_tool.py / rcx_tool.py "watch" prints the raw numbers; this window says
// what they mean. Neither brick can tell which sensor is plugged in, so each
// sensor card has a list to say it; "as it is" reads with whatever is set.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace BrickCode
{
    enum WatchIcon { None, Dial, Bar, Ring, Swatch }

    class WatchReading
    {
        public WatchIcon Icon;
        public double Level;              // degrees, 0..1, on or off, or colour number
        public string Value = "—", Detail = "";
    }

    /// One port: its sensor list (or "Motor"), an icon, the value.
    class WatchCard : Control
    {
        public string Port;
        public bool Motor;
        public DropButton List;           // sensors only
        public WatchReading R = new WatchReading();

        static readonly Color Teal = Color.FromArgb(64, 214, 199);
        static readonly Color[] Colours =
        {
            Color.Black, Color.FromArgb(28, 112, 224), Color.FromArgb(33, 166, 89),
            Color.FromArgb(245, 199, 0), Color.FromArgb(224, 51, 46), Color.White
        };

        public WatchCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Ui.P.Card;          // what the sensor list sits on
        }

        public void Show(WatchReading r) { R = r; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Dr.Quality(g);
            g.Clear(Parent.BackColor);
            using (GraphicsPath p = Dr.Round(new Rectangle(0, 0, Width - 1, Height - 1), 14))
            using (SolidBrush b = new SolidBrush(Ui.P.Card))
                g.FillPath(b, p);

            using (SolidBrush pink = new SolidBrush(Color.FromArgb(244, 97, 159)))
            using (SolidBrush ink = new SolidBrush(Ui.P.Fg))
            using (SolidBrush soft = new SolidBrush(Ui.P.Muted))
            {
                if (Motor) g.DrawString(I18n.T("Motor"), Ui.F(8f), soft, 10, 12);
                g.DrawString(Port, Ui.B(13f), pink, 8, 40);

                int x = 36;
                if (R.Icon != WatchIcon.None) { DrawIcon(g, new Rectangle(34, 44, 36, 40)); x = 76; }
                g.DrawString(R.Value, Ui.B(13f), ink, x - 2, 40);
                g.DrawString(R.Detail, Ui.F(8f), soft, new RectangleF(x, 66, Width - x - 2, 34));
            }
        }

        /// Dial, bar, ring or colour, in the card's little square.
        void DrawIcon(Graphics g, Rectangle box)
        {
            float cx = box.X + box.Width / 2f, cy = box.Y + box.Height / 2f;
            float k = Math.Min(box.Width, box.Height) / 2f - 3;
            RectangleF ring = new RectangleF(cx - k, cy - k, 2 * k, 2 * k);
            using (SolidBrush teal = new SolidBrush(Teal))
            using (Pen line = new Pen(Teal, 4f))
            {
                if (R.Icon == WatchIcon.Dial)
                {
                    using (Pen grey = new Pen(Color.FromArgb(107, 107, 117), 4f)) g.DrawEllipse(grey, ring);
                    double a = (R.Level % 360) * Math.PI / 180;
                    line.StartCap = line.EndCap = LineCap.Round;
                    g.DrawLine(line, cx, cy, cx + (float)Math.Sin(a) * (k - 3), cy - (float)Math.Cos(a) * (k - 3));
                }
                else if (R.Icon == WatchIcon.Bar)
                {
                    float f = (float)Math.Max(0, Math.Min(1, R.Level)) * (box.Height - 2);
                    using (SolidBrush back = new SolidBrush(Color.FromArgb(64, 128, 128, 128)))
                        g.FillRectangle(back, cx - 7, box.Y + 1, 14, box.Height - 2);
                    g.FillRectangle(teal, cx - 7, box.Bottom - 1 - f, 14, f);
                }
                else if (R.Icon == WatchIcon.Ring)
                {
                    g.DrawEllipse(line, ring);
                    if (R.Level != 0) g.FillEllipse(teal, ring);
                }
                else
                {
                    using (SolidBrush c = new SolidBrush(Colours[Math.Max(1, Math.Min(6, (int)R.Level)) - 1]))
                        g.FillEllipse(c, ring);
                    using (Pen edge = new Pen(Color.FromArgb(200, 128, 128, 128))) g.DrawEllipse(edge, ring);
                }
            }
        }
    }

    class WatchForm : Form
    {
        // "as it is" first; the rest is what Watch can set a port to
        static readonly string[] NxtNames =
            { "as it is", "Touch", "Light, lamp on", "Light, lamp off", "Sound", "Ultrasonic", "Color (NXT 2.0)" };
        static readonly string[] NxtSet = { "", "1 32", "5 128", "6 128", "7 128", "11 0", "13 0" };
        static readonly string[] RcxNames =
            { "as it is", "Touch", "Light sensor", "Rotation", "Temperature", "Raw value" };
        static readonly string[] RcxSet = { "", "1 32", "3 128", "4 224", "2 160", "0 0" };

        const int ArtTop = 152, ArtH = 300, Gap = 30;

        readonly MainForm owner;
        readonly bool nxt;
        readonly List<WatchCard> cards = new List<WatchCard>();
        readonly double[] portX;          // where each port is along the brick, 0 to 1
        readonly Label status = new Label();
        readonly Label footer = new Label();
        readonly FlatButton bStop = new FlatButton();
        readonly Timer retry = new Timer();
        bool canStop;
        Process proc;

        public string Status { get { return status.Text; } }
        public string Footer { get { return footer.Text; } }
        public bool CanStop { get { return canStop; } }
        public string ValueOf(string port) { return Card(port).R.Value; }
        public string DetailOf(string port) { return Card(port).R.Detail; }
        WatchCard Card(string port) { return cards.Find(delegate(WatchCard c) { return c.Port == port; }); }

        public WatchForm(MainForm main, bool forNxt)
        {
            owner = main;
            nxt = forNxt;
            Text = nxt ? "Watch · NXT" : "Watch · RCX";
            Name = "watch";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Ui.P.Bg;
            ForeColor = Ui.P.Fg;
            Font = Ui.F(9.75f);
            ClientSize = new Size(820, 592);
            Icon = BrickIcon.WindowIcon();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint, true);

            Label title = new Label();
            title.Text = Text;
            title.Font = Ui.B(12f);
            title.SetBounds(14, 10, 160, 28);
            Controls.Add(title);
            status.ForeColor = Ui.P.Muted;
            status.Font = Ui.F(8.75f);
            status.TextAlign = ContentAlignment.MiddleRight;
            status.SetBounds(180, 4, ClientSize.Width - 194, 40);
            Controls.Add(status);
            footer.ForeColor = Ui.P.Muted;
            footer.Font = Ui.F(8.75f);
            footer.TextAlign = ContentAlignment.MiddleCenter;
            footer.SetBounds(14, ClientSize.Height - 28, ClientSize.Width - 28, 22);
            Controls.Add(footer);
            bStop.Text = I18n.T("Stop it and watch");
            bStop.Tint = Ui.P.Stop;
            bStop.SetBounds(ClientSize.Width - 204, 8, 190, 32);
            bStop.Visible = false;
            bStop.Click += delegate { Send("stop"); };
            Controls.Add(bStop);

            if (nxt)
            {
                portX = new double[] { .21, .41, .60, .18, .39, .61, .82 };
                AddRow(44, true, "A", "B", "C");
                AddRow(ArtTop + ArtH + 4, false, "1", "2", "3", "4");
            }
            else
            {
                portX = new double[] { .26, .50, .74, .26, .50, .74 };
                AddRow(44, false, "1", "2", "3");
                AddRow(ArtTop + ArtH + 4, true, "A", "B", "C");
            }

            retry.Interval = 2000;
            retry.Tick += delegate { retry.Stop(); Start(); };
            Shown += delegate { Start(); };
            FormClosing += delegate { Stop(); owner.Enabled = true; };
        }

        void AddRow(int top, bool motors, params string[] ports)
        {
            int w = (ClientSize.Width - 28 - 12 * (ports.Length - 1)) / ports.Length;
            for (int i = 0; i < ports.Length; i++)
            {
                WatchCard c = new WatchCard();
                c.Port = ports[i];
                c.Motor = motors;
                c.SetBounds(14 + i * (w + 12), top, w, 104);
                if (!motors) c.List = SensorList(c, int.Parse(ports[i]) - 1);
                cards.Add(c);
                Controls.Add(c);
            }
        }

        DropButton SensorList(WatchCard card, int port)
        {
            DropButton list = new DropButton();
            list.Name = "watch-type-" + card.Port;
            list.FontSize = 7f;
            foreach (string name in nxt ? NxtNames : RcxNames) list.Items.Add(I18n.T(name));
            list.SetBounds(6, 6, card.Width - 12, 28);
            list.SelectionChanged += delegate
            {
                Send(TypeCommand(port, list.SelectedIndex));
                card.Show(new WatchReading());
            };
            card.Controls.Add(list);
            return list;
        }

        string TypeCommand(int port, int choice)
        {
            return choice == 0 ? "" : "type " + port + " " + (nxt ? NxtSet : RcxSet)[choice];
        }

        // ---- the tool ------------------------------------------------------
        void Start()
        {
            if (IsDisposed || (proc != null && !proc.HasExited)) return;
            if (!nxt && owner.SerialTower())
            {
                Say("Watch needs the USB tower. It does not read through a serial tower yet.");
                return;
            }
            ProcessStartInfo psi = owner.ToolPsi(nxt, true, new string[] { "watch" });
            if (psi == null) { Say("Could not start python. Press Test tools."); return; }
            if (proc == null) Say("reading…");       // a retry keeps saying why
            Process p = new Process();
            p.StartInfo = psi;
            p.EnableRaisingEvents = true;
            DataReceivedEventHandler read = delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data != null) Post(delegate { if (proc == p) OnLine(e.Data); });
            };
            p.OutputDataReceived += read;
            p.ErrorDataReceived += read;
            p.Exited += delegate
            {
                // the brick or the tower went away: try again in a moment. proc stays,
                // because its last words may still be on the way
                Post(delegate { if (proc == p) retry.Start(); });
            };
            try
            {
                p.Start();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                proc = p;
            }
            catch (Exception ex) { status.Text = ex.Message; return; }
            foreach (WatchCard c in cards)            // the sensors already chosen
                if (c.List != null) Send(TypeCommand(int.Parse(c.Port) - 1, c.List.SelectedIndex));
        }

        void Post(MethodInvoker what)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(what); }
            catch (Exception) { }
        }

        void Send(string command)
        {
            Process p = proc;
            if (p == null || command.Length == 0) return;
            try { p.StandardInput.WriteLine(command); p.StandardInput.Flush(); }
            catch (Exception) { }
        }

        void Stop()
        {
            retry.Stop();
            Process p = proc;
            proc = null;
            if (p == null) return;
            try
            {
                p.StandardInput.WriteLine("quit");
                p.StandardInput.Flush();
                if (!p.WaitForExit(2500)) p.Kill();
            }
            catch (Exception)
            {
                try { if (!p.HasExited) p.Kill(); } catch (Exception) { }
            }
        }

        // ---- what it says --------------------------------------------------
        void Say(string english) { Say(english, false); }

        void Say(string english, bool offerStop)
        {
            status.Text = I18n.T(english);
            status.Width = ClientSize.Width - 194 - (offerStop ? 200 : 0);
            bStop.Visible = canStop = offerStop;
        }

        internal void OnLine(string line)
        {
            string[] f = line.Trim().Split(' ');
            if (f[0] == "RUNNING")
                Say("A program is running on the NXT. Stop it to watch the ports.", true);
            else if (f[0] == "NOBRICK" || (nxt && line.StartsWith("[ERROR]")))
                Say("NXT not found. Check the USB cable and that it is on.");
            else if (f[0] == "NOREPLY")
                Say("The RCX does not answer. Turn it on and point it at the tower.");
            else if (line.StartsWith("[ERROR] "))
                Say(line.Substring(8));
            else if (f[0] == "DATA")
            {
                int[] n = new int[f.Length - 1];
                for (int i = 0; i < n.Length; i++)
                    if (!int.TryParse(f[i + 1], out n[i])) return;
                if (n.Length != (nxt ? 26 : 10)) return;
                Say("● live");
                if (nxt) ShowNxt(n); else ShowRcx(n);
            }
        }

        void ShowNxt(int[] n)
        {
            SetBattery(n[0]);
            for (int p = 0; p < 3; p++)
                cards[p].Show(NxtMotor(n[1 + 3 * p], n[2 + 3 * p], n[3 + 3 * p]));
            for (int p = 0; p < 4; p++)
            {
                int at = 10 + 4 * p, type = n[at], cm = n[at + 3];
                WatchCard c = cards[3 + p];
                // the ultrasonic has no new answer every time: keep the last one
                if ((type == 10 || type == 11) && cm < 0 && c.R.Icon == WatchIcon.Bar) continue;
                c.Show(NxtInput(type, n[at + 1], n[at + 2], cm));
            }
        }

        void ShowRcx(int[] n)
        {
            for (int p = 0; p < 3; p++)
            {
                cards[p].Show(RcxInput(n[2 * p + 1], n[2 * p]));
                cards[3 + p].Show(RcxMotor(n[6 + p] & 0xFF));
            }
            SetBattery(n[9]);
        }

        void SetBattery(int mv)
        {
            footer.Text = string.Format(CultureInfo.InvariantCulture, I18n.T("Battery {0:0.0} V"), mv / 1000.0);
        }

        static WatchReading Reading(WatchIcon icon, double level, string value, string detail)
        {
            WatchReading r = new WatchReading();
            r.Icon = icon; r.Level = level; r.Value = value; r.Detail = detail;
            return r;
        }

        static WatchReading Touch(bool down)
        {
            return Reading(WatchIcon.Ring, down ? 1 : 0, I18n.T(down ? "Pressed" : "Released"), I18n.T("Touch"));
        }

        static WatchReading NxtInput(int type, int raw, int scaled, int cm)
        {
            if (type == 0) return Reading(WatchIcon.None, 0, "—", I18n.T("choose the sensor"));
            if (type == 1) return Touch(raw < 512);
            if (type >= 5 && type <= 8)
                return Reading(WatchIcon.Bar, scaled / 100.0, scaled + " %", I18n.T(type <= 6 ? "light" : "sound"));
            if (type == 10 || type == 11)
                return cm < 0 || cm >= 255
                    ? Reading(WatchIcon.Bar, 0, "—", I18n.T(cm < 0 ? "distance" : "nothing in range"))
                    : Reading(WatchIcon.Bar, cm / 250.0, cm + " cm", I18n.T("distance"));
            if (type == 13 && scaled >= 1 && scaled <= 6)
            {
                string[] names = { "Black", "Blue", "Green", "Yellow", "Red", "White" };
                return Reading(WatchIcon.Swatch, scaled, I18n.T(names[scaled - 1]), I18n.T("colour"));
            }
            return Reading(WatchIcon.None, 0, scaled.ToString(), I18n.T("raw"));
        }

        static WatchReading NxtMotor(int power, int state, int degrees)
        {
            return Reading(WatchIcon.Dial, degrees, degrees + "°",
                           state != 0 && power != 0 ? I18n.T("power") + " " + power : I18n.T("stopped"));
        }

        static WatchReading RcxInput(int type, int value)
        {
            if (type == 1) return Touch(value == 0 || value == 1 ? value == 1 : value < 512);
            if (type == 2)                        // tenths of a degree
                return Reading(WatchIcon.None, 0, (value / 10.0).ToString("0.0", CultureInfo.InvariantCulture) + "°",
                               I18n.T("Temperature"));
            if (type == 3 && value >= 0 && value <= 100)
                return Reading(WatchIcon.Bar, value / 100.0, value + " %", I18n.T("light"));
            if (type == 4)
                return Reading(WatchIcon.Dial, value * 22.5, value.ToString(), I18n.T("rotation, 16 per turn"));
            return Reading(WatchIcon.None, 0, value.ToString(), I18n.T(type != 0 ? "raw" : "choose the sensor"));
        }

        /// Output status: two bits of on / off / float, one of direction, three of power.
        static WatchReading RcxMotor(int status)
        {
            int mode = (status >> 6) & 3;
            if (mode >= 2)
                return Reading(WatchIcon.Ring, 1, I18n.T("On"),
                    I18n.T((status & 8) != 0 ? "forward" : "reverse") + " · " + I18n.T("power") + " " + (status & 7));
            return Reading(WatchIcon.Ring, 0, I18n.T(mode != 0 ? "Off" : "Float"), I18n.T(mode != 0 ? "brake" : "free"));
        }

        // ---- the brick in the middle ---------------------------------------
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            double x0 = nxt ? Bk.NxtX0 : 32, x1 = nxt ? Bk.NxtX1 : 728;
            double y0 = nxt ? Bk.NxtY0 : 68, y1 = nxt ? Bk.NxtY1 : 1075;
            double bh = ArtH - 2 * Gap, bw = bh * (x1 - x0) / (y1 - y0);
            double cx = ClientSize.Width / 2.0, cy = ArtTop + ArtH / 2.0;

            // a canvas whose size makes the brick exactly bh pixels tall
            int vw = 4000, vh = (int)Math.Round(bh * 272 / (266 * Bk.BkScale));
            Cr cr = new Cr(g, cx - vw / 2.0, cy - vh / 2.0);
            if (nxt) Bk.DrawNxt(cr, vw, vh); else Bk.DrawRcx(cr, vw, vh);

            // a dashed line from every card to its port
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int top = 3;
            using (Pen dash = new Pen(Color.FromArgb(140, 140, 148), 1.5f))
            {
                dash.DashPattern = new float[] { 4, 4 };
                for (int i = 0; i < cards.Count; i++)
                {
                    bool above = i < top;
                    int n = above ? top : cards.Count - top, col = above ? i : i - top;
                    float from = cards[i].Left + cards[i].Width / 2f;
                    float to = (float)(cx - bw / 2 + portX[i] * bw);
                    float start = above ? ArtTop : ArtTop + ArtH;
                    float end = above ? ArtTop + Gap : ArtTop + ArtH - Gap;
                    // the outer ports bend near the brick, so that no two lines cross
                    float bend = start + (end - start) * (col == 0 || col == n - 1 ? 2 : 1) / 3f;
                    g.DrawLines(dash, new PointF[] { new PointF(from, start), new PointF(from, bend),
                                                     new PointF(to, bend), new PointF(to, end) });
                }
            }
        }
    }
}
