// ---------------------------------------------------------------------------
// Window chrome: the file tab, the status bar and the console.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BrickCode
{
    // -----------------------------------------------------------------------
    // A "NQC | untitled | x" tab at the top left; the one in front also has the menu
    // -----------------------------------------------------------------------
    class FileChip : Control
    {
        public string FileName = "untitled";
        public string Badge = "NQC";
        public bool Dirty;
        public bool Front = true;
        public event EventHandler MenuRequested, Picked, CloseRequested;

        bool hover;

        /// Where the x is: left of the menu dots on the tab in front.
        public Rectangle CloseRect
        {
            get { return new Rectangle(Width - (Front ? 50 : 32), (Height - 20) / 2, 20, 20); }
        }

        public FileChip()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            EventHandler what = e.Button == MouseButtons.Middle || CloseRect.Contains(e.Location)
                ? CloseRequested : (Front ? MenuRequested : Picked);
            if (what != null) what(this, EventArgs.Empty);
        }

        /// The width that shows the whole name.
        public int FitWidth(Graphics g)
        {
            return (Front ? 118 : 100) + Dr.MeasureWidth(g, FileName + " •", Fonts.O(9f));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Dr.Quality(g);
            Color under = Parent != null ? Parent.BackColor : Ui.P.Darker;
            using (SolidBrush b = new SolidBrush(under))
                g.FillRectangle(b, ClientRectangle);
            using (System.Drawing.Drawing2D.GraphicsPath p =
                       Dr.Round(new Rectangle(1, 1, Width - 3, Height - 3), (Height - 3) / 2))
            {
                if (hover)
                    using (SolidBrush b = new SolidBrush(Palette.Mix(under, Ui.P.Muted, 0.18)))
                        g.FillPath(b, p);
                using (Pen pen = new Pen(Palette.Mix(under, Ui.P.Muted, Front ? 0.55 : 0.25), 2f))
                    g.DrawPath(pen, p);
            }

            Rectangle badge = new Rectangle(11, (Height - 24) / 2, 40, 24);
            Dr.Fill(g, badge, 7, Ui.P.Blue);
            Dr.TextCenter(g, Badge, Fonts.O(7.5f), Color.White, badge);

            // Orbitron only has Latin letters: other names use the plain font
            bool latin = true;
            foreach (char c in FileName) if (c > 0xFF) latin = false;
            Dr.TextLeft(g, FileName + (Dirty ? " •" : ""), latin ? Fonts.O(9f) : Ui.B(9f), Ui.P.Fg,
                        new Rectangle(badge.Right + 10, 0, CloseRect.Left - badge.Right - 12, Height));

            Rectangle x = CloseRect;
            using (Pen pen = new Pen(Ui.P.Muted, 1.6f))
            {
                g.DrawLine(pen, x.X + 6, x.Y + 6, x.Right - 6, x.Bottom - 6);
                g.DrawLine(pen, x.X + 6, x.Bottom - 6, x.Right - 6, x.Y + 6);
            }
            if (Front)
                for (int i = 0; i < 3; i++)
                    Dr.Dot(g, Width - 19, Height / 2 - 6 + i * 6, 3, Ui.P.Muted);
        }
    }

    class SideEventArgs : EventArgs
    {
        public readonly string Id;
        public SideEventArgs(string id) { Id = id; }
    }

    // -----------------------------------------------------------------------
    // Status bar
    // -----------------------------------------------------------------------
    class StatusBarPanel : DblPanel
    {
        public string LeftText = "Ready.";
        public string RightText = "";
        public int Level = 0;      // 0 ok, 1 busy, 2 error

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Dr.Quality(g);
            using (SolidBrush b = new SolidBrush(Ui.P.Bg))
                g.FillRectangle(b, ClientRectangle);

            Color dot = Ui.P.DotOk;
            if (Level == 1) dot = Ui.P.DotBusy;
            else if (Level == 2) dot = Ui.P.DotError;
            Dr.Dot(g, 24, Height / 2, 10, dot);
            Dr.TextLeft(g, LeftText, Ui.F(9.25f), Ui.P.Muted,
                        new Rectangle(38, 0, Width / 2, Height));
            Dr.TextRight(g, RightText, Ui.F(9.25f), Ui.P.Muted,
                         new Rectangle(Width / 2, 0, Width / 2 - 18, Height));
        }
    }

    // -----------------------------------------------------------------------
    // The strip over the console: status on the left, the tab that opens and
    // closes it in the middle, Datalog, its Save buttons and Clear on the right.
    // -----------------------------------------------------------------------
    class ConsoleHead : DblPanel
    {
        public readonly FlatButton Toggle = new FlatButton();
        public readonly FlatButton ClearBtn = new FlatButton();
        public readonly FlatButton DatalogBtn = new FlatButton();    // RCX only
        public readonly FlatButton SaveBtn = new FlatButton();       // datalog downloaded:
        public readonly FlatButton SaveTextBtn = new FlatButton();   // CSV or text
        public string StatusText = "Ready.";
        public int Level;              // 0 ok, 1 busy, 2 error
        bool saving;                   // Visible is false while the strip is hidden

        public ConsoleHead()
        {
            Name = "console-head";
            Toggle.Name = "console-toggle";
            Toggle.Icon = IconKind.Console;
            DatalogBtn.Name = "datalog-read";
            SaveBtn.Name = "save-csv";
            SaveTextBtn.Name = "save-text";
            SaveBtn.Visible = SaveTextBtn.Visible = false;
            Controls.Add(Toggle);
            Controls.Add(DatalogBtn);
            Controls.Add(SaveBtn);
            Controls.Add(SaveTextBtn);
            Controls.Add(ClearBtn);
        }

        public void Relayout()
        {
            int y = (Height - 30) / 2;
            using (Graphics g = CreateGraphics())
            {
                int clear = Math.Max(72, ClearBtn.LabelWidth(g));
                int save = SaveBtn.LabelWidth(g), text = SaveTextBtn.LabelWidth(g);
                ClearBtn.SetBounds(Width - 16 - clear, y, clear, 30);
                SaveTextBtn.SetBounds(Width - 24 - clear - text, y, text, 30);
                SaveBtn.SetBounds(SaveTextBtn.Left - 8 - save, y, save, 30);
                int log = Math.Max(72, DatalogBtn.LabelWidth(g));
                DatalogBtn.SetBounds((saving ? SaveBtn.Left : ClearBtn.Left) - 8 - log, y, log, 30);
            }
            Toggle.SetBounds((Width - 70) / 2, y - 1, 70, 32);
        }

        public void ShowSave(bool show)
        {
            saving = SaveBtn.Visible = SaveTextBtn.Visible = show;
            MoveButtons();
        }

        public void ShowDatalog(bool show)
        {
            DatalogBtn.Visible = show;
            MoveButtons();
        }

        // Measuring needs a window; before there is one, the form's own layout comes later
        void MoveButtons()
        {
            if (IsHandleCreated) Relayout();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Dr.Quality(g);
            using (Pen p = new Pen(Palette.Mix(BackColor, Ui.P.Muted, 0.35), 2f))
                g.DrawLine(p, 0, 1, Width, 1);
            Color dot = Level == 1 ? Ui.P.DotBusy : Level == 2 ? Ui.P.DotError : Ui.P.DotOk;
            Dr.Dot(g, 20, Height / 2, 10, dot);
            Dr.TextLeft(g, StatusText, Ui.F(9f), Ui.P.Muted,
                        new Rectangle(32, 0, Math.Max(10, Toggle.Left - 40), Height));
        }
    }

    class ConsolePanel : DblPanel
    {
        public readonly LogView Log = new LogView();

        public ConsolePanel()
        {
            Name = "console";
            Padding = new Padding(14, 8, 8, 8);
            Log.Dock = DockStyle.Fill;
            Controls.Add(Log);
        }

        public void ApplyTheme()
        {
            BackColor = Ui.P.Card;
            Log.ApplyTheme();
        }
    }
}
