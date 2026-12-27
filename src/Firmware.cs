// ---------------------------------------------------------------------------
// The RCX firmware window, the same as on Mac and Linux: choose one of the
// files that come with the app (or another), then watch it go.
// ---------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BrickCode
{
    /// One file to choose, with a radio dot.
    class OptionRow : Control
    {
        public bool Checked;
        public string Title = "", Desc = "", Badge = "";

        public OptionRow()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Dr.Quality(g);
            using (SolidBrush b = new SolidBrush(Ui.P.Bg)) g.FillRectangle(b, ClientRectangle);
            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath path = Dr.Round(r, 10))
            {
                using (SolidBrush b = new SolidBrush(Ui.P.Card)) g.FillPath(b, path);
                using (Pen p = new Pen(Checked ? Color.FromArgb(0xC1, 0, 0x85) : Ui.P.Border, Checked ? 2f : 1f))
                    g.DrawPath(p, path);
            }
            Rectangle dot = new Rectangle(14, Height / 2 - 7, 14, 14);
            using (Pen p = new Pen(Checked ? Ui.P.Accent : Ui.P.Muted, 1.5f)) g.DrawEllipse(p, dot);
            if (Checked)
                using (SolidBrush b = new SolidBrush(Ui.P.Accent))
                    g.FillEllipse(b, dot.X + 3, dot.Y + 3, 8, 8);
            Font title = Ui.B(9.75f), desc = Ui.F(8.75f);      // cached: not disposed
            using (SolidBrush fg = new SolidBrush(Ui.P.Fg))
            using (SolidBrush muted = new SolidBrush(Ui.P.Muted))
            using (SolidBrush green = new SolidBrush(Ui.P.Green))
            {
                g.DrawString(Title, title, fg, 40, 9);
                g.DrawString(Desc, desc, muted, 40, 30);
                if (Badge.Length > 0)
                    g.DrawString(Badge, desc, green, Width - 16 - g.MeasureString(Badge, desc).Width,
                                 Height / 2 - 8);
            }
        }
    }

    class FirmwareForm : Form
    {
        static readonly Regex Chunk = new Regex(@"\[\s*(\d+)%\]\s*chunk\s+(\d+)/(\d+)");

        readonly MainForm owner;
        readonly Label title = new Label(), subtitle = new Label(), error = new Label();
        readonly Label progress = new Label(), eta = new Label(), warn = new Label();
        readonly Panel choose = new Panel(), send = new Panel(), bar = new Panel();
        readonly OptionRow[] options = new OptionRow[3];
        readonly FlatButton cancel = new FlatButton(), install = new FlatButton();
        readonly FlatButton close = new FlatButton(), again = new FlatButton();
        string other, file;
        bool sending, stopped;
        DateTime started;

        public FirmwareForm(MainForm main)
        {
            owner = main;
            Name = "firmware";
            Text = I18n.T("Install RCX firmware");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            KeyPreview = true;
            BackColor = Ui.P.Bg;
            ForeColor = Ui.P.Fg;
            Font = Ui.F(9.75f);
            ClientSize = new Size(560, 442);
            Icon = BrickIcon.WindowIcon();

            title.Name = "fw-title";
            title.Font = Fonts.O(12.5f);
            title.SetBounds(22, 18, 520, 28);
            subtitle.ForeColor = Ui.P.Muted;
            subtitle.SetBounds(24, 50, 512, 40);

            choose.SetBounds(0, 96, 560, 284);
            string[] names = { "firm0328.lgo", "firm0309.lgo", I18n.T("Choose another .lgo file…") };
            string[] notes = { I18n.T("RCX 2.0 · target RCX2"), I18n.T("RCX 1.0 · target RCX"),
                               I18n.T("For example a fast firmware or a newer one") };
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                OptionRow row = options[i] = new OptionRow();
                row.Name = "fw-" + i;
                row.Title = names[i];
                row.Desc = notes[i];
                row.SetBounds(24, i * 62, 512, 56);
                if (i < 2 && !File.Exists(owner.IncludedFirmware(names[i])))
                {
                    row.Desc = I18n.T("not found in the install folder");
                    row.Enabled = false;
                }
                row.Click += delegate { Pick(n); };
                choose.Controls.Add(row);
            }
            options[0].Badge = I18n.T("Recommended");
            Label check = new Label();
            check.Text = "•  " + I18n.T("New batteries in the RCX") + "\n•  " +
                         I18n.T("RCX on, pointing at the tower, close and still");
            check.SetBounds(24, 198, 512, 44);
            error.ForeColor = Ui.P.LogErr;
            error.SetBounds(24, 248, 512, 22);
            choose.Controls.Add(check);
            choose.Controls.Add(error);

            send.SetBounds(0, 96, 560, 284);
            bar.SetBounds(24, 10, 512, 10);
            bar.Paint += PaintBar;
            progress.Name = "fw-progress";
            progress.ForeColor = Ui.P.Muted;
            progress.SetBounds(24, 30, 300, 22);
            eta.ForeColor = Ui.P.Muted;
            eta.TextAlign = ContentAlignment.TopRight;
            eta.SetBounds(324, 30, 212, 22);
            warn.ForeColor = Ui.P.Yellow;
            warn.SetBounds(24, 70, 512, 66);
            send.Controls.Add(bar);
            send.Controls.Add(progress);
            send.Controls.Add(eta);
            send.Controls.Add(warn);

            Button(cancel, "fw-cancel", "Cancel", Color.Empty);
            Button(install, "fw-install", "Install firmware", Ui.P.Accent);
            Button(close, "fw-close", "Close", Color.Empty);
            Button(again, "fw-again", "Try again", Ui.P.Accent);
            install.Click += delegate { Install(); };
            again.Click += delegate { Choose(); };
            close.Click += delegate { Close(); };
            cancel.Click += delegate { if (sending) Stop(); else Close(); };

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(choose);
            Controls.Add(send);
            Pick(options[0].Enabled ? 0 : options[1].Enabled ? 1 : -1);
            Choose();
        }

        void Button(FlatButton b, string name, string text, Color tint)
        {
            b.Name = name;
            b.Text = I18n.T(text);
            b.Tint = tint;
            b.Under = Ui.P.Bg;
            Controls.Add(b);
        }

        /// The buttons that apply, in a row at the bottom right.
        void Row(params FlatButton[] shown)
        {
            foreach (FlatButton b in new FlatButton[] { cancel, install, close, again })
                b.Visible = Array.IndexOf(shown, b) >= 0;
            using (Graphics g = CreateGraphics())
            {
                int x = 536;
                for (int i = shown.Length - 1; i >= 0; i--)
                {
                    int w = shown[i].LabelWidth(g) + 10;
                    shown[i].SetBounds(x - w, 390, w, 36);
                    x -= w + 10;
                }
            }
        }

        void Choose()
        {
            title.Text = I18n.T("Install RCX firmware");
            subtitle.Text = I18n.T("The RCX needs its firmware once, and loses it when the batteries are removed. Choose the file for your brick.");
            error.Text = "";
            send.Visible = false;
            choose.Visible = true;
            Row(cancel, install);
        }

        int Picked
        {
            get { for (int i = 0; i < 3; i++) if (options[i].Checked) return i; return -1; }
        }

        void Pick(int n)
        {
            if (n == 2 && other == null)
            {
                using (OpenFileDialog d = owner.FirmwareDialog())
                {
                    if (d.ShowDialog(this) != DialogResult.OK) return;
                    other = d.FileName;
                    options[2].Desc = Path.GetFileName(other);
                }
            }
            for (int i = 0; i < 3; i++)
            {
                options[i].Checked = i == n;
                options[i].Invalidate();
            }
        }

        void Install()
        {
            int n = Picked;
            string path = n == 0 ? owner.IncludedFirmware("firm0328.lgo")
                        : n == 1 ? owner.IncludedFirmware("firm0309.lgo") : other;
            if (path == null || !File.Exists(path))
            {
                error.Text = I18n.T("That firmware file was not found.");
                return;
            }
            string target = n == 0 ? "RCX2" : n == 1 ? "RCX" : null;

            sending = true;
            stopped = false;
            started = DateTime.Now;
            file = Path.GetFileName(path) + (target == null ? "" : " → " + target);
            title.Text = I18n.T("Installing firmware…");
            subtitle.Text = file;
            progress.Text = I18n.T("Starting…");
            eta.Text = "";
            bar.Tag = 0;
            bar.Invalidate();
            warn.Text = I18n.T("Do not move the RCX. Keep it pointed at the tower until this window says it is done. This takes about 3 to 5 minutes.");
            choose.Visible = false;
            send.Visible = true;
            Row(cancel);

            if (!owner.InstallFirmware(path, target, Line, Done))
            {
                sending = false;
                Choose();
                error.Text = I18n.T("Could not start. See the console.");
            }
        }

        /// A line from the tool; rcx_tool counts the blocks it has sent.
        void Line(string text)
        {
            Match m = Chunk.Match(text);
            if (!sending || !m.Success) return;
            int percent = int.Parse(m.Groups[1].Value);
            int sent = int.Parse(m.Groups[2].Value), total = int.Parse(m.Groups[3].Value);
            bar.Tag = percent;
            bar.Invalidate();
            progress.Text = string.Format(I18n.T("{0}%  ·  block {1} of {2}"), percent, sent, total);
            if (sent < 3) return;
            double left = (DateTime.Now - started).TotalSeconds * (total - sent) / sent;
            eta.Text = left < 60 ? I18n.T("less than a minute left")
                                 : I18n.T("about {0} min left", (int)(left + 30) / 60);
        }

        void Done(bool ok)
        {
            sending = false;
            if (ok)
            {
                title.Text = I18n.T("Firmware installed");
                subtitle.Text = file;
                bar.Tag = 100;
                bar.Invalidate();
                progress.Text = "100%";
                warn.Text = "";
                Row(close);
            }
            else
            {
                title.Text = I18n.T(stopped ? "Firmware stopped" : "Firmware failed");
                subtitle.Text = I18n.T("See the console for the details.");
                warn.Text = I18n.T(stopped
                    ? "Stopped. The RCX may have no firmware now; install it again before using the brick."
                    : "The RCX did not answer. Keep it close to the tower and still, check the batteries, unplug and plug the tower again, and try again.");
                Row(close, again);
            }
            eta.Text = "";
        }

        void Stop()
        {
            stopped = true;
            owner.CancelRun();
        }

        void PaintBar(object o, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (SolidBrush b = new SolidBrush(Ui.P.Field)) g.FillRectangle(b, bar.ClientRectangle);
            int percent = bar.Tag is int ? (int)bar.Tag : 0;
            using (SolidBrush b = new SolidBrush(Ui.P.Accent))
                g.FillRectangle(b, 0, 0, bar.Width * percent / 100, bar.Height);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && !sending) Close();
            base.OnKeyDown(e);
        }

        // never leave the tool sending behind a closed window
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (sending && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Stop();
            }
            base.OnFormClosing(e);
        }
    }
}
