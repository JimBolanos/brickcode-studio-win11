// ---------------------------------------------------------------------------
// Settings panel, Remote window and About window.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace BrickCode
{
    /// A card that lets the owner paint captions on top of it.
    class PaintCard : CardPanel
    {
        public Action<Graphics, PaintCard> Painter;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Painter != null)
            {
                Dr.Quality(e.Graphics);
                Painter(e.Graphics, this);
            }
        }
    }

    // -----------------------------------------------------------------------
    // Settings: target, theme and language on the left; on the right what the
    // USB tower needs and the nqc command line. The NXT needs neither.
    // -----------------------------------------------------------------------
    class SettingsPanel : PopPanel
    {
        public readonly DropButton Target = new DropButton();
        public readonly DropButton ThemeDd = new DropButton();
        public readonly DropButton Lang = new DropButton();

        public readonly EntryBox Firmware = new EntryBox();
        public readonly FlatButton BtnBrowse = new FlatButton();
        public readonly FlatButton BtnSendFw = new FlatButton();

        public readonly EntryBox Port = new EntryBox();
        public readonly FlatButton BtnDetect = new FlatButton();

        public readonly EntryBox Shutoff = new EntryBox();
        public readonly FlatButton BtnMinus = new FlatButton();
        public readonly FlatButton BtnPlus = new FlatButton();
        public readonly FlatButton BtnApply = new FlatButton();

        public readonly EntryBox Cmd = new EntryBox();
        public readonly FlatButton BtnCmdRun = new FlatButton();

        public bool NxtMode;

        const int LeftW = 240, RightX = 16 + LeftW + 22, RightW = 390;
        readonly Control[] rcxOnly;

        public SettingsPanel()
        {
            Name = "settings-panel";
            rcxOnly = new Control[] { Firmware, BtnBrowse, BtnSendFw, Port, BtnDetect, Shutoff,
                                      BtnMinus, BtnPlus, BtnApply, Cmd, BtnCmdRun };
            Controls.AddRange(new Control[] { Target, ThemeDd, Lang });
            Controls.AddRange(rcxOnly);

            for (int i = 0; i < App.Targets.Length; i++) Target.Items.Add(App.Targets[i]);
            Lang.Items.Add("English");
            Lang.Items.Add("Español");

            Shutoff.Box.TextAlign = HorizontalAlignment.Center;
            Shutoff.Text = "15";
        }

        public string TargetNote()
        {
            int i = Target.SelectedIndex;
            if (i < 0 || i >= App.TargetNotes.Length) i = 0;
            return I18n.T(App.TargetNotes[i]);
        }

        public void ApplyTheme()
        {
            BackColor = Ui.P.Card;

            Firmware.ApplyTheme();
            Port.ApplyTheme();
            Shutoff.ApplyTheme();
            Cmd.ApplyTheme();

            Firmware.Placeholder = I18n.T("firmware file (.lgo)");
            Port.Placeholder = I18n.T("empty = let nqc decide  ·  usb for the USB tower, or a COM port");
            Cmd.Placeholder = I18n.T("any nqc arguments, e.g. -firmware firm0328.lgo  ·  -sleep 5  ·  up/down for history");

            BtnBrowse.Text = "…";
            BtnSendFw.Text = I18n.T("Send firmware");
            BtnDetect.Text = I18n.T("Detect");
            BtnMinus.Text = "−";
            BtnPlus.Text = "+";
            BtnApply.Text = I18n.T("Apply");
            BtnCmdRun.Text = I18n.T("Run");

            ThemeDd.Items.Clear();
            ThemeDd.Items.Add(I18n.T("Light"));
            ThemeDd.Items.Add(I18n.T("Dark"));

            Invalidate(true);
        }

        public void Relayout()
        {
            foreach (Control c in rcxOnly) c.Visible = !NxtMode;
            Fit(NxtMode ? 16 + LeftW + 16 : RightX + RightW + 16, 300);

            Target.SetBounds(16, 34, LeftW, 36);
            ThemeDd.SetBounds(16, 122, LeftW, 36);
            Lang.SetBounds(16, 190, LeftW, 36);

            using (Graphics g = CreateGraphics())
            {
                int send = BtnSendFw.LabelWidth(g);
                Firmware.SetBounds(RightX, 34, RightW - 48 - send - 8, 36);
                BtnBrowse.SetBounds(Firmware.Right + 8, 34, 40, 36);
                BtnSendFw.SetBounds(BtnBrowse.Right + 8, 34, send, 36);

                int detect = BtnDetect.LabelWidth(g);
                Port.SetBounds(RightX, 102, RightW - detect - 8, 36);
                BtnDetect.SetBounds(Port.Right + 8, 102, detect, 36);

                Shutoff.SetBounds(RightX, 170, 46, 32);
                BtnMinus.SetBounds(RightX + 52, 170, 32, 32);
                BtnPlus.SetBounds(RightX + 90, 170, 32, 32);
                BtnApply.SetBounds(RightX + 176, 169, BtnApply.LabelWidth(g), 34);

                int run = BtnCmdRun.LabelWidth(g);
                Cmd.SetBounds(RightX + 34, 240, RightW - 34 - run - 8, 40);
                BtnCmdRun.SetBounds(Cmd.Right + 8, 242, run, 36);
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Caption(g, I18n.T("TARGET"), 16, 14, LeftW);
            using (SolidBrush b = new SolidBrush(Ui.P.Muted))
                g.DrawString(TargetNote(), Ui.F(7.75f), b, new RectangleF(16, 72, LeftW, 28));
            Caption(g, I18n.T("EDITOR THEME"), 16, 102, LeftW);
            Caption(g, I18n.T("Language"), 16, 170, LeftW);
            if (NxtMode)
            {
                Dr.TextLeft(g, I18n.T("USB cable: no tower, no port to set."), Ui.F(8f), Ui.P.Muted,
                            new Rectangle(16, 244, LeftW, 32));
                return;
            }
            Caption(g, I18n.T("Firmware file"), RightX, 14, RightW);
            Caption(g, I18n.T("Tower port"), RightX, 82, RightW);
            Caption(g, I18n.T("Auto-shutoff"), RightX, 150, RightW);
            Caption(g, I18n.T("min"), RightX + 130, 178, 40);
            Dr.TextLeft(g, "nqc", Ui.B(9.5f), Ui.P.Fg, new Rectangle(RightX, 240, 32, 40));
        }
    }

    // -----------------------------------------------------------------------
    // Remote: the buttons of the LEGO IR remote, sent with nqc -raw1.
    // -----------------------------------------------------------------------
    class RemoteForm : Form
    {
        readonly MainForm owner;
        bool toggle;

        public RemoteForm(MainForm main)
        {
            owner = main;
            Text = I18n.T("Remote");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Ui.P.Bg;
            ForeColor = Ui.P.Fg;
            Font = Ui.F(9.75f);
            ClientSize = new Size(320, 430);
            Icon = BrickIcon.WindowIcon();

            int y = 14;
            PictureBox logo = new PictureBox();
            logo.Image = BrickIcon.Bitmap(64);
            logo.SizeMode = PictureBoxSizeMode.AutoSize;
            logo.Location = new Point((ClientSize.Width - 64) / 2, y);
            Controls.Add(logo);
            y += 76;

            y = Caption(I18n.T("Message"), y);
            int[] msgMask = { 0x0100, 0x0200, 0x0400 };
            for (int i = 0; i < 3; i++)
                Add(new Rectangle(90 + i * 50, y, 44, 36), (i + 1).ToString(), Color.Empty, msgMask[i], false);
            y += 48;

            string[] names = { "A", "B", "C" };
            int[] fwd = { 0x0800, 0x1000, 0x2000 };
            int[] rev = { 0x4000, 0x8000, 0x0001 };
            for (int i = 0; i < 3; i++)
            {
                int x = 76 + i * 60;
                Add(new Rectangle(x, y, 48, 32), "▲", Ui.P.Green, fwd[i], true);
                Label nl = new Label();
                nl.Text = names[i];
                nl.Font = Ui.B(9.75f);
                nl.ForeColor = Ui.P.Fg;
                nl.TextAlign = ContentAlignment.MiddleCenter;
                nl.SetBounds(x, y + 34, 48, 18);
                Controls.Add(nl);
                Add(new Rectangle(x, y + 54, 48, 32), "▼", Ui.P.Green, rev[i], true);
            }
            y += 100;

            y = Caption(I18n.T("Program"), y);
            for (int i = 0; i < 5; i++)
                Add(new Rectangle(34 + i * 52, y, 46, 36), "P" + (i + 1), Color.Empty, 0x0002 << i, false);
            y += 50;

            Add(new Rectangle(70, y, 84, 36), I18n.T("Stop"), Ui.P.Stop, 0x0040, false);
            Add(new Rectangle(166, y, 84, 36), I18n.T("Sound"), Color.Empty, 0x0080, false);
        }

        int Caption(string text, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = Ui.B(8.25f);
            l.ForeColor = Ui.P.Muted;
            l.SetBounds(18, y, 200, 16);
            Controls.Add(l);
            return y + 20;
        }

        void Add(Rectangle r, string text, Color fill, int mask, bool hold)
        {
            FlatButton b = new FlatButton();
            b.Text = text;
            b.Tint = fill;
            b.Bounds = r;
            if (hold)
            {
                b.MouseDown += delegate { Send(mask); };
                b.MouseUp += delegate { Send(0); };
            }
            else
            {
                b.Click += delegate { Send(mask); };
            }
            Controls.Add(b);
        }

        void Send(int mask)
        {
            string hex = mask.ToString("X4");
            string msg = (toggle ? "DA" : "D2") + hex.Substring(2, 2) + hex.Substring(0, 2);
            toggle = !toggle;
            owner.RunRemote(msg);
        }
    }

    // -----------------------------------------------------------------------
    // About
    // -----------------------------------------------------------------------
    class AboutForm : Form
    {
        public AboutForm(Form parent)
        {
            Text = I18n.T("About");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Ui.P.Bg;
            ClientSize = new Size(407, 654);
            Icon = BrickIcon.WindowIcon();

            CardPanel card = new CardPanel();
            card.Radius = 14;
            card.FillColor = Ui.P.Card;
            card.SetBounds(14, 16, ClientSize.Width - 28, ClientSize.Height - 32);
            Controls.Add(card);

            int w = card.Width;
            int y = 18;

            PictureBox icon = new PictureBox();
            icon.Image = BrickIcon.Bitmap(88);
            icon.SizeMode = PictureBoxSizeMode.AutoSize;
            icon.BackColor = Color.Transparent;
            icon.Location = new Point((w - 88) / 2, y);
            card.Controls.Add(icon);
            y += 88 + 12;

            y = Center(card, App.Name, Ui.B(15f), Ui.P.Fg, y, 26);
            y = Center(card, I18n.T("Version {0}", App.Version), Ui.F(8.25f), Ui.P.Muted, y + 2, 16);
            y = Center(card, I18n.T("NQC editor  ·  Windows"), Ui.B(10f), Ui.P.Accent, y + 10, 20);
            y = Center(card,
                I18n.T("Write NQC for the RCX, Scout and Spybot, press F5, and the program\ncompiles, downloads and runs on the brick."),
                Ui.F(8.75f), Ui.P.Muted, y + 8, 34);

            PaintCard info = new PaintCard();
            info.Radius = 10;
            info.FillColor = Ui.P.Field;
            info.DrawBorder = false;
            info.SetBounds(16, y + 12, w - 32, 6 * 19 + 20);
            card.Controls.Add(info);

            string[,] rows =
            {
                { I18n.T("Compiler"),     "nqc (RCX / Scout / Spybot)" },
                { I18n.T("NQC targets"),  "RCX2 · RCX · CM · Scout · Spy" },
                { I18n.T("NQC link"),     I18n.T("IR tower (USB / serial)") },
                { I18n.T("Highlighting"), I18n.T("Custom (regex)") },
                { I18n.T("Theme"),        I18n.T("Light · Dark") },
                { "Windows",              "Windows 10 / 11 · .NET Framework" }
            };
            info.Painter = delegate(Graphics g, PaintCard c)
            {
                for (int i = 0; i < rows.GetLength(0); i++)
                {
                    int ry = 10 + i * 19;
                    Dr.TextLeft(g, rows[i, 0], Ui.F(8.25f), Ui.P.Muted,
                                new Rectangle(14, ry, 120, 18));
                    Dr.TextRight(g, rows[i, 1], Ui.B(8.25f), Ui.P.Fg,
                                 new Rectangle(120, ry, c.Width - 134, 18));
                }
            };

            y = info.Bottom + 14;
            y = Center(card, I18n.T("MIT License"), Ui.F(8f), Ui.P.Muted, y, 16);
            y = Link(card, App.GithubShort, App.Github, y + 10);
            y = Link(card, App.RebrickableShort, App.Rebrickable, y + 12);
            y = Center(card, "© 2026 Jim Bolaños", Ui.F(8f), Ui.P.Muted, y + 12, 16);
            y = Center(card,
                I18n.T("Independent project - not affiliated with or endorsed\nby the LEGO Group. LEGO and MINDSTORMS are trademarks\nof the LEGO Group."),
                Ui.F(8f), Ui.P.Muted, y + 10, 48);

            FlatButton close = new FlatButton();
            close.Text = I18n.T("Close");
            close.SetBounds((w - 96) / 2, y + 12, 96, 32);
            close.Click += delegate { Close(); };
            card.Controls.Add(close);

            ClientSize = new Size(ClientSize.Width, close.Bottom + 16 + 32);
            card.Height = ClientSize.Height - 32;
        }

        int Center(Control parent, string text, Font f, Color c, int y, int h)
        {
            Label l = new Label();
            l.AutoSize = false;
            l.Text = text;
            l.Font = f;
            l.ForeColor = c;
            l.BackColor = Color.Transparent;
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.SetBounds(10, y, parent.Width - 20, h);
            parent.Controls.Add(l);
            return y + h;
        }

        int Link(Control parent, string text, string url, int y)
        {
            // A plain Label rather than a LinkLabel: LinkLabel lays its text
            // out on its own and ignores the centring here.
            Label l = new Label();
            l.AutoSize = false;
            l.Text = text;
            l.Font = Ui.F(9.5f, FontStyle.Bold | FontStyle.Underline);
            l.ForeColor = Ui.P.Accent;
            l.BackColor = Color.Transparent;
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.Cursor = Cursors.Hand;
            l.SetBounds(10, y, parent.Width - 20, 20);
            l.Click += delegate
            {
                try { Process.Start(url); }
                catch (Exception) { }
            };
            parent.Controls.Add(l);
            return y + 20;
        }
    }
}
