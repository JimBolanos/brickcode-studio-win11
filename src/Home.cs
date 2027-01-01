// ---------------------------------------------------------------------------
// The HOME screen (one card per brick, two rows of five), the bottom navigation and the ABOUT
// screen -- the same three things the Apple / Linux edition opens with.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BrickCode
{
    // -----------------------------------------------------------------------
    // Bottom navigation: HOME  CODE  BLOCKS  ABOUT
    // -----------------------------------------------------------------------
    class NavBar : Control
    {
        public static readonly string[] Ids = { "home", "code", "blocks", "about" };
        public string[] Labels = { "HOME", "CODE", "BLOCKS", "ABOUT" };
        public string Active = "home";
        public event EventHandler<SideEventArgs> Picked;

        readonly Rectangle[] boxes = new Rectangle[4];
        int hover = -1;

        public NavBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        int HitTest(Point p)
        {
            for (int i = 0; i < 4; i++) if (boxes[i].Contains(p)) return i;
            return -1;
        }

        /// Where a button was last drawn, so a menu can open right above it.
        public Rectangle BoxOf(string id)
        {
            for (int i = 0; i < 4; i++) if (Ids[i] == id) return boxes[i];
            return Rectangle.Empty;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = HitTest(e.Location);
            if (h != hover) { hover = h; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hover != -1) { hover = -1; Invalidate(); }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int h = HitTest(e.Location);
            if (h >= 0 && Picked != null) Picked(this, new SideEventArgs(Ids[h]));
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Dr.Quality(g);
            using (SolidBrush b = new SolidBrush(Ui.P.Bg))
                g.FillRectangle(b, ClientRectangle);

            Font f = Fonts.O(8.5f);
            int[] w = new int[4];
            int total = 0, gap = 14;
            for (int i = 0; i < 4; i++)
            {
                w[i] = Dr.MeasureWidth(g, Labels[i], f) + 44;
                total += w[i];
            }
            total += gap * 3;
            int x = (Width - total) / 2;
            int h = 44, y = (Height - h) / 2;
            for (int i = 0; i < 4; i++)
            {
                boxes[i] = new Rectangle(x, y, w[i], h);
                bool on = Ids[i] == Active;
                if (on)
                {
                    using (GraphicsPath p = Dr.Round(new Rectangle(x + 1, y + 1, w[i] - 2, h - 2), h / 2))
                    using (Pen pen = new Pen(Color.FromArgb(193, 0, 133), 2f))
                        g.DrawPath(pen, p);
                }
                Color c = on ? Ui.P.Fg : (hover == i ? Ui.P.Fg : Ui.P.Muted);
                Dr.TextCenter(g, Labels[i], f, c, boxes[i]);
                x += w[i] + gap;
            }
        }
    }

    // -----------------------------------------------------------------------
    // HOME: pick the brick you are programming
    // -----------------------------------------------------------------------
    class HomePage : Control
    {
        class Card
        {
            public string Id, Lang, Name, Foot;
            public Action<Cr, int, int> Art;
            public Color[] Cols;
            public double[] Pos;
            public float Angle;        // GDI+ angle: CSS degrees minus 90
            public bool Glow;          // the EV3's dark corner
            public Color Shine;        // the hubs' light in the top right corner
            public Rectangle Box;
        }

        public event EventHandler<SideEventArgs> Picked;
        // the EN / ES switch in the top right corner: 0 English, 1 Spanish
        public event Action<int> LanguagePicked;
        // the "there is a newer version" pill in the top left corner
        public event Action UpdatePicked;
        Rectangle updBox;
        bool updHover;
        readonly Rectangle[] langBox = new Rectangle[2];
        int langHover = -1;
        public string Title = "BrickCode Studio";
        public string Sub = "Pick the brick you are programming";

        readonly List<Card> cards = new List<Card>();
        int hover = -1;

        static Color C(string hex)
        {
            return Color.FromArgb(Convert.ToInt32(hex.Substring(1, 2), 16),
                                  Convert.ToInt32(hex.Substring(3, 2), 16),
                                  Convert.ToInt32(hex.Substring(5, 2), 16));
        }

        public HomePage()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;

            cards.Add(new Card
            {
                Id = "rcx", Lang = "NQC", Name = "RCX", Foot = "USB tower  ·  3 sensors, 3 motors",
                Art = delegate(Cr cr, int w, int h) { Bk.DrawRcx(cr, w, h); },
                Cols = new Color[] { C("#8147D3"), C("#7D3AA6"), C("#82257A"), C("#5A1A47"), C("#3F172E") },
                Pos = new double[] { 0, 0.20, 0.50, 0.80, 1 }, Angle = 165 - 90
            });
            cards.Add(new Card
            {
                Id = "scout", Lang = "NQC", Name = "SCOUT", Foot = "Built-in light sensor  ·  stand-alone",
                Art = delegate(Cr cr, int w, int h) { Bk.DrawScout(cr, w, h); },
                Cols = new Color[] { C("#2F6874"), C("#5A2E5A"), C("#85206B"), C("#7A1753"), C("#511539") },
                Pos = new double[] { 0, 0.14, 0.40, 0.70, 1 }, Angle = 200 - 90
            });
            cards.Add(new Card
            {
                Id = "spy", Lang = "NQC", Name = "SPYBOT", Foot = "Two motors  ·  touch and light",
                Art = delegate(Cr cr, int w, int h) { Bk.DrawSpybot(cr, w, h); },
                Cols = new Color[] { C("#2F62C8"), C("#2C4A93"), C("#3A3566"), C("#2A2350"), C("#1C1A38") },
                Pos = new double[] { 0, 0.24, 0.52, 0.78, 1 }, Angle = 160 - 90, Shine = C("#468CFF")
            });
            cards.Add(new Card
            {
                Id = "nxt", Lang = "NXC", Name = "NXT", Foot = "USB or Bluetooth  ·  encoders",
                Art = delegate(Cr cr, int w, int h) { Bk.DrawNxt(cr, w, h); },
                Cols = new Color[] { C("#0F9D93"), C("#257685"), C("#4A3A5C"), C("#5A1A40"), C("#321528") },
                Pos = new double[] { 0, 0.22, 0.45, 0.68, 1 }, Angle = 175 - 90
            });
            cards.Add(new Card
            {
                Id = "ev3", Lang = "PYBRICKS", Name = "EV3", Foot = "Blocks  ·  USB or Bluetooth",
                Art = delegate(Cr cr, int w, int h) { Bk.DrawEv3(cr, w, h); },
                Cols = new Color[] { C("#1A8C90"), C("#2C4F78"), C("#46397A"), C("#5A34A0"), C("#7243BE") },
                Pos = new double[] { 0, 0.20, 0.42, 0.68, 1 }, Angle = 135 - 90, Glow = true
            });
            // WeDo 2.0 cannot run Pybricks: its own block editor drives it.
            cards.Add(new Card
            {
                Id = "wedo", Lang = "BLOCKS", Name = "WEDO 2.0", Foot = "Hub  ·  runs over Bluetooth",
                Art = delegate(Cr cr, int w, int h) { Bk.DrawWedo(cr, w, h); },
                Cols = new Color[] { C("#3A6FD8"), C("#2F55B0"), C("#2A3D7E"), C("#222C58"), C("#1A1E3C") },
                Pos = new double[] { 0, 0.24, 0.52, 0.78, 1 }, Angle = 160 - 90, Shine = C("#78BEFF")
            });

            // BETA: not tried on real hardware yet.
            cards.Add(new Card
            {
                Id = "duplo", Lang = "CONTROL  ·  BETA", Name = "DUPLO", Foot = "Train 10874  ·  runs over Bluetooth",
                Art = delegate(Cr cr, int w, int h) { Bk.DrawDuplo(cr, w, h); },
                Cols = new Color[] { C("#5CC3DA"), C("#3C8CB0"), C("#2F5C80"), C("#26405E"), C("#201D40") },
                Pos = new double[] { 0, 0.24, 0.52, 0.78, 1 }, Angle = 160 - 90, Shine = C("#B4F0FF")
            });

            // Second row: the Powered Up hubs.
            AddHub("boost", "BOOST", "Move Hub  ·  runs over Bluetooth",
                   delegate(Cr cr, int w, int h) { Bk.DrawBoost(cr, w, h); }, C("#FF8C32"),
                   "#D9682A", "#A04E3A", "#5A3E5E", "#2F2C5C", "#1E1D40");
            AddHub("city", "CITY", "Hub  ·  runs over Bluetooth",
                   delegate(Cr cr, int w, int h) { Bk.DrawCity(cr, w, h); }, C("#FF6E6E"),
                   "#C8343C", "#9C2E47", "#5E2F52", "#352752", "#1F1C3C");
            AddHub("essential", "ESSENTIAL", "SPIKE hub  ·  runs over Bluetooth",
                   delegate(Cr cr, int w, int h) { Bk.DrawEssential(cr, w, h); }, C("#FF6EBE"),
                   "#C2397F", "#93346F", "#533766", "#302A58", "#1E1D40");
            AddHub("technic", "TECHNIC", "Hub  ·  runs over Bluetooth",
                   delegate(Cr cr, int w, int h) { Bk.DrawTechnic(cr, w, h); }, C("#5AD28C"),
                   "#3C8F5A", "#2F6B57", "#34475E", "#2E2C55", "#1F1D3E");
            cards.Add(new Card
            {
                Id = "move", Lang = "BLOCKS  ·  BETA", Name = "MOVE", Foot = "Technic Move  ·  runs over Bluetooth",
                Art = delegate(Cr cr, int w, int h) { Bk.DrawMove(cr, w, h); },
                Cols = new Color[] { C("#7C8794"), C("#4E5B6E"), C("#38425C"), C("#2A2C4C"), C("#1D1C38") },
                Pos = new double[] { 0, 0.24, 0.52, 0.78, 1 }, Angle = 160 - 90, Shine = C("#C8D2DC")
            });
            AddHub("spike", "SPIKE", "Prime  ·  runs over Bluetooth",
                   delegate(Cr cr, int w, int h) { Bk.DrawSpike(cr, w, h); }, C("#FFC814"),
                   "#D9A400", "#A86E10", "#5E3F4E", "#3A2A5C", "#221D40");
            AddHub("inventor", "INVENTOR", "Blocks  ·  runs over Bluetooth",
                   delegate(Cr cr, int w, int h) { Bk.DrawInventor(cr, w, h); }, C("#14C8B4"),
                   "#0E9C8E", "#176F80", "#243F6E", "#2B2A5C", "#1E1D40");
        }

        void AddHub(string id, string name, string foot, Action<Cr, int, int> art, Color shine,
                    params string[] cols)
        {
            Color[] c = new Color[cols.Length];
            for (int i = 0; i < cols.Length; i++) c[i] = C(cols[i]);
            cards.Add(new Card
            {
                Id = id, Lang = "PYBRICKS", Name = name, Foot = foot, Art = art, Shine = shine,
                Cols = c, Pos = new double[] { 0, 0.24, 0.52, 0.78, 1 }, Angle = 160 - 90
            });
        }

        string T(string s) { return I18n.T(s); }

        int HitTest(Point p)
        {
            for (int i = 0; i < cards.Count; i++) if (cards[i].Box.Contains(p)) return i;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = HitTest(e.Location);
            int l = LangAt(e.Location);
            bool u = updBox.Contains(e.Location);
            if (h != hover || l != langHover || u != updHover)
            {
                hover = h; langHover = l; updHover = u;
                Cursor = h >= 0 || l >= 0 || u ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hover != -1 || langHover != -1 || updHover) { hover = -1; langHover = -1; updHover = false; Invalidate(); }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int h = HitTest(e.Location);
            if (h >= 0 && Picked != null) Picked(this, new SideEventArgs(cards[h].Id));
            int l = LangAt(e.Location);
            if (l >= 0 && LanguagePicked != null) LanguagePicked(l);
            if (updBox.Contains(e.Location) && UpdatePicked != null) UpdatePicked();
        }

        int LangAt(Point p)
        {
            for (int i = 0; i < 2; i++) if (langBox[i].Contains(p)) return i;
            return -1;
        }

        void DrawLanguageSwitch(Graphics g)
        {
            const int w = 44, h = 26, pad = 3;
            Rectangle track = new Rectangle(Width - 20 - (w * 2 + pad * 2), 24, w * 2 + pad * 2, h + pad * 2);
            using (GraphicsPath path = Dr.Round(track, track.Height / 2))
            using (SolidBrush b = new SolidBrush(Ui.P.Field))
                g.FillPath(b, path);
            for (int i = 0; i < 2; i++)
            {
                langBox[i] = new Rectangle(track.X + pad + i * w, track.Y + pad, w, h);
                bool on = i == (I18n.Spanish ? 1 : 0);
                if (on)
                    using (GraphicsPath path = Dr.Round(langBox[i], h / 2))
                    using (SolidBrush b = new SolidBrush(Ui.P.Accent))
                        g.FillPath(b, path);
                Dr.TextCenter(g, i == 0 ? "EN" : "ES", Ui.B(8.5f),
                    on ? Color.White : (i == langHover ? Ui.P.Fg : Ui.P.Muted), langBox[i]);
            }
        }

        void DrawUpdateNotice(Graphics g)
        {
            updBox = Rectangle.Empty;
            if (Updates.State != UpdState.Newer) return;
            string text = I18n.T("●  Version {0} available", Updates.Found);
            int w = Dr.MeasureWidth(g, text, Ui.B(8.5f)) + 26;
            updBox = new Rectangle(20, 27, w, 26);
            UpdatePill.Draw(g, updBox, text, updHover);
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Dr.Quality(g);
            using (SolidBrush b = new SolidBrush(Ui.P.Bg))
                g.FillRectangle(b, ClientRectangle);

            // masthead: the logo, then the wordmark
            Font word = Fonts.New(16f);
            string title = Title;
            int tw = Dr.MeasureWidth(g, title, word) + title.Length * 3;
            int total = 38 + 14 + tw;
            int x0 = (Width - total) / 2;
            using (Bitmap logo = BrickIcon.Bitmap(38))
                g.DrawImage(logo, x0, 18, 38, 38);
            using (Font spaced = word)
                DrawSpaced(g, title, spaced, Ui.P.Fg, x0 + 52, 20, 3f);
            Dr.TextCenter(g, T(Sub), Ui.F(9.5f), Ui.P.Muted, new Rectangle(0, 58, Width, 22));
            DrawLanguageSwitch(g);
            DrawUpdateNotice(g);

            // the cards: two rows of seven
            const int cols = 7;
            int rows = (cards.Count + cols - 1) / cols;
            int margin = 20, gap = 14, top = 90, bottom = Height - 8;
            int cw = (Width - margin * 2 - gap * (cols - 1)) / cols;
            int ch = Math.Max(150, (bottom - top - gap * (rows - 1)) / rows);
            for (int i = 0; i < cards.Count; i++)
            {
                Card c = cards[i];
                c.Box = new Rectangle(margin + (i % cols) * (cw + gap), top + (i / cols) * (ch + gap), cw, ch);
                DrawCard(g, c, i == hover);
            }
        }

        static void DrawSpaced(Graphics g, string s, Font f, Color col, int x, int y, float spacing)
        {
            using (SolidBrush b = new SolidBrush(col))
            {
                float cx = x;
                for (int i = 0; i < s.Length; i++)
                {
                    string ch = s.Substring(i, 1);
                    g.DrawString(ch, f, b, cx, y, StringFormat.GenericTypographic);
                    cx += g.MeasureString(ch, f, 1000, StringFormat.GenericTypographic).Width + spacing;
                    if (ch == " ") cx += 2;
                }
            }
        }

        void DrawCard(Graphics g, Card c, bool hot)
        {
            Rectangle r = c.Box;
            using (GraphicsPath path = Dr.Round(r, 22))
            {
                using (LinearGradientBrush lb = new LinearGradientBrush(r, Color.Black, Color.White, c.Angle, false))
                {
                    ColorBlend cb = new ColorBlend(c.Cols.Length);
                    for (int i = 0; i < c.Cols.Length; i++)
                    {
                        cb.Positions[i] = (float)c.Pos[i];
                        cb.Colors[i] = c.Cols[i];
                    }
                    lb.InterpolationColors = cb;
                    g.FillPath(lb, path);
                }

                if (c.Glow)
                {
                    // a dark corner at the bottom left, fading out at 60 %
                    float rad = (float)(Math.Sqrt(r.Width * r.Width + r.Height * r.Height) * 0.6);
                    using (GraphicsPath ring = new GraphicsPath())
                    {
                        ring.AddEllipse(r.Left - rad, r.Bottom - rad, rad * 2, rad * 2);
                        using (PathGradientBrush pb = new PathGradientBrush(ring))
                        {
                            pb.CenterPoint = new PointF(r.Left, r.Bottom);
                            ColorBlend cb = new ColorBlend(2);
                            cb.Positions[0] = 0f; cb.Colors[0] = Color.FromArgb(0, 40, 18, 48);
                            cb.Positions[1] = 1f; cb.Colors[1] = Color.FromArgb(230, 40, 18, 48);
                            pb.InterpolationColors = cb;
                            GraphicsState st = g.Save();
                            g.SetClip(path, CombineMode.Intersect);
                            g.FillPath(pb, path);
                            g.Restore(st);
                        }
                    }
                }

                if (c.Shine.A > 0)
                {
                    // a soft light in the top right corner, gone at 55 %
                    float rad = (float)(Math.Sqrt(r.Width * r.Width + r.Height * r.Height) * 0.55);
                    using (GraphicsPath ring = new GraphicsPath())
                    {
                        ring.AddEllipse(r.Right - rad, r.Top - rad, rad * 2, rad * 2);
                        using (PathGradientBrush pb = new PathGradientBrush(ring))
                        {
                            pb.CenterPoint = new PointF(r.Right, r.Top);
                            pb.CenterColor = Color.FromArgb(84, c.Shine);
                            pb.SurroundColors = new Color[] { Color.FromArgb(0, c.Shine) };
                            GraphicsState st = g.Save();
                            g.SetClip(path, CombineMode.Intersect);
                            g.FillPath(pb, ring);
                            g.Restore(st);
                        }
                    }
                }

                // text
                int pad = r.Width < 215 ? 14 : 20;
                // Short cards (two rows on a laptop screen) tighten their text
                // and give the drawing what is left.
                bool small = r.Height < 250;
                int langY = small ? 9 : 16, nameY = small ? 26 : 38;
                Dr.TextLeft(g, T(c.Lang), Ui.B(small ? 7.5f : 8.5f), Color.FromArgb(204, 255, 255, 255),
                            new Rectangle(r.X + pad, r.Y + langY, r.Width - pad * 2, 18));
                // Seven to a row: on a narrow window a long name shrinks to fit.
                string name = T(c.Name);
                float nameSize = small ? 13f : 16f;
                while (nameSize > 9f)
                {
                    using (Font probe = Fonts.New(nameSize))
                        if (Dr.MeasureWidth(g, name, probe) + name.Length * 2 <= r.Width - pad * 2) break;
                    nameSize -= 1f;
                }
                using (Font nf = Fonts.New(nameSize))
                    DrawSpaced(g, name, nf, Color.White, r.X + pad, r.Y + nameY, 2f);
                int footH = 34;
                Rectangle foot = new Rectangle(r.X + pad, r.Bottom - footH - (small ? 6 : 12), r.Width - pad * 2, footH);
                using (StringFormat sf = new StringFormat())
                using (SolidBrush fb = new SolidBrush(Color.FromArgb(224, 255, 255, 255)))
                {
                    sf.LineAlignment = StringAlignment.Far;
                    g.DrawString(T(c.Foot), Ui.B(small ? 7.5f : 8.5f), fb, foot, sf);
                }

                // the brick
                int artTop = small ? 50 : 72, artBottom = small ? 26 : 40;
                Rectangle art = new Rectangle(r.X + 8, r.Y + artTop, r.Width - 16, r.Height - artTop - artBottom);
                if (art.Width > 20 && art.Height > 20)
                {
                    GraphicsState st = g.Save();
                    g.SetClip(art);
                    Cr cr = new Cr(g, art.X, art.Y);
                    cr.Save();
                    Bk.BkScale = 0.88;
                    c.Art(cr, art.Width, art.Height);
                    cr.Restore();
                    g.Restore(st);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                }

                if (hot)
                    using (Pen pen = new Pen(Color.FromArgb(56, 255, 255, 255), 2.5f))
                        g.DrawPath(pen, path);
            }
        }
    }

    // The outlined pill the update check speaks through, on HOME and About.
    static class UpdatePill
    {
        public static void Draw(Graphics g, Rectangle r, string text, bool hot)
        {
            Color accent = Color.FromArgb(193, 0, 133);
            using (GraphicsPath path = Dr.Round(r, r.Height / 2))
            {
                if (hot)
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(56, accent)))
                        g.FillPath(b, path);
                using (Pen pen = new Pen(accent, 1.2f))
                    g.DrawPath(pen, path);
            }
            Dr.TextCenter(g, text, Ui.B(8.5f), Ui.P.Fg, r);
        }

        // what the About button says
        public static string Label()
        {
            switch (Updates.State)
            {
                case UpdState.Checking: return I18n.T("Checking…");
                case UpdState.Current:  return I18n.T("You have the latest version  ✓");
                case UpdState.Newer:    return I18n.T("Download version {0}  ↗", Updates.Found);
                case UpdState.Failed:   return I18n.T("Couldn't check  ·  try again");
                default:                return I18n.T("Check for updates");
            }
        }
    }

    // -----------------------------------------------------------------------
    // ABOUT
    // -----------------------------------------------------------------------
    class AboutPage : Control
    {
        class Row { public string Title, Desc, Url, Action; public Color Dot; public Rectangle Box; }

        public event EventHandler<SideEventArgs> Action;
        readonly List<Row> docs = new List<Row>();
        readonly List<Row> links = new List<Row>();
        readonly List<Row> chips = new List<Row>();
        int hover = -1;
        List<Row> all = new List<Row>();
        int scrollY, contentH;       // a short window scrolls instead of cutting the page off
        readonly Row updRow = new Row { Action = "update" };   // Check for updates

        const string Guide = "https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/main/docs/USER_GUIDE.en.md";
        const string GuideEs = "https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/main/docs/USER_GUIDE.es.md";
        const string WinRepo = "https://github.com/JimBolanos/brickcode-studio-win11";

        static Color C(string hex)
        {
            return Color.FromArgb(Convert.ToInt32(hex.Substring(1, 2), 16),
                                  Convert.ToInt32(hex.Substring(3, 2), 16),
                                  Convert.ToInt32(hex.Substring(5, 2), 16));
        }

        public AboutPage()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Default;
            BuildRows();
        }

        string GuideUrl(string anchor)
        {
            return (I18n.Spanish ? GuideEs : Guide) + "#" + anchor;
        }

        void BuildRows()
        {
            docs.Clear(); links.Clear(); chips.Clear(); all.Clear();
            docs.Add(new Row { Dot = C("#1E88FF"), Title = "Getting started",
                Desc = "Write a program, press F5, watch it run on the brick.",
                Url = GuideUrl("1-what-is-brickcode-studio") });
            docs.Add(new Row { Dot = C("#FF5CC8"), Title = "Install",
                Desc = "Unzip, install the tower driver, run BrickCodeStudio.exe.", Url = WinRepo });
            docs.Add(new Row { Dot = C("#F5C000"), Title = "Firmware",
                Desc = "Sending firm0328.lgo to an RCX, and when you need to.", Url = GuideUrl("firmware") });
            docs.Add(new Row { Dot = C("#1CC8F0"), Title = "Tools, one by one",
                Desc = "Every tool, and what it does to the brick.",
                Url = GuideUrl("7-tools-one-by-one") });
            docs.Add(new Row { Dot = C("#1DB954"), Title = "Troubleshooting",
                Desc = "The tower, the firmware, and what to try when nothing answers.",
                Url = GuideUrl("9-troubleshooting") });
            docs.Add(new Row { Dot = C("#FF4D4D"), Title = "Block editor",
                Desc = "Drag blocks instead of typing. Programs keep their blocks.", Action = "blocks" });

            docs.Add(new Row { Dot = C("#1CC8F0"), Title = "EV3, BOOST, City, Essential, Technic, SPIKE, Inventor",
                Desc = "Pybricks blocks, sent to the brick over USB or Bluetooth.", Url = WinRepo + "#pybricks-block-editors" });

            links.Add(new Row { Title = "Repository", Desc = "brickcode-studio-win11", Url = WinRepo });
            links.Add(new Row { Title = "Issues & ideas", Desc = "brickcode-studio-win11/issues", Url = WinRepo + "/issues" });
            links.Add(new Row { Title = "NQC reference", Desc = "bricxcc.sourceforge.net/nqc", Url = "https://bricxcc.sourceforge.net/nqc" });
            links.Add(new Row { Title = "NXC guide", Desc = "bricxcc.sourceforge.net/nbc", Url = "https://bricxcc.sourceforge.net/nbc" });

            links.Add(new Row { Title = "Pybricks", Desc = "pybricks.com", Url = "https://pybricks.com" });
            links.Add(new Row { Title = "Pybricks firmware and code", Desc = "code.pybricks.com", Url = "https://code.pybricks.com" });

            chips.Add(new Row { Title = App.GithubShort, Url = App.Github });
            chips.Add(new Row { Title = App.RebrickableShort, Url = App.Rebrickable });

            all.AddRange(docs); all.AddRange(links); all.AddRange(chips);
            all.Add(updRow);
        }

        public void Refresh2() { BuildRows(); Invalidate(); }

        string T(string s) { return I18n.T(s); }

        int HitTest(Point p)
        {
            p = new Point(p.X, p.Y + scrollY);
            for (int i = 0; i < all.Count; i++) if (all[i].Box.Contains(p)) return i;
            return -1;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int max = Math.Max(0, contentH - Height);
            int ny = Math.Max(0, Math.Min(max, scrollY - e.Delta / 2));
            if (ny != scrollY) { scrollY = ny; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            Focus();                    // so the wheel reaches this page
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = HitTest(e.Location);
            if (h != hover) { hover = h; Cursor = h >= 0 ? Cursors.Hand : Cursors.Default; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hover != -1) { hover = -1; Invalidate(); }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int h = HitTest(e.Location);
            if (h < 0) return;
            Row r = all[h];
            if (r.Action != null)
            {
                if (Action != null) Action(this, new SideEventArgs(r.Action));
                return;
            }
            try { Process.Start(r.Url); }
            catch (Exception) { }
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        void Card(Graphics g, Rectangle r)
        {
            Dr.Fill(g, r, 14, Ui.P.Card);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Dr.Quality(g);
            using (SolidBrush b = new SolidBrush(Ui.P.Bg))
                g.FillRectangle(b, ClientRectangle);

            // Row height gives way first when the window is short; then it scrolls.
            int margin = 22, gap = 16, top = 64;
            int rowH = 54;
            int avail = Height - top - 20;
            int need = 44 + docs.Count * (rowH + 8) + gap + 132;
            if (need > avail)
                rowH = Math.Max(46, rowH - (need - avail) / docs.Count);
            int maxScroll = Math.Max(0, contentH - Height);
            if (scrollY > maxScroll) scrollY = maxScroll;
            g.TranslateTransform(0, -scrollY);

            using (Font word = Fonts.New(16f))
            {
                int tw = Dr.MeasureWidth(g, "BrickCode Studio", word) + 16 * 3;
                DrawSpaced(g, "BrickCode Studio", word, Ui.P.Fg, (Width - tw) / 2, 14, 3f);
            }

            int total = Width - margin * 2 - gap * 2;
            int wl = Math.Max(300, (int)(total * 0.29)), wr = Math.Max(260, (int)(total * 0.26)), wm = total - wl - wr;
            int xl = margin, xm = xl + wl + gap, xr = xm + wm + gap;
            Color accent = Color.FromArgb(193, 0, 133);

            // --- left: version, what it uses ---
            string intro = T("Write NQC for the RCX, Scout and Spybot, or NXC for the NXT, press F5, and the program compiles, downloads and runs on the brick.")
                + "\n\n" + T("For the EV3, BOOST, City, Technic Hub, SPIKE and Robot Inventor, build Pybricks programs with blocks and send them over USB or Bluetooth.");
            int introH = TextH(g, intro, Ui.F(8.75f), wl - 40);
            Rectangle c1 = new Rectangle(xl, top, wl, 80 + introH + 16);
            Card(g, c1);
            Dr.TextLeft(g, T("VERSION") + " " + App.Version, Ui.B(8.5f), accent, new Rectangle(c1.X + 20, c1.Y + 18, 110, 18));
            string upd = UpdatePill.Label();
            int uw = Dr.MeasureWidth(g, upd, Ui.B(8.5f)) + 24;
            updRow.Box = new Rectangle(c1.Right - 16 - uw, c1.Y + 15, uw, 24);
            UpdatePill.Draw(g, updRow.Box, upd, hover >= 0 && hover < all.Count && all[hover] == updRow);
            Dr.TextLeft(g, "NQC · NXC · Pybricks", Ui.B(13f), Ui.P.Fg, new Rectangle(c1.X + 20, c1.Y + 40, c1.Width - 40, 28));
            DrawWrapped(g, intro, Ui.F(8.75f), Ui.P.Muted, new Rectangle(c1.X + 20, c1.Y + 72, c1.Width - 40, introH + 4));

            string[,] uses =
            {
                { T("Compilers"), "nqc (NQC)  ·  nbc (NXC)" },
                { T("NQC targets"), "RCX2 · RCX · CM · Scout · Spy" },
                { T("NQC link"), T("IR tower (USB / serial)") },
                { T("NXC link"), T("USB (libusb)") },
                { T("Highlighting"), T("Custom (regex)") },
                { "Pybricks", "EV3 · Powered Up · SPIKE · Inventor" },
                { T("Pybricks link"), "USB · Bluetooth (Chrome / Edge)" },
                { T("Platforms"), "Windows 10 / 11 · WinForms" }
            };
            Rectangle c2 = new Rectangle(xl, c1.Bottom + gap, wl, 44 + uses.GetLength(0) * 23);
            Card(g, c2);
            Dr.TextLeft(g, T("What it uses"), Ui.B(8.25f), Ui.P.Muted, new Rectangle(c2.X + 20, c2.Y + 14, c2.Width - 40, 18));
            for (int i = 0; i < uses.GetLength(0); i++)
            {
                int ry = c2.Y + 38 + i * 23;
                int lw = Dr.MeasureWidth(g, uses[i, 0], Ui.F(8.75f)) + 10;
                Dr.TextLeft(g, uses[i, 0], Ui.F(8.75f), Ui.P.Muted, new Rectangle(c2.X + 20, ry, lw, 22));
                Dr.TextRight(g, uses[i, 1], Ui.B(8.5f), Ui.P.Fg, new Rectangle(c2.X + 20 + lw, ry, c2.Width - 40 - lw, 22));
            }

            // Thanks, in plain sight: the Pybricks editors stand on the work of
            // the Pybricks authors and their community.
            string thanks = T("NQC by Dave Baum · NXC by John Hansen.") + "\n" +
                            T("Pybricks, by Laurens Valk, David Lechner and the Pybricks community: the firmware, the protocol and mpy-cross that the Pybricks editors use. BrickCode never installs or changes the firmware.");
            int thanksH = TextH(g, thanks, Ui.F(8.25f), wl - 40);
            Rectangle ct = new Rectangle(xl, c2.Bottom + gap, wl, 40 + thanksH + 8);
            Card(g, ct);
            Dr.TextLeft(g, T("Thank you"), Ui.B(8.25f), Ui.P.Muted, new Rectangle(ct.X + 20, ct.Y + 14, ct.Width - 40, 18));
            DrawWrapped(g, thanks, Ui.F(8.25f), Ui.P.Muted, new Rectangle(ct.X + 20, ct.Y + 38, ct.Width - 40, thanksH + 6));

            // --- middle: documentation, author ---
            Rectangle c3 = new Rectangle(xm, top, wm, 44 + docs.Count * (rowH + 8));
            Card(g, c3);
            Dr.TextLeft(g, T("Documentation"), Ui.B(8.25f), Ui.P.Muted, new Rectangle(c3.X + 20, c3.Y + 14, c3.Width - 40, 18));
            for (int i = 0; i < docs.Count; i++)
            {
                Row r = docs[i];
                r.Box = new Rectangle(c3.X + 14, c3.Y + 40 + i * (rowH + 8), c3.Width - 28, rowH);
                bool hot = hover == i;
                Dr.Fill(g, r.Box, 10, hot ? Ui.P.Hover(Ui.P.Field, 0.08) : Ui.P.Field);
                Dr.Dot(g, r.Box.X + 22, r.Box.Y + rowH / 2, 12, r.Dot);
                int ty = (rowH - 40) / 2;
                Dr.TextLeft(g, T(r.Title), Ui.B(9.5f), Ui.P.Fg, new Rectangle(r.Box.X + 42, r.Box.Y + ty, r.Box.Width - 80, 20));
                Dr.TextLeft(g, T(r.Desc), Ui.F(8.25f), Ui.P.Muted, new Rectangle(r.Box.X + 42, r.Box.Y + ty + 20, r.Box.Width - 80, 20));
                Dr.TextRight(g, "›", Ui.F(13f), Ui.P.Muted, new Rectangle(r.Box.Right - 36, r.Box.Y, 26, rowH));
            }

            string about = T("Builds and programs LEGO robots as a hobby — RCX, Scout, NXT and Powered Up hubs. Made BrickCode Studio so these classic bricks keep running on modern computers.");
            int aboutH = TextH(g, about, Ui.F(8.25f), wm - 120);
            Rectangle c4 = new Rectangle(xm, c3.Bottom + gap, wm, Math.Max(112, 44 + aboutH + 8 + 22 + 16));
            Card(g, c4);
            using (SolidBrush ab = new SolidBrush(accent))
                g.FillEllipse(ab, c4.X + 22, c4.Y + 24, 62, 62);
            Dr.TextCenter(g, "JB", Ui.B(15f), Color.White, new Rectangle(c4.X + 22, c4.Y + 24, 62, 62));
            Dr.TextLeft(g, "Jim Bolaños", Ui.B(12.5f), Ui.P.Fg, new Rectangle(c4.X + 100, c4.Y + 14, c4.Width - 120, 24));
            DrawWrapped(g, about, Ui.F(8.25f), Ui.P.Muted, new Rectangle(c4.X + 100, c4.Y + 40, c4.Width - 120, aboutH + 4));
            int cx = c4.X + 100;
            for (int i = 0; i < chips.Count; i++)
            {
                Row r = chips[i];
                int w = Dr.MeasureWidth(g, r.Title, Ui.B(8f)) + 22;
                r.Box = new Rectangle(cx, c4.Y + 44 + aboutH + 8, w, 22);
                Dr.Fill(g, r.Box, 8, hover == docs.Count + links.Count + i ? Ui.P.Hover(Ui.P.Field, 0.1) : Ui.P.Field);
                Dr.TextCenter(g, r.Title, Ui.B(8f), Ui.P.Fg, r.Box);
                cx += w + 8;
            }

            // --- right: links, legal ---
            int lrow = 46;
            Rectangle c5 = new Rectangle(xr, top, wr, 44 + links.Count * lrow);
            Card(g, c5);
            Dr.TextLeft(g, T("Links"), Ui.B(8.25f), Ui.P.Muted, new Rectangle(c5.X + 20, c5.Y + 14, c5.Width - 40, 18));
            for (int i = 0; i < links.Count; i++)
            {
                Row r = links[i];
                r.Box = new Rectangle(c5.X + 10, c5.Y + 38 + i * lrow, c5.Width - 20, lrow - 4);
                bool hot = hover == docs.Count + i;
                if (hot) Dr.Fill(g, r.Box, 8, Ui.P.Hover(Ui.P.Card, 0.08));
                Dr.TextLeft(g, T(r.Title), Ui.B(9f), Ui.P.Fg, new Rectangle(r.Box.X + 10, r.Box.Y + 4, r.Box.Width - 40, 18));
                Dr.TextLeft(g, r.Desc, Ui.F(8f), Ui.P.Accent, new Rectangle(r.Box.X + 10, r.Box.Y + 22, r.Box.Width - 40, 18));
                Dr.TextRight(g, "↗", Ui.F(10f), Ui.P.Muted, new Rectangle(r.Box.Right - 30, r.Box.Y, 22, r.Box.Height));
            }

            string credits = T("Blockly 13.5.1, Apache 2.0.\nnqc by Dave Baum · nbc by John Hansen.\nPybricks protocol and mpy-cross by The Pybricks Authors, MIT.");
            string notice = T("Not affiliated with or endorsed by the LEGO Group or by Pybricks. LEGO, MINDSTORMS, RCX, Scout, NXT and EV3 are trademarks of the LEGO Group.");
            int credH = TextH(g, credits, Ui.F(8.25f), wr - 40), noteH = TextH(g, notice, Ui.F(7.5f), wr - 40);
            string beta = T("Move Hub (beta): thanks to Daniele Benedettelli (TechnicMoveHub) and khymerao. DUPLO (beta): node-poweredup, Nathan Kellenicki.");
            int betaH = TextH(g, beta, Ui.F(8.25f), wr - 40);
            Rectangle c6 = new Rectangle(xr, c5.Bottom + gap, wr, 80 + credH + 10 + betaH + 10 + noteH + 16);
            Card(g, c6);
            Dr.TextLeft(g, T("Legal"), Ui.B(8.25f), Ui.P.Muted, new Rectangle(c6.X + 20, c6.Y + 14, c6.Width - 40, 18));
            Dr.TextLeft(g, T("MIT License"), Ui.B(8.75f), Ui.P.Fg, new Rectangle(c6.X + 20, c6.Y + 38, c6.Width - 40, 16));
            Dr.TextLeft(g, "© 2027 Jim Bolaños", Ui.B(8.75f), Ui.P.Fg, new Rectangle(c6.X + 20, c6.Y + 55, c6.Width - 40, 16));
            DrawWrapped(g, credits, Ui.F(8.25f), Ui.P.Muted, new Rectangle(c6.X + 20, c6.Y + 80, c6.Width - 40, credH + 4));
            DrawWrapped(g, beta, Ui.F(8.25f), Ui.P.Muted, new Rectangle(c6.X + 20, c6.Y + 80 + credH + 10, c6.Width - 40, betaH + 4));
            DrawWrapped(g, notice, Ui.F(7.5f), Ui.P.Muted, new Rectangle(c6.X + 20, c6.Y + 80 + credH + betaH + 20, c6.Width - 40, noteH + 4));

            contentH = Math.Max(Math.Max(c4.Bottom, c6.Bottom), ct.Bottom) + 20;
        }

        static int TextH(Graphics g, string s, Font f, int width)
        {
            return (int)Math.Ceiling(g.MeasureString(s, f, Math.Max(20, width)).Height);
        }

        static void DrawWrapped(Graphics g, string s, Font f, Color c, Rectangle r)
        {
            using (SolidBrush b = new SolidBrush(c))
                g.DrawString(s, f, b, r);
        }

        static void DrawSpaced(Graphics g, string s, Font f, Color col, int x, int y, float spacing)
        {
            using (SolidBrush b = new SolidBrush(col))
            {
                float cx = x;
                for (int i = 0; i < s.Length; i++)
                {
                    string ch = s.Substring(i, 1);
                    g.DrawString(ch, f, b, cx, y, StringFormat.GenericTypographic);
                    cx += g.MeasureString(ch, f, 1000, StringFormat.GenericTypographic).Width + spacing;
                    if (ch == " ") cx += 2;
                }
            }
        }
    }
}
