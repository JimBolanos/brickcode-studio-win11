// ---------------------------------------------------------------------------
// The code screen: the bar on top, the bar at the bottom and the panels the
// round buttons over the editor open. The same layout as the Mac / Linux
// edition.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BrickCode
{
    class TopBar : DblPanel
    {
        public readonly FlatButton Home = new FlatButton();
        public readonly FileChip Chip = new FileChip();
        public readonly FlatButton Plus = new FlatButton();
        public readonly FlatButton ModeNqc = new FlatButton();
        public readonly FlatButton ModeNxc = new FlatButton();

        public TopBar()
        {
            Home.Name = "home-button"; Home.Icon = IconKind.Home;
            Chip.Name = "chip";
            Plus.Name = "new-program"; Plus.Icon = IconKind.Plus;
            ModeNqc.Name = "mode-nqc"; ModeNqc.Text = "NQC  •  RCX / Scout";
            ModeNxc.Name = "mode-nxc"; ModeNxc.Text = "NXC  •  NXT";
            ModeNqc.Bare = ModeNxc.Bare = true;
            Controls.AddRange(new Control[] { Home, Chip, Plus, ModeNqc, ModeNxc });
        }

        public void Relayout()
        {
            using (Graphics g = CreateGraphics())
            {
                int nxc = ModeNxc.LabelWidth(g), nqc = ModeNqc.LabelWidth(g);
                ModeNxc.SetBounds(Width - 16 - nxc, 15, nxc, 32);
                ModeNqc.SetBounds(ModeNxc.Left - 6 - nqc, 15, nqc, 32);
                int chip = Math.Max(170, Math.Min(Chip.FitWidth(g), ModeNqc.Left - 62 - 62));
                Home.SetBounds(14, 11, 40, 40);
                Chip.SetBounds(64, 11, chip, 40);
                Plus.SetBounds(Chip.Right + 10, 13, 36, 36);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Ui.P.Border))
                e.Graphics.DrawLine(p, 0, Height - 1, Width, Height - 1);
        }
    }

    class BottomBar : DblPanel
    {
        public readonly FlatButton Code = new FlatButton();
        public readonly FlatButton Blocks = new FlatButton();
        public readonly DropButton Slot = new DropButton();
        public readonly FlatButton Download = new FlatButton();
        public readonly FlatButton Stop = new FlatButton();
        public readonly FlatButton Run = new FlatButton();
        public bool NxtMode;

        public BottomBar()
        {
            Name = "bottom-bar";
            Code.Name = "code-seg"; Blocks.Name = "blocks-seg";
            Code.Bare = Blocks.Bare = true;
            Code.Selected = true;
            Slot.Name = "slot";
            for (int i = 1; i <= 5; i++) Slot.Items.Add(i.ToString());
            Download.Name = "download"; Download.Icon = IconKind.Download;
            Stop.Name = "stop"; Stop.Icon = IconKind.Stop;
            Run.Name = "run"; Run.Icon = IconKind.Play;
            Controls.AddRange(new Control[] { Code, Blocks, Slot, Download, Stop, Run });
        }

        Rectangle seg;

        public void Relayout()
        {
            int y = (Height - 50) / 2;
            using (Graphics g = CreateGraphics())
            {
                int a = Math.Max(76, Code.LabelWidth(g)), b = Math.Max(86, Blocks.LabelWidth(g));
                seg = new Rectangle(18, (Height - 40) / 2, a + b + 8, 40);
                Code.SetBounds(seg.X + 4, seg.Y + 4, a, 32);
                Blocks.SetBounds(seg.X + 4 + a, seg.Y + 4, b, 32);
            }
            Run.SetBounds(Width - 18 - 50, y, 50, 50);
            Stop.SetBounds(Run.Left - 12 - 50, y, 50, 50);
            Download.SetBounds(Stop.Left - 12 - 50, y, 50, 50);
            Slot.Visible = !NxtMode;
            Slot.SetBounds(Download.Left - 16 - 70, (Height - 36) / 2, 70, 36);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Dr.Quality(g);
            using (Pen p = new Pen(Palette.Mix(BackColor, Ui.P.Muted, 0.35)))
                g.DrawLine(p, 0, 0, Width, 0);
            using (GraphicsPath path = Dr.Round(seg, seg.Height / 2))
            using (Pen p = new Pen(Palette.Mix(BackColor, Ui.P.Muted, 0.55), 2f))
                g.DrawPath(p, path);
            string label = NxtMode ? "USB" : I18n.T("Program").ToUpper();
            int right = NxtMode ? Download.Left - 16 : Slot.Left - 10;
            Dr.TextRight(g, label, Fonts.O(7.5f), Ui.P.Muted, new Rectangle(right - 150, 0, 150, Height));
        }
    }

    /// A rounded panel that opens over the editor, beside its round button.
    class PopPanel : DblPanel
    {
        public PopPanel() { Visible = false; }

        public void Fit(int w, int h)
        {
            Size = new Size(w, h);
            using (GraphicsPath p = Dr.Round(new Rectangle(0, 0, w, h), 18))
                Region = new Region(p);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Dr.Quality(g);
            using (GraphicsPath path = Dr.Round(new Rectangle(1, 1, Width - 3, Height - 3), 17))
            using (Pen p = new Pen(Palette.Mix(BackColor, Ui.P.Muted, 0.55), 2f))
                g.DrawPath(p, path);
        }

        protected static void Caption(Graphics g, string text, int x, int y, int w)
        {
            Dr.TextLeft(g, text.ToUpper(), Fonts.O(7f), Ui.P.Muted, new Rectangle(x, y, w, 16));
        }
    }

    /// Brick status: what is connected, and what the current language does.
    class BrickPanel : PopPanel
    {
        public readonly FlatButton Tower = new FlatButton();
        public readonly FlatButton Nxt = new FlatButton();
        public string Status = "", Note = "";

        public BrickPanel()
        {
            Name = "brick-panel";
            Controls.Add(Tower);
            Controls.Add(Nxt);
        }

        public void Relayout()
        {
            Fit(300, 172);
            Tower.SetBounds(16, 16, Width - 32, 34);
            Nxt.SetBounds(16, 58, Width - 32, 34);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Dr.TextLeft(g, Status, Ui.B(9f), Ui.P.Fg, new Rectangle(18, 102, Width - 36, 18));
            using (SolidBrush b = new SolidBrush(Ui.P.Muted))
                g.DrawString(Note, Ui.F(8f), b, new RectangleF(16, 126, Width - 30, 40));
        }
    }

    /// The tools of the selected brick. Rebuilt when the language changes.
    class ToolsPanel : PopPanel
    {
        public event EventHandler<SideEventArgs> Picked;
        const int ColW = 200, RowH = 38;
        readonly List<string> titles = new List<string>();

        public ToolsPanel() { Name = "tools-panel"; }

        public void Build(bool nxt)
        {
            while (Controls.Count > 0) Controls[0].Dispose();
            titles.Clear();
            if (nxt)
                Column(0, "NXT tools", "explorer:NXT Explorer", "screen:NXT Screen", "nxtlog:NXT datalog",
                       "stop:Stop program", "testbrick:Test brick", "testtools:Test tools");
            else
            {
                Column(0, "Tools", "remote:Remote", "vll:VLL", "datalog:Datalog", "firmware:Firmware…",
                       "testbrick:Test brick", "testtools:Test tools");
                Column(1, "On the brick", "run:Run program", "clear:Clear brick", "near:IR near", "far:IR far");
            }
            Fit(16 + titles.Count * (ColW + 16), 40 + 6 * (RowH + 8) + 8);
            Invalidate();
        }

        void Column(int col, string title, params string[] tools)
        {
            titles.Add(I18n.T(title));
            for (int i = 0; i < tools.Length; i++)
            {
                string[] t = tools[i].Split(':');
                string id = t[0];
                FlatButton b = new FlatButton();
                b.Text = I18n.T(t[1]);
                b.SetBounds(16 + col * (ColW + 16), 40 + i * (RowH + 8), ColW, RowH);
                b.Click += delegate { if (Picked != null) Picked(this, new SideEventArgs(id)); };
                Controls.Add(b);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            for (int i = 0; i < titles.Count; i++)
                Caption(e.Graphics, titles[i], 18 + i * (ColW + 16), 16, ColW);
        }
    }
}
