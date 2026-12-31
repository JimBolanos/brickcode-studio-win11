// ---------------------------------------------------------------------------
// Main window: layout, actions and the nqc runner.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BrickCode
{
    delegate void DragHandler(object sender, int delta);

    class SplitHandle : Control
    {
        public event DragHandler Dragged;
        bool dragging;
        int startY;

        public SplitHandle()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.HSplit;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            dragging = true;
            startY = Cursor.Position.Y;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!dragging) return;
            int now = Cursor.Position.Y;
            int delta = now - startY;
            if (delta == 0) return;
            startY = now;
            if (Dragged != null) Dragged(this, delta);
        }

        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); dragging = false; }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Dr.Quality(g);
            using (SolidBrush b = new SolidBrush(Ui.P.Bg))
                g.FillRectangle(b, ClientRectangle);
            Rectangle bar = new Rectangle(Width / 2 - 70, Height / 2 - 2, 140, 4);
            Dr.Fill(g, bar, 2, Palette.Mix(Ui.P.Bg, Ui.P.Fg, 0.16));
        }
    }

    partial class MainForm : Form
    {
        // the code screen
        readonly TopBar top = new TopBar();
        readonly BottomBar bottom = new BottomBar();
        readonly ConsoleHead head = new ConsoleHead();
        readonly FlatButton brickBtn = new FlatButton();
        readonly FlatButton toolsBtn = new FlatButton();
        readonly FlatButton gearBtn = new FlatButton();
        readonly BrickPanel brickPanel = new BrickPanel();
        readonly ToolsPanel toolsPanel = new ToolsPanel();
        readonly ToolTip tips = new ToolTip();
        DropButton langDd;
        readonly StatusBarPanel status = new StatusBarPanel();

        // content
        readonly CardPanel editorCard = new CardPanel();
        CodeEditor editor;          // the one of the tab in front
        readonly SplitHandle splitter = new SplitHandle();
        readonly ConsolePanel console = new ConsolePanel();
        // HOME and ABOUT are screens of their own; CODE has its own bars.
        readonly NavBar nav = new NavBar();
        readonly HomePage home = new HomePage();
        readonly AboutPage aboutPage = new AboutPage();
        string screen = "home";

        readonly SettingsPanel settings = new SettingsPanel();

        // state
        string filePath = null;
        bool dirty;
        bool dark;
        bool consoleVisible = true;
        int consoleH = 182;
        readonly List<string> cmdHistory = new List<string>();
        int cmdPos;

        // process
        Process proc;
        readonly Timer watchdog = new Timer();
        bool cancelled;
        List<Step> queue;
        int queueAt;

        static readonly Regex ErrorRe = new Regex(
            @"^(?<file>[^:]+):(?<line>\d+):\s*(?<sev>Error|Warning)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // nbc writes a file and line first, then the message
        static readonly Regex NbcFileRe = new Regex(
            "^File\\s+\"[^\"]*\"\\s*;\\s*line\\s+(?<line>\\d+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        int nbcLine;
        bool nbcErrorShown;

        /// True when the NXT is the target: the program is NXC, nbc compiles it
        /// and nxt_tool.py carries it over the USB cable.
        bool IsNxt
        {
            get { return settings.Target.SelectedItem == "NXT"; }
        }

        bool IsSpy
        {
            get { return settings.Target.SelectedItem == "Spy"; }
        }

        /// The starter program of the brick chosen.
        string SampleCode
        {
            get { return IsNxt ? App.SampleNxt : (IsSpy ? App.SampleSpy : App.Sample); }
        }

        void SelectTarget(string name)
        {
            for (int t = 0; t < App.Targets.Length; t++)
                if (App.Targets[t] == name) { settings.Target.Select(t, true); return; }
        }

        public MainForm()
        {
            Ask = delegate(string q)
            {
                return MessageBox.Show(this, q, App.Name, MessageBoxButtons.YesNoCancel,
                                       MessageBoxIcon.Question);
            };
            Flash = delegate(string path)
            {
                Brick("firmware", path, App.FirmwareTimeoutMs, "Sending firmware…");
                return proc != null;
            };
            SuspendLayout();
            Text = App.Name;
            // 1280 x 800, unless the screen is smaller (a 1366 x 768 laptop):
            // a window taller than the desktop loses its bottom edge.
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            ClientSize = new Size(Math.Min(1280, wa.Width - 20), Math.Min(800, wa.Height - 50));
            MinimumSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            Icon = BrickIcon.WindowIcon();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

            BuildUi();
            LoadSettings();
            ApplyTheme();

            editor.Code = SampleCode;
            editor.Box.ClearUndo();
            dirty = false;
            if (!IsNxt) rcxTarget = settings.Target.SelectedItem;
            UpdateChip();
            RestoreTabs();

            ResumeLayout(false);

            Shown += delegate
            {
                Relayout();
                editor.Highlight();
                CheckTools();
                CheckUpdates(false);
            };
        }

        // -------------------------------------------------------------------
        // Is there a newer version? Asked once at startup and from About. It
        // only says so and offers the download page.
        // -------------------------------------------------------------------
        void CheckUpdates(bool manual)
        {
            if (Updates.State == UpdState.Checking) return;
            Updates.State = UpdState.Checking;
            ShowUpdateState();
            Updates.Ask(App.Version, delegate(string found)
            {
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        Updates.State = Updates.Judge(found, App.Version, manual);
                        if (found != null) Updates.Found = found;
                        ShowUpdateState();
                    });
                }
                catch (InvalidOperationException) { }   // the window was closed meanwhile
            });
        }

        void UpdateClicked()
        {
            if (Updates.State != UpdState.Newer) { CheckUpdates(true); return; }
            try { System.Diagnostics.Process.Start(Updates.DownloadPage); }
            catch (Exception ex) { Log(ex.Message, Ui.P.LogErr, true); }
        }

        void ShowUpdateState()
        {
            home.Invalidate();
            aboutPage.Invalidate();
        }

        // -------------------------------------------------------------------
        // Build
        // -------------------------------------------------------------------
        void BuildUi()
        {
            langDd = settings.Lang;
            Controls.Add(top);
            top.Home.Click += delegate { ShowScreen("home"); };
            top.Plus.Click += delegate { NewFile(); };
            top.MenuRequested += delegate { ShowFileMenu(); };
            top.Picked += delegate(int i) { ClosePanels(); SelectTab(i); };
            top.Closed += delegate(int i) { ClosePanels(); CloseTab(i); };
            top.ModeNqc.Click += delegate { if (IsNxt) SelectTarget("RCX2"); };
            top.ModeNxc.Click += delegate { SelectTarget("NXT"); };

            Controls.Add(bottom);
            bottom.Blocks.Click += delegate { OpenBlockEditor(); };
            bottom.Download.Click += delegate { Compile(false); };
            bottom.Stop.Click += delegate { CancelRun(); };
            bottom.Run.Click += delegate { Compile(true); };

            Controls.Add(editorCard);
            editorCard.Radius = 0;
            editorCard.DrawBorder = false;
            editor = NewEditor();
            editor.Name = "editor";
            Tab first = new Tab();
            first.Editor = editor;
            tabs.Add(first);

            Controls.Add(splitter);
            splitter.Dragged += delegate(object s, int d)
            {
                consoleH = Math.Max(60, Math.Min(ClientSize.Height - 390, consoleH - d));
                Relayout();
            };

            Controls.Add(head);
            Controls.Add(console);
            head.Toggle.Click += delegate { consoleVisible = !consoleVisible; Relayout(); };
            head.ClearBtn.Click += delegate { console.Log.Clear(); };
            head.DatalogBtn.Click += delegate
            {
                // the data has to be seen
                consoleVisible = true;
                Relayout();
                SideAction("datalog");
            };
            head.SaveBtn.Click += delegate { SaveDatalog(false); };
            head.SaveTextBtn.Click += delegate { SaveDatalog(true); };

            // the round buttons float over the editor, each with its panel
            brickBtn.Name = "brick-button"; brickBtn.Icon = IconKind.Brick;
            toolsBtn.Name = "tools-button"; toolsBtn.Icon = IconKind.Tools;
            gearBtn.Name = "settings-button"; gearBtn.Icon = IconKind.Gear;
            foreach (FlatButton b in new FlatButton[] { brickBtn, toolsBtn, gearBtn })
            {
                Controls.Add(b);
                b.Size = new Size(46, 46);
                using (System.Drawing.Drawing2D.GraphicsPath round = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    round.AddEllipse(0, 0, 46, 46);
                    b.Region = new Region(round);
                }
            }
            brickBtn.Click += delegate { TogglePanel(brickPanel, brickBtn); };
            toolsBtn.Click += delegate { TogglePanel(toolsPanel, toolsBtn); };
            gearBtn.Click += delegate { TogglePanel(settings, gearBtn); };
            Controls.Add(brickPanel);
            Controls.Add(toolsPanel);
            Controls.Add(settings);

            brickPanel.Tower.Click += delegate { ClosePanels(); SideAction("tower"); };
            brickPanel.Nxt.Click += delegate { ClosePanels(); SideAction("nxt"); };
            toolsPanel.Picked += delegate(object s, SideEventArgs e)
            {
                string id = e.Id;
                ClosePanels();
                SideAction(id);
            };

            // a click anywhere else puts the panel away
            MouseEventHandler away = delegate { ClosePanels(); };
            top.MouseDown += away;
            bottom.MouseDown += away;
            head.MouseDown += away;
            console.Log.MouseDown += away;

            Controls.Add(home);
            Controls.Add(aboutPage);
            Controls.Add(nav);
            nav.Name = "nav";
            nav.Picked += delegate(object s, SideEventArgs e) { NavClicked(e.Id); };
            home.Picked += delegate(object s, SideEventArgs e) { BrickPicked(e.Id); };
            home.LanguagePicked += delegate(int i) { langDd.Select(i, true); };
            aboutPage.Action += delegate(object s, SideEventArgs e)
            {
                if (e.Id == "update") UpdateClicked(); else NavClicked(e.Id);
            };
            home.UpdatePicked += UpdateClicked;

            langDd.SelectionChanged += delegate
            {
                I18n.Spanish = langDd.SelectedIndex == 1;
                ApplyTheme();
                Relayout();
            };
            settings.Target.SelectionChanged += delegate { TargetChanged(); };
            settings.ThemeDd.SelectionChanged += delegate
            {
                dark = settings.ThemeDd.SelectedIndex == 1;
                ApplyTheme();
                Relayout();
            };
            settings.BtnBrowse.Click += delegate { BrowseFirmware(); };
            settings.BtnSendFw.Click += delegate { SendFirmware(); };
            settings.BtnDetect.Click += delegate { DetectPort(); };
            settings.BtnMinus.Click += delegate { BumpShutoff(-1); };
            settings.BtnPlus.Click += delegate { BumpShutoff(1); };
            settings.BtnApply.Click += delegate { ApplyShutoff(); };
            settings.BtnCmdRun.Click += delegate { RunFreeCommand(); };
            settings.Cmd.Box.KeyDown += CmdKeyDown;

            status.Name = "status";
            Controls.Add(status);

            watchdog.Tick += delegate
            {
                watchdog.Stop();
                if (proc != null && !proc.HasExited)
                {
                    Log(I18n.T("No answer in time. Stopping the command."), Ui.P.LogErr, true);
                    CancelRun();
                }
            };
            SetBusy(false);
        }

        // -------------------------------------------------------------------
        // Panels
        // -------------------------------------------------------------------
        void TogglePanel(PopPanel panel, FlatButton button)
        {
            bool show = !panel.Visible;
            ClosePanels();
            if (!show) return;
            panel.Visible = true;
            button.Selected = true;
            PlacePanels();
            panel.BringToFront();
        }

        void ClosePanels()
        {
            brickPanel.Visible = toolsPanel.Visible = settings.Visible = false;
            foreach (FlatButton b in new FlatButton[] { brickBtn, toolsBtn, gearBtn })
                b.Selected = false;
        }

        /// Beside its button, and clear of the bottom bar.
        void PlacePanels()
        {
            brickPanel.Relayout();
            settings.Relayout();
            PopPanel[] panels = { brickPanel, toolsPanel, settings };
            FlatButton[] buttons = { brickBtn, toolsBtn, gearBtn };
            for (int i = 0; i < 3; i++)
            {
                int x = Math.Max(8, buttons[i].Left - 10 - panels[i].Width);
                int y = Math.Min(buttons[i].Top, bottom.Top - 8 - panels[i].Height);
                panels[i].Location = new Point(x, Math.Max(top.Bottom + 4, y));
            }
        }

        // -------------------------------------------------------------------
        // Theme and text
        // -------------------------------------------------------------------
        void ApplyTheme()
        {
            Ui.P = Palette.Make(dark);
            BackColor = Ui.P.Bg;

            top.BackColor = bottom.BackColor = head.BackColor = splitter.BackColor = Ui.P.Darker;
            status.BackColor = Ui.P.Bg;
            editorCard.FillColor = Ui.P.EditorBg;
            foreach (FlatButton b in new FlatButton[] { brickBtn, toolsBtn, gearBtn })
                b.Under = Ui.P.EditorBg;
            brickPanel.BackColor = toolsPanel.BackColor = Ui.P.Card;

            bottom.Download.Tint = Ui.P.Blue;
            bottom.Run.Tint = Ui.P.Green;
            bottom.Code.Text = I18n.T("CODE");
            bottom.Blocks.Text = I18n.T("BLOCKS");

            tips.SetToolTip(top.Home, I18n.T("Home"));
            tips.SetToolTip(top.Plus, I18n.T("New program"));
            tips.SetToolTip(brickBtn, I18n.T("Brick status"));
            tips.SetToolTip(toolsBtn, I18n.T("Tools"));
            tips.SetToolTip(gearBtn, I18n.T("Settings"));
            tips.SetToolTip(head.Toggle, I18n.T("Show / hide the console"));
            tips.SetToolTip(bottom.Download, I18n.T("Download"));
            tips.SetToolTip(bottom.Stop, I18n.T("Stop"));
            tips.SetToolTip(bottom.Run, I18n.T("Run  (F5)"));

            nav.Labels = new string[] { I18n.T("HOME"), I18n.T("CODE"), I18n.T("BLOCKS"), I18n.T("ABOUT") };
            nav.Invalidate();
            home.Invalidate();
            aboutPage.Refresh2();

            brickPanel.Tower.Text = I18n.T("RCX tower");
            brickPanel.Nxt.Text = I18n.T("NXT");
            brickPanel.Status = I18n.T(brickKey);
            head.ClearBtn.Text = I18n.T("Clear");
            head.DatalogBtn.Text = "Datalog";
            head.SaveBtn.Text = I18n.T("Save CSV…");
            head.SaveTextBtn.Text = I18n.T("Save text…");
            console.ApplyTheme();

            if (string.IsNullOrEmpty(status.LeftText) || status.Level == 0)
                SetStatus(I18n.T("Ready."), 0);

            settings.ApplyTheme();
            settings.ThemeDd.Select(dark ? 1 : 0, false);
            foreach (Tab t in tabs) t.Editor.ApplyTheme();
            UpdateMode();

            Invalidate(true);
        }

        void UpdateMode()
        {
            ClosePanels();
            toolsPanel.Build(IsNxt);
            string target = settings.Target.SelectedItem;
            head.ShowDatalog(target == "RCX2" || target == "RCX");    // only they record one
            settings.NxtMode = bottom.NxtMode = IsNxt;
            top.ModeNqc.Selected = !IsNxt;
            top.ModeNxc.Selected = IsNxt;
            status.RightText = IsNxt
                ? I18n.T("NXC for the NXT  ·  compiled by nbc, sent over USB")
                : I18n.T("NQC for the RCX, Scout and Spybot  ·  compiled and sent by nqc");
            brickPanel.Note = status.RightText;
            status.Invalidate();
            if (IsHandleCreated) Relayout();
            Invalidate(true);
        }

        /// Switching between the RCX and the NXT: an untouched sample program
        /// follows the target, and the status dots start over.
        void TargetChanged()
        {
            if (!IsNxt) rcxTarget = settings.Target.SelectedItem;
            LeaveForeignFile();
            if (filePath == null && !dirty)
            {
                editor.Code = SampleCode;
                dirty = false;
            }
            UpdateChip();
            brickPanel.Tower.Dot = brickPanel.Nxt.Dot = Color.Empty;
            // Choosing the NXT checks that it is there, so the dot is honest at once.
            if (IsNxt && IsHandleCreated && Visible)
                BeginInvoke(new MethodInvoker(delegate
                {
                    // not while a command runs: it would only be told to wait
                    if (IsNxt && (proc == null || proc.HasExited)) TestBrick();
                }));
            brickKey = "No brick connected";
            brickBtn.Dot = Ui.P.Muted;
            brickPanel.Status = I18n.T(brickKey);
            UpdateMode();
        }

        void UpdateChip()
        {
            ShowTabs();
            if (IsHandleCreated) top.Relayout();
            Text = top.Chip.FileName + (dirty ? " •" : "") + "  -  " + App.Name;
        }

        void SetStatus(string text, int level)
        {
            status.LeftText = text;
            status.Level = level;
            status.Invalidate();
            head.StatusText = text;
            head.Level = level;
            head.Invalidate();
        }

        string brickKey = "No brick connected";

        void SetBrick(int level, string text)
        {
            brickKey = text;
            Color light = level == 2 ? Ui.P.DotOk : level == 1 ? Ui.P.DotBusy : Ui.P.Muted;
            brickBtn.Dot = light;
            (IsNxt ? brickPanel.Nxt : brickPanel.Tower).Dot = light;
            brickPanel.Status = I18n.T(text);
            brickBtn.Invalidate();
            brickPanel.Invalidate(true);
        }

        // -------------------------------------------------------------------
        // Layout
        // -------------------------------------------------------------------
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Relayout();
        }

        void Relayout()
        {
            if (ClientSize.Width < 50 || ClientSize.Height < 50) return;
            int W = ClientSize.Width, H = ClientSize.Height;
            const int topH = 62, bottomH = 84, headH = 46, stH = 30, navH = 76;

            // HOME and ABOUT keep the navigation and the status strip.
            bool code = screen == "code";
            // behind the corners of the round buttons and the panels
            BackColor = code ? Ui.P.EditorBg : Ui.P.Bg;
            home.Visible = screen == "home";
            aboutPage.Visible = screen == "about";
            status.Visible = nav.Visible = !code;
            top.Visible = bottom.Visible = head.Visible = editorCard.Visible = code;
            brickBtn.Visible = toolsBtn.Visible = gearBtn.Visible = code;
            console.Visible = splitter.Visible = code && consoleVisible;
            if (!code)
            {
                ClosePanels();
                status.SetBounds(0, H - stH, W, stH);
                nav.SetBounds(0, H - stH - navH, W, navH);
                home.SetBounds(0, 0, W, H - stH - navH);
                aboutPage.SetBounds(0, 0, W, H - stH - navH);
                return;
            }

            top.SetBounds(0, 0, W, topH);
            top.Relayout();
            bottom.SetBounds(0, H - bottomH, W, bottomH);
            bottom.Relayout();

            // the editor keeps 200 pixels, the console takes what was asked
            int ch = consoleVisible ? Math.Max(60, Math.Min(consoleH, bottom.Top - topH - headH - 200)) : 0;
            head.SetBounds(0, bottom.Top - ch - headH, W, headH);
            head.Relayout();
            console.SetBounds(0, head.Bottom, W, ch);
            int eh = head.Top - topH - (consoleVisible ? 5 : 0);
            splitter.SetBounds(0, topH + eh, W, 5);
            editorCard.SetBounds(0, topH, W, eh);
            foreach (Tab t in tabs)
                t.Editor.SetBounds(8, 8, Math.Max(20, W - 12), Math.Max(20, eh - 16));

            // clear of the editor's scroll bar
            FlatButton[] round = { brickBtn, toolsBtn, gearBtn };
            for (int i = 0; i < 3; i++)
            {
                round[i].Location = new Point(W - 26 - 46, topH + 12 + i * 54);
                round[i].BringToFront();
            }
            PlacePanels();
            brickPanel.BringToFront();
            toolsPanel.BringToFront();
            settings.BringToFront();
        }

        // -------------------------------------------------------------------
        // File handling
        // -------------------------------------------------------------------
        void ShowFileMenu()
        {
            ContextMenuStrip m = new ContextMenuStrip();
            BubbleRenderer.Apply(m);
            m.Font = Ui.F(9.75f);
            AddItem(m, I18n.T("New"), delegate { NewFile(); });
            AddItem(m, I18n.T("Open…"), delegate { OpenFile(); });
            AddItem(m, I18n.T("Save"), delegate { Save(false); });
            AddItem(m, I18n.T("Save as…"), delegate { Save(true); });
            m.Items.Add(new ToolStripSeparator());
            AddItem(m, IsNxt ? I18n.T("Block editor (NXT)…") : I18n.T("Block editor…"),
                    delegate { OpenBlockEditor(); });
            AddItem(m, I18n.T("Pybricks block editor (EV3)…"), delegate { OpenPybricksEditor(); });
            AddItem(m, I18n.T("WeDo 2.0 block editor…"), delegate { OpenWedoEditor(); });
            AddItem(m, I18n.T("Move Hub block editor (beta)…"), delegate { OpenMoveEditor(); });
            AddItem(m, I18n.T("DUPLO train control (beta)…"), delegate { OpenDuploControl(); });
            foreach (string[] hub in Hubs)
            {
                string file = hub[1];
                AddItem(m, I18n.T("Pybricks block editor (" + hub[2] + ")…"), delegate { OpenPybricks(file); });
            }
            m.Items.Add(new ToolStripSeparator());
            AddItem(m, I18n.T("Home"), delegate { ShowScreen("home"); });
            AddItem(m, I18n.T("About"), delegate { ShowScreen("about"); });
            m.Show(top.Chip, new Point(0, top.Chip.Height + 2));
        }

        /* The block editor is a single self-contained HTML page that ships
           beside the exe. It opens in the default browser rather than in an
           embedded view: a WebView2 control would mean a runtime to install
           on every machine, and this package is deliberately drop-and-run.

           There are three copies, and the file name picks the brick:
           brickcode-blocks.html is pinned to NQC (RCX and Scout),
           brickcode-blocks-spy.html to the Spybot and
           brickcode-blocks-nxt.html to NXC (NXT). The
           pin is an attribute inside each file rather than a "#nqc-only"
           on the end of the address, because ShellExecute turns a file: URL
           back into a plain path before the browser sees it and loses
           everything after the "#" on the way. */
        void OpenBlockEditor()
        {
            OpenInChromium(IsNxt ? "brickcode-blocks-nxt.html"
                         : IsSpy ? "brickcode-blocks-spy.html" : "brickcode-blocks.html", false);
        }

        void OpenBlockEditorFor(bool nxt)
        {
            OpenInChromium(nxt ? "brickcode-blocks-nxt.html" : "brickcode-blocks.html", false);
        }

        // -------------------------------------------------------------------
        // Screens: HOME, CODE, BLOCKS (a chooser), ABOUT
        // -------------------------------------------------------------------
        void ShowScreen(string id)
        {
            ClosePanels();
            screen = id;
            nav.Active = id;
            Relayout();
            nav.Invalidate();
            Invalidate(true);
        }

        void NavClicked(string id)
        {
            if (id == "blocks") { ChooseBlocks(); return; }
            ShowScreen(id);
        }

        /// BLOCKS is a door, not a room: a small menu asks which editor, then it
        /// opens in the browser and you stay where you were.
        void ChooseBlocks()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            BubbleRenderer.Apply(menu);
            menu.Font = Ui.F(10f);
            AddItem(menu, I18n.T("RCX / Scout  —  NQC blocks"), delegate { OpenBlockEditorFor(false); });
            AddItem(menu, I18n.T("Spybot  —  NQC blocks"), delegate { OpenInChromium("brickcode-blocks-spy.html", false); });
            AddItem(menu, I18n.T("NXT  —  NXC blocks"), delegate { OpenBlockEditorFor(true); });
            AddItem(menu, I18n.T("EV3  —  Pybricks (Python) blocks"), delegate { OpenPybricksEditor(); });
            AddItem(menu, I18n.T("WeDo 2.0  —  blocks"), delegate { OpenWedoEditor(); });
            AddItem(menu, I18n.T("Move Hub (beta)  —  blocks"), delegate { OpenMoveEditor(); });
            AddItem(menu, I18n.T("DUPLO train (beta)  —  control"), delegate { OpenDuploControl(); });
            foreach (string[] hub in Hubs)
            {
                string file = hub[1];
                AddItem(menu, I18n.T(hub[2] + "  —  Pybricks blocks"), delegate { OpenPybricks(file); });
            }
            Rectangle box = nav.BoxOf("blocks");
            Size sz = menu.GetPreferredSize(Size.Empty);
            menu.Show(nav, new Point(box.X + box.Width / 2 - sz.Width / 2, box.Y - sz.Height - 6));
        }

        void BrickPicked(string id)
        {
            if (id == "ev3") { OpenPybricksEditor(); return; }
            if (id == "wedo") { OpenWedoEditor(); return; }
            if (id == "move") { OpenMoveEditor(); return; }
            if (id == "duplo") { OpenDuploControl(); return; }
            foreach (string[] hub in Hubs)
                if (hub[0] == id) { OpenPybricks(hub[1]); return; }
            string target = id == "nxt" ? "NXT" : id == "scout" ? "Scout"
                          : id == "spy" ? "Spy" : "RCX2";
            SelectTarget(target);
            ShowScreen("code");
        }

        /// The Powered Up hubs, in the order of the dashboard: card id, page, name.
        static readonly string[][] Hubs =
        {
            new[] { "boost",    "boost-blocks.html",    "BOOST Move Hub" },
            new[] { "city",     "city-blocks.html",     "City Hub" },
            new[] { "essential", "essential-blocks.html", "SPIKE Essential" },
            new[] { "technic",  "technic-blocks.html",  "Technic Hub" },
            new[] { "spike",    "spike-blocks.html",    "SPIKE Prime" },
            new[] { "inventor", "inventor-blocks.html", "Robot Inventor" }
        };

        /// WeDo 2.0 cannot run Pybricks: the page runs the program on the PC and
        /// drives the hub with Web Bluetooth.
        void OpenWedoEditor()
        {
            OpenInChromium("wedo-blocks.html", true);
        }

        /// BETA, both: the page talks to the hub itself, as the WeDo one does.
        void OpenMoveEditor()
        {
            OpenInChromium("movehub-blocks.html", true);
        }

        void OpenDuploControl()
        {
            OpenInChromium("duplo-control.html", true,
                "Train control opened. Turn the train on, connect it on the page and drive. Opened in {0}.");
        }

        void OpenPybricksEditor()
        {
            OpenPybricks("pybricks-blocks.html");
        }

        /// The Pybricks pages send the program to the brick themselves, with Web
        /// Bluetooth and Web Serial, which only Chromium browsers have.
        void OpenPybricks(string file)
        {
            OpenInChromium(file, true);
        }

        /// Every block editor is opened in Chrome or Edge by name, not in
        /// whatever is the default browser. `sends`: the page talks to the brick.
        void OpenInChromium(string file, bool sends, string opened = null)
        {
            string page = Path.Combine(Path.Combine(AppDir, "blocks"), file);
            if (!File.Exists(page))
            {
                Log(I18n.T("Block editor not found. It lives beside the exe, in blocks\\{0}.", file),
                    Ui.P.LogErr, true);
                return;
            }
            string browser = FindChromium();
            if (browser != null)
            {
                try
                {
                    Process.Start(browser, "\"" + new Uri(page).AbsoluteUri + "\"");
                    Log(I18n.T(opened != null ? opened : sends
                               ? "Block editor opened. Turn the brick on, connect it on the page and press Run. Opened in {0}."
                               : "Block editor opened. Build the program there, press Save, then open the file here. Opened in {0}.",
                               Path.GetFileNameWithoutExtension(browser) == "msedge" ? "Edge" : "Chrome"),
                        Ui.P.LogInfo, false);
                    return;
                }
                catch (Exception ex) { Log(ex.Message, Ui.P.LogErr, true); }
            }
            OpenPage(file, sends
                ? "Chrome or Edge was not found, so the page opened in your default browser. You can build there, but sending to the brick needs Chrome or Edge."
                : "Chrome or Edge was not found, so the editor opened in your default browser.");
        }

        /// Chrome if it is installed, else Edge (which Windows 10 and 11 carry).
        static string FindChromium()
        {
            string[] exes = { "chrome.exe", "msedge.exe" };
            foreach (string exe in exes)
                foreach (Microsoft.Win32.RegistryKey root in new[] { Microsoft.Win32.Registry.CurrentUser,
                                                                     Microsoft.Win32.Registry.LocalMachine })
                {
                    try
                    {
                        using (Microsoft.Win32.RegistryKey k = root.OpenSubKey(
                            @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + exe))
                        {
                            if (k == null) continue;
                            string path = k.GetValue(null) as string;
                            if (path != null) path = path.Trim('"');
                            if (path != null && File.Exists(path)) return path;
                        }
                    }
                    catch (Exception) { }
                }
            return null;
        }

        void OpenPage(string file, string okMessage)
        {
            string page = Path.Combine(Path.Combine(AppDir, "blocks"), file);
            if (!File.Exists(page))
            {
                Log(I18n.T("Block editor not found. It lives beside the exe, in blocks\\{0}.", file),
                    Ui.P.LogErr, true);
                return;
            }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(page);
                psi.UseShellExecute = true;        /* let Windows pick the browser */
                Process.Start(psi);
                Log(I18n.T(okMessage), Ui.P.LogInfo, false);
            }
            catch (Exception ex)
            {
                Log(ex.Message, Ui.P.LogErr, true);
            }
        }

        static void AddItem(ContextMenuStrip m, string text, EventHandler h)
        {
            ToolStripMenuItem mi = new ToolStripMenuItem(text);
            mi.ForeColor = Ui.P.Fg;
            mi.Padding = new Padding(8, 6, 14, 6);   // roomy rows, as in the bubble
            mi.Click += h;
            m.Items.Add(mi);
        }

        bool ConfirmDiscard()
        {
            if (!dirty) return true;
            string name = filePath == null ? I18n.T("untitled") : Path.GetFileName(filePath);
            DialogResult r = Ask(I18n.T("Save changes to {0}?", name) + "\n\n" +
                                 I18n.T("If you don't save, your changes are lost."));
            if (r == DialogResult.Cancel) return false;
            if (r == DialogResult.Yes) return Save(false);
            return true;
        }

        void OpenFile()
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = I18n.T(IsNxt ? "Open NXC file" : "Open NQC file");
                d.Filter = IsNxt
                    ? I18n.T("NXC programs") + " (*.nxc)|*.nxc|" + I18n.T("NQC programs") + " (*.nqc)|*.nqc|" +
                      I18n.T("All files") + " (*.*)|*.*"
                    : I18n.T("NQC programs") + " (*.nqc)|*.nqc|" + I18n.T("NXC programs") + " (*.nxc)|*.nxc|" +
                      I18n.T("All files") + " (*.*)|*.*";
                if (d.ShowDialog(this) == DialogResult.OK) OpenPath(d.FileName);
            }
        }

        bool Save(bool saveAs)
        {
            if (saveAs || filePath == null)
            {
                using (SaveFileDialog d = new SaveFileDialog())
                {
                    d.Title = I18n.T("Save program");
                    d.Filter = IsNxt
                        ? I18n.T("NXC programs") + " (*.nxc)|*.nxc|" + I18n.T("All files") + " (*.*)|*.*"
                        : I18n.T("NQC programs") + " (*.nqc)|*.nqc|" + I18n.T("All files") + " (*.*)|*.*";
                    d.DefaultExt = IsNxt ? "nxc" : "nqc";
                    d.FileName = filePath == null ? (IsNxt ? "program.nxc" : "program.nqc")
                                                  : Path.GetFileName(filePath);
                    if (d.ShowDialog(this) != DialogResult.OK) return false;
                    filePath = d.FileName;
                }
            }
            try
            {
                File.WriteAllText(filePath, editor.Code, new UTF8Encoding(false)); // no BOM: nbc chokes on it
                dirty = false;
                // a saved tab still showing this file would be out of date
                for (int i = tabs.Count - 1; i >= 0; i--)
                    if (i != front && !tabs[i].Dirty && SameFile(tabs[i].File, filePath)) RemoveTab(i);
                UpdateChip();
                return true;
            }
            catch (Exception ex)
            {
                Log(ex.Message, Ui.P.LogErr, true);
                return false;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape) { ClosePanels(); e.Handled = true; }
            else if (e.KeyCode == Keys.F5) { ClosePanels(); Compile(true); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.S) { Save(e.Shift); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.O) { OpenFile(); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.N) { NewFile(); e.Handled = true; }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!ConfirmAllTabs()) { e.Cancel = true; return; }
            SaveSettings();
            base.OnFormClosing(e);
        }

        // -------------------------------------------------------------------
        // What the panels can do
        // -------------------------------------------------------------------
        void SideAction(string id)
        {
            switch (id)
            {
                case "tower":
                    if (IsNxt) SelectTarget("RCX2");
                    DetectPort();
                    break;
                case "nxt":
                    if (IsNxt) TestBrick();          // already NXT: ask again
                    else SelectTarget("NXT");        // switching asks by itself
                    break;
                case "ev3": OpenPybricksEditor(); break;
                case "remote": OpenRemote(); break;
                case "vll": new VllForm(this).Show(this); break;
                case "explorer": new NxtExplorerForm(this).Show(this); break;
                case "screen": new NxtScreenForm(this).Show(this); break;
                case "watch": OpenWatch(); break;
                case "nxtlog": NxtFetch.Start(this, this, "*.csv", LogNxt, null); break;
                case "datalog": Brick("datalog", null, 60000, "Running command…"); break;
                case "firmware": OpenFirmware(); break;
                case "run": Brick("run", null, 30000, "Running command…"); break;
                case "clear": Brick("clear", null, 60000, "Running command…"); break;
                case "stop": Brick("clear", null, 15000, "Running command…"); break;
                case "near": Brick("near", null, 20000, "Running command…"); break;
                case "far": Brick("far", null, 20000, "Running command…"); break;
                case "testbrick": TestBrick(); break;
                case "testtools": CheckTools(); break;
            }
        }

        // Modal like the Mac / Linux one: while Watch is open the brick is its.
        void OpenWatch()
        {
            ClosePanels();
            if (proc != null && !proc.HasExited)
                LogError(I18n.T("Wait for the current command to finish."));
            else if (!IsNxt && ((DropButton)settings.Target).SelectedIndex > 1)
                LogError(I18n.T("Watch reads the RCX. It does not read the Scout or the Spybot yet."));
            else
            {
                WatchForm f = new WatchForm(this, IsNxt);
                Enabled = false;
                f.Show(this);
            }
        }

        void OpenRemote()
        {
            RemoteForm f = new RemoteForm(this);
            f.Show(this);
        }

        // -------------------------------------------------------------------
        // Settings panel helpers
        // -------------------------------------------------------------------
        void BumpShutoff(int delta)
        {
            int v;
            if (!int.TryParse(settings.Shutoff.Text.Trim(), NumberStyles.Integer,
                              CultureInfo.InvariantCulture, out v)) v = 15;
            v += delta;
            if (v < 0) v = 0;
            if (v > 255) v = 255;
            settings.Shutoff.Text = v.ToString(CultureInfo.InvariantCulture);
        }

        void ApplyShutoff()
        {
            int v;
            if (!int.TryParse(settings.Shutoff.Text.Trim(), NumberStyles.Integer,
                              CultureInfo.InvariantCulture, out v)) v = 15;
            Brick("sleep", v.ToString(CultureInfo.InvariantCulture), 20000, "Auto-shutoff set.");
        }

        // -------------------------------------------------------------------
        // Firmware
        // -------------------------------------------------------------------
        FirmwareForm fwForm;
        Action<string> fwLine;          // the firmware window follows the tool
        Action<bool> fwDone;
        Func<string, bool> Flash;       // sends the file (the test answers it itself)

        public string IncludedFirmware(string name)
        {
            return Path.Combine(Path.Combine(AppDir, "firmware"), name);
        }

        public OpenFileDialog FirmwareDialog()
        {
            OpenFileDialog d = new OpenFileDialog();
            d.Title = I18n.T("Select firmware file");
            d.Filter = I18n.T("RCX firmware (*.lgo, *.srec)") + "|*.lgo;*.srec|" +
                       I18n.T("All files") + " (*.*)|*.*";
            d.InitialDirectory = Path.Combine(AppDir, "firmware");
            return d;
        }

        void OpenFirmware()
        {
            ClosePanels();
            if (fwForm != null && !fwForm.IsDisposed && fwForm.Visible) { fwForm.Activate(); return; }
            fwForm = new FirmwareForm(this);
            fwForm.StartPosition = FormStartPosition.Manual;
            fwForm.Location = new Point(Left + (Width - fwForm.Width) / 2, Top + (Height - fwForm.Height) / 2);
            fwForm.Show(this);
        }

        public bool InstallFirmware(string path, string target, Action<string> line, Action<bool> done)
        {
            if (proc != null && !proc.HasExited) return false;
            if (target != null) SelectTarget(target);
            settings.Firmware.Text = path;
            fwLine = line;
            fwDone = done;
            Log(I18n.T("Flashing firmware takes a while. Keep the RCX pointed at the tower and do not move it."),
                Ui.P.LogInfo, false);
            if (Flash(path)) return true;
            fwLine = null;
            fwDone = null;
            return false;
        }

        void BrowseFirmware()
        {
            using (OpenFileDialog d = FirmwareDialog())
            {
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    settings.Firmware.Text = d.FileName;
                    if (!settings.Visible) TogglePanel(settings, gearBtn);
                }
            }
        }

        void SendFirmware()
        {
            string fw = settings.Firmware.Text.Trim();
            if (fw.Length == 0 || !File.Exists(fw))
            {
                Log(I18n.T("Select a firmware file (.lgo) first."), Ui.P.LogErr, true);
                return;
            }
            Log(I18n.T("Flashing firmware takes a while. Keep the RCX pointed at the tower and do not move it."),
                Ui.P.LogInfo, false);
            Brick("firmware", fw, App.FirmwareTimeoutMs, "Sending firmware…");
        }

        void DetectPort()
        {
            string env = Environment.GetEnvironmentVariable("RCX_PORT");
            if (!string.IsNullOrEmpty(env) &&
                env.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
            {
                settings.Port.Text = env;
                Log(I18n.T("Tower port: {0} ({1})", env, I18n.T("from RCX_PORT in this environment")),
                    Ui.P.LogOk, true);
                SetBrick(1, "RCX tower connected");
                return;
            }
            // Anything else means the USB tower: ask rcx_tool whether it is there.
            Log(I18n.T("Looking for the USB tower…"), Ui.P.LogDim, false);
            Brick("tower", null, 20000, "Looking for the USB tower…");
        }

        void TestBrick()
        {
            Brick("ping", null, 25000, IsNxt ? "Asking the NXT…" : "Asking the brick…");
        }

        void CheckTools()
        {
            Log(I18n.T("Checking the tools…"), Ui.P.LogDim, false);
            if (IsNxt)
            {
                Found("nbc.exe", FindNbc());
                Found("python", FindPython());
                Found("nxt_tool.py", FindNxtTool());
                string ndll = Path.Combine(AppDir, "libusb-1.0.dll");
                Found("libusb-1.0.dll", File.Exists(ndll) ? ndll : null);
                string npyusb = Path.Combine(Path.Combine(AppDir, "usb"), "core.py");
                Found("pyusb", File.Exists(npyusb) ? Path.GetDirectoryName(npyusb) : null);
                return;
            }
            Found("nqc.exe", FindNqc());
            if (SerialTower())
            {
                Log(I18n.T("Serial tower on {0}: nqc talks to the brick by itself.",
                           settings.Port.Text.Trim()), Ui.P.LogInfo, false);
                return;
            }
            Found("python", FindPython());
            Found("rcx_tool.py", FindRcxTool());
            string dll = Path.Combine(AppDir, "libusb-1.0.dll");
            Found("libusb-1.0.dll", File.Exists(dll) ? dll : null);
            string pyusb = Path.Combine(Path.Combine(AppDir, "usb"), "core.py");
            Found("pyusb", File.Exists(pyusb) ? Path.GetDirectoryName(pyusb) : null);
        }

        void Found(string name, string path)
        {
            if (path == null)
                Log(I18n.T("{0}: NOT found in PATH.", name), Ui.P.LogErr, true);
            else
                Log(I18n.T("{0}: found at {1}", name, path), Ui.P.LogOk, false);
        }

        void RunFreeCommand()
        {
            string text = settings.Cmd.Text.Trim();
            if (text.Length == 0) return;
            cmdHistory.Add(text);
            cmdPos = cmdHistory.Count;
            string[] parts = SplitArgs(text);
            List<Step> steps = new List<Step>();
            steps.Add(NqcStep(parts));
            RunSteps(steps, "Running command…");
        }

        void CmdKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { RunFreeCommand(); e.Handled = true; e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.Up && cmdHistory.Count > 0)
            {
                if (cmdPos > 0) cmdPos--;
                settings.Cmd.Text = cmdHistory[cmdPos];
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Down && cmdHistory.Count > 0)
            {
                if (cmdPos < cmdHistory.Count - 1) { cmdPos++; settings.Cmd.Text = cmdHistory[cmdPos]; }
                else { cmdPos = cmdHistory.Count; settings.Cmd.Text = ""; }
                e.Handled = true;
            }
        }

        static string[] SplitArgs(string line)
        {
            List<string> outp = new List<string>();
            StringBuilder cur = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"') { quoted = !quoted; continue; }
                if (c == ' ' && !quoted)
                {
                    if (cur.Length > 0) { outp.Add(cur.ToString()); cur.Length = 0; }
                    continue;
                }
                cur.Append(c);
            }
            if (cur.Length > 0) outp.Add(cur.ToString());
            return outp.ToArray();
        }

        // -------------------------------------------------------------------
        // Compile
        //
        // nqc always does the compiling. Who carries the program to the brick
        // depends on the tower:
        //
        //   COM port in the Tower port box -> a serial tower, nqc does it all.
        //   anything else                  -> the USB tower, which on Windows
        //     10/11 has no LEGO driver, so it goes through rcx_tool.py over
        //     libusbK. nqc cannot open \\.\LEGOTOWER1 there.
        // -------------------------------------------------------------------
        internal bool SerialTower()
        {
            string p = settings.Port.Text.Trim();
            return p.Length > 0 &&
                   p.StartsWith("COM", StringComparison.OrdinalIgnoreCase);
        }

        string SlotText()
        {
            string s = bottom.Slot.SelectedItem;
            return s.Length == 0 ? "1" : s;
        }

        void Compile(bool run)
        {
            if (filePath == null)
            {
                Log(I18n.T("Save the program first - the compiler works on a file, not on the editor buffer."),
                    Ui.P.LogInfo, false);
                if (!Save(false)) return;
            }
            else if (dirty && !Save(false)) return;

            editor.SetErrorLine(-1);
            List<Step> steps = new List<Step>();

            if (IsNxt)
            {
                // A failed compile must not leave an old program to be sent.
                string rxe = Path.ChangeExtension(filePath, ".rxe");
                try { if (File.Exists(rxe)) File.Delete(rxe); } catch (Exception) { }
                nbcLine = 0;
                nbcErrorShown = false;
                steps.Add(NbcStep(filePath, rxe));
                Step up = NxtStep(60000, "upload", rxe);
                if (run) up.Args.Add("run");
                steps.Add(up);
                RunSteps(steps, run ? "Compiling and running…" : "Compiling and sending…");
                return;
            }

            if (SerialTower())
            {
                Step s = NqcStep("-pgm", SlotText(), "-d", filePath);
                if (run) s.Args.Add("-run");
                steps.Add(s);
            }
            else
            {
                string rcx = Path.ChangeExtension(filePath, ".rcx");
                steps.Add(CompileStep(rcx, filePath));
                steps.Add(ToolStep(App.DefaultTimeoutMs, "download", rcx, SlotText()));
                if (run) steps.Add(ToolStep(30000, "run", SlotText()));
            }

            RunSteps(steps, run ? "Compiling and running…" : "Compiling and downloading…");
        }

        Step CompileStep(string rcx, string source)
        {
            return NqcStep("-O" + rcx, source);    // nqc wants them together
        }

        /// One brick action, routed to whichever tool can reach the tower.
        void Brick(string action, string arg, int timeout, string busyKey)
        {
            List<Step> steps = new List<Step>();
            if (IsNxt)
            {
                switch (action)
                {
                    case "ping":
                    case "tower": steps.Add(NxtStep(timeout, "info")); break;
                    case "clear": steps.Add(NxtStep(timeout, "stop")); break;
                    case "run":
                        if (filePath == null)
                        {
                            Log(I18n.T("Save the program first - the compiler works on a file, not on the editor buffer."),
                                Ui.P.LogInfo, false);
                            return;
                        }
                        steps.Add(NxtStep(timeout, "run", Path.GetFileNameWithoutExtension(filePath)));
                        break;
                    default:
                        Log(I18n.T("This action is for the RCX. The NXT does not have it."),
                            Ui.P.LogInfo, false);
                        return;
                }
                RunSteps(steps, busyKey);
                return;
            }
            if (SerialTower())
            {
                switch (action)
                {
                    case "run": steps.Add(NqcStep("-pgm", SlotText(), "-run")); break;
                    case "clear": steps.Add(NqcStep("-pgm", SlotText(), "-clear")); break;
                    case "datalog": steps.Add(DatalogStep(NqcStep("-datalog_full"))); break;
                    case "near": steps.Add(NqcStep("-near")); break;
                    case "far": steps.Add(NqcStep("-far")); break;
                    case "ping": steps.Add(NqcStep("-near")); break;
                    case "sleep": steps.Add(NqcStep("-sleep", arg)); break;
                    case "firmware": steps.Add(NqcStep("-firmware", arg)); break;
                    default: return;
                }
            }
            else
            {
                switch (action)
                {
                    case "run": steps.Add(ToolStep(timeout, "run", SlotText())); break;
                    case "clear": steps.Add(ToolStep(timeout, "clear", SlotText())); break;
                    case "datalog": steps.Add(DatalogStep(ToolStep(timeout, "datalog"))); break;
                    case "near": steps.Add(ToolStep(timeout, "near")); break;
                    case "far": steps.Add(ToolStep(timeout, "far")); break;
                    case "ping": steps.Add(ToolStep(timeout, "ping")); break;
                    case "tower": steps.Add(ToolStep(timeout, "tower")); break;
                    case "sleep": steps.Add(ToolStep(timeout, "sleep", arg)); break;
                    case "firmware": steps.Add(ToolStep(timeout, "firmware", arg)); break;
                    default: return;
                }
            }
            RunSteps(steps, busyKey);
        }

        // -------------------------------------------------------------------
        // Tools
        // -------------------------------------------------------------------
        string AppDir
        {
            get
            {
                try { return Path.GetDirectoryName(Application.ExecutablePath); }
                catch (Exception) { return Environment.CurrentDirectory; }
            }
        }

        static string FindOnPath(string exeName, string[] alsoLookIn)
        {
            for (int i = 0; i < alsoLookIn.Length; i++)
            {
                try
                {
                    string p = Path.Combine(alsoLookIn[i], exeName);
                    if (File.Exists(p)) return p;
                }
                catch (Exception) { }
            }
            string env = Environment.GetEnvironmentVariable("PATH");
            if (string.IsNullOrEmpty(env)) return null;
            string[] dirs = env.Split(new char[] { ';' });
            for (int i = 0; i < dirs.Length; i++)
            {
                string d = dirs[i].Trim();
                if (d.Length == 0) continue;
                try
                {
                    string p = Path.Combine(d, exeName);
                    if (File.Exists(p)) return p;
                }
                catch (Exception) { }
            }
            return null;
        }

        string FindNqc()
        {
            return FindOnPath("nqc.exe", new string[]
            {
                AppDir,
                Path.Combine(AppDir, "nqc"),
                Path.Combine(AppDir, "bin")
            });
        }

        /// py.exe is preferred: it is the launcher the Store build installs.
        string FindPython()
        {
            string[] here = new string[] { AppDir };
            string[] names = { "py.exe", "python.exe", "python3.exe" };
            for (int i = 0; i < names.Length; i++)
            {
                string p = FindOnPath(names[i], here);
                if (p != null) return p;
            }
            return null;
        }

        string FindRcxTool()
        {
            string p = Path.Combine(AppDir, "rcx_tool.py");
            return File.Exists(p) ? p : null;
        }

        string FindNbc()
        {
            return FindOnPath("nbc.exe", new string[]
            {
                AppDir,
                Path.Combine(AppDir, "nbc"),
                Path.Combine(AppDir, "bin")
            });
        }

        string FindNxtTool()
        {
            string p = Path.Combine(AppDir, "nxt_tool.py");
            return File.Exists(p) ? p : null;
        }

        static string Quote(string a)
        {
            if (a == null) return "\"\"";
            if (a.IndexOf(' ') < 0 && a.IndexOf('"') < 0) return a;
            return "\"" + a.Replace("\"", "\\\"") + "\"";
        }

        // -------------------------------------------------------------------
        // Steps
        // -------------------------------------------------------------------
        class Step
        {
            public string Exe;
            public string Shown;            // what to print before the $ line
            public List<string> Args = new List<string>();
            public int Timeout = App.DefaultTimeoutMs;
            public bool Silent;
            public bool SetPort;            // export RCX_PORT for this one
            public bool IsDatalog;          // its output is the datalog to keep
        }

        // a long log goes over IR ten entries at a time
        const int DatalogTimeoutMs = 180000;
        readonly List<DatalogRow> datalog = new List<DatalogRow>();
        bool datalogCapture;

        Step DatalogStep(Step s)
        {
            s.IsDatalog = true;
            s.Timeout = DatalogTimeoutMs;
            return s;
        }

        void MarkError(int line)
        {
            if (runEditor == editor) editor.SetErrorLine(line);
        }

        void SaveDatalog(bool text)
        {
            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Title = I18n.T("Save datalog");
                d.DefaultExt = text ? "txt" : "csv";
                d.Filter = I18n.T(text ? "Text files" : "CSV files") + " (*." + d.DefaultExt + ")|*." +
                           d.DefaultExt + "|" + I18n.T("All files") + " (*.*)|*.*";
                d.FileName = "datalog-" + DateTime.Now.ToString("yyyy-MM-dd-HHmm",
                    System.Globalization.CultureInfo.InvariantCulture) + "." + d.DefaultExt;
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    File.WriteAllText(d.FileName, text ? Datalog.Text(datalog) : Datalog.Csv(datalog),
                                      new UTF8Encoding(false));
                    Log(I18n.T("Datalog saved: {0} (entries: {1})", d.FileName, datalog.Count),
                        Ui.P.LogOk, true);
                }
                catch (Exception ex)
                {
                    Log(I18n.T("Could not save the datalog: {0}", ex.Message), Ui.P.LogErr, true);
                }
            }
        }

        Step NqcStep(params string[] args)
        {
            Step s = new Step();
            s.Exe = FindNqc();
            s.Shown = "nqc";
            s.SetPort = true;
            s.Args.Add("-T" + settings.Target.SelectedItem);
            string port = settings.Port.Text.Trim();
            if (port.Length > 0) s.Args.Add("-S" + port);
            for (int i = 0; i < args.Length; i++)
                if (args[i] != null) s.Args.Add(args[i]);
            return s;
        }

        /// nbc compiles NXC to a .rxe. It runs in the program's folder, like nqc.
        Step NbcStep(string source, string output)
        {
            Step s = new Step();
            s.Exe = FindNbc();
            s.Shown = "nbc";
            s.Args.Add(source);
            s.Args.Add("-O=" + output);
            return s;
        }

        /// nxt_tool.py talks to the NXT over USB: info, upload, run, stop.
        Step NxtStep(int timeout, params string[] args)
        {
            Step s = new Step();
            s.Exe = FindPython();
            s.Shown = "python nxt_tool.py";
            s.Timeout = timeout;
            string py = s.Exe == null ? "" : Path.GetFileName(s.Exe);
            if (string.Equals(py, "py.exe", StringComparison.OrdinalIgnoreCase))
                s.Args.Add("-3");
            s.Args.Add(FindNxtTool());
            for (int i = 0; i < args.Length; i++)
                if (args[i] != null) s.Args.Add(args[i]);
            return s;
        }

        Step ToolStep(int timeout, params string[] args)
        {
            Step s = new Step();
            s.Exe = FindPython();
            s.Shown = "python rcx_tool.py";
            s.Timeout = timeout;
            string py = s.Exe == null ? "" : Path.GetFileName(s.Exe);
            if (string.Equals(py, "py.exe", StringComparison.OrdinalIgnoreCase))
                s.Args.Add("-3");
            s.Args.Add(FindRcxTool());
            for (int i = 0; i < args.Length; i++)
                if (args[i] != null) s.Args.Add(args[i]);
            return s;
        }

        bool vllToggle;

        /// Scout -> Micro Scout: opcode E2 (EA on every second send), source 02, the code.
        public void RunVll(int code)
        {
            string op = vllToggle ? "EA" : "E2";
            string msg = op + "02" + code.ToString("X2");
            List<Step> steps = new List<Step>();
            if (SerialTower())
            {
                Step s = NqcStep("-raw1", msg);
                s.Args[0] = "-TScout";
                s.Silent = true;
                s.Timeout = 15000;
                steps.Add(s);
            }
            else
            {
                Step s = ToolStep(15000, "vll", code.ToString(), vllToggle ? "1" : "0");
                s.Silent = true;
                steps.Add(s);
            }
            vllToggle = !vllToggle;
            RunSteps(steps, "Sending VLL code…");
        }

        /// A ready-to-start python process for nxt_tool.py (or rcx_tool.py), for the
        /// windows that run their own commands. Null, with a message, if python or
        /// the tool is missing.
        public ProcessStartInfo ToolPsi(bool nxt, bool redirectIn, string[] args)
        {
            string py = FindPython();
            string tool = nxt ? FindNxtTool() : FindRcxTool();
            if (py == null || tool == null)
            {
                Log(I18n.T("Python or the USB tool is missing. Press Test tools."), Ui.P.LogErr, true);
                return null;
            }
            StringBuilder cmd = new StringBuilder();
            if (string.Equals(Path.GetFileName(py), "py.exe", StringComparison.OrdinalIgnoreCase))
                cmd.Append("-3 ");
            cmd.Append(Quote(tool));
            for (int i = 0; i < args.Length; i++) { cmd.Append(' '); cmd.Append(Quote(args[i])); }
            ProcessStartInfo psi = new ProcessStartInfo(py, cmd.ToString());
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.RedirectStandardInput = redirectIn;
            psi.WorkingDirectory = AppDir;
            return psi;
        }

        public void LogNxt(string text, bool good)
        {
            Log(text, good ? Ui.P.LogOk : Ui.P.LogErr, true);
        }

        public void LogError(string text)
        {
            Log(text, Ui.P.LogErr, true);
        }

        public void RunRemote(string raw)
        {
            List<Step> steps = new List<Step>();
            if (SerialTower())
            {
                Step s = NqcStep("-raw1", raw);
                s.Silent = true;
                s.Timeout = 15000;
                steps.Add(s);
            }
            else
            {
                // rcx_tool wants the 16-bit mask; nqc wants D2 + the two bytes.
                string mask = raw.Length >= 6 ? raw.Substring(4, 2) + raw.Substring(2, 2) : raw;
                Step s = ToolStep(15000, "remote", mask);
                s.Silent = true;
                steps.Add(s);
            }
            RunSteps(steps, "Sending remote command…");
        }

        void RunSteps(List<Step> steps, string busyKey)
        {
            runEditor = editor;
            if (proc != null && !proc.HasExited)
            {
                Log(I18n.T("A command is already running. Wait for it or press Cancel."),
                    Ui.P.LogInfo, false);
                return;
            }
            if (steps == null || steps.Count == 0) return;

            for (int i = 0; i < steps.Count; i++)
                if (!CheckStep(steps[i])) return;

            queue = steps;
            queueAt = 0;
            SetStatus(I18n.T(busyKey), 1);
            StartStep();
        }

        bool CheckStep(Step s)
        {
            if (s.Exe == null)
            {
                if (s.Shown == "nqc")
                    Log(I18n.T("'{0}' was not found. Put it next to this program or in your PATH - every action in this window runs it.", "nqc.exe"),
                        Ui.P.LogErr, true);
                else if (s.Shown == "nbc")
                    Log(I18n.T("'{0}' was not found. Put it next to this program.", "nbc.exe"),
                        Ui.P.LogErr, true);
                else if (s.Shown == "python nxt_tool.py")
                    Log(I18n.T("Python was not found. Install Python 3 from the Microsoft Store, then start this program again - the NXT needs it."),
                        Ui.P.LogErr, true);
                else
                    Log(I18n.T("Python was not found. Install Python 3 from the Microsoft Store, then start this program again - the USB tower needs it."),
                        Ui.P.LogErr, true);
                SetStatus(I18n.T("Tool not found."), 2);
                return false;
            }
            if (s.Shown == "python nxt_tool.py" && FindNxtTool() == null)
            {
                Log(I18n.T("nxt_tool.py is missing from this folder. It is what talks to the NXT over USB."),
                    Ui.P.LogErr, true);
                SetStatus(I18n.T("Tool not found."), 2);
                return false;
            }
            if (s.Shown == "python rcx_tool.py" && FindRcxTool() == null)
            {
                Log(I18n.T("rcx_tool.py is missing from this folder. It is what talks to the USB tower."),
                    Ui.P.LogErr, true);
                SetStatus(I18n.T("Tool not found."), 2);
                return false;
            }
            return true;
        }

        void StartStep()
        {
            Step s = queue[queueAt];

            datalogCapture = s.IsDatalog;
            if (s.IsDatalog)
            {
                datalog.Clear();
                head.ShowSave(false);
            }

            StringBuilder line = new StringBuilder("$ ");
            line.Append(s.Shown);
            int skip = (s.Shown == "nqc" || s.Shown == "nbc") ? 0 : s.Args.Count - CountToolArgs(s);
            for (int i = skip; i < s.Args.Count; i++)
            {
                line.Append(' ');
                line.Append(Quote(s.Args[i]));
            }
            if (!s.Silent) Log(line.ToString(), Ui.P.LogCmd, false);

            StringBuilder cmd = new StringBuilder();
            for (int i = 0; i < s.Args.Count; i++)
            {
                if (cmd.Length > 0) cmd.Append(' ');
                cmd.Append(Quote(s.Args[i]));
            }

            ProcessStartInfo psi = new ProcessStartInfo(s.Exe, cmd.ToString());
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            // rcx_tool.py loads libusb-1.0.dll and the bundled pyusb from the
            // program folder, so that is where it has to run.
            psi.WorkingDirectory = (s.Shown == "nqc" || s.Shown == "nbc") && filePath != null
                ? Path.GetDirectoryName(filePath)
                : AppDir;

            if (s.SetPort)
            {
                string port = settings.Port.Text.Trim();
                if (port.Length > 0) psi.EnvironmentVariables["RCX_PORT"] = port;
            }

            cancelled = false;
            try
            {
                proc = new Process();
                proc.StartInfo = psi;
                proc.EnableRaisingEvents = true;
                proc.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e)
                {
                    if (e.Data != null) Post(e.Data, false);
                };
                proc.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e)
                {
                    if (e.Data != null) Post(e.Data, true);
                };
                proc.Exited += delegate(object sender, EventArgs e)
                {
                    // every output line has to be in before the log is judged empty
                    if (s.IsDatalog)
                        try { ((Process)sender).WaitForExit(); }
                        catch (Exception) { }
                    PostExit(s.Silent);
                };
                proc.Start();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();
                SetBusy(true);
                watchdog.Interval = s.Timeout;
                watchdog.Start();
            }
            catch (Exception ex)
            {
                Log(I18n.T("Could not start {0}: {1}", Path.GetFileName(s.Exe), ex.Message),
                    Ui.P.LogErr, true);
                SetStatus(I18n.T("Failed to start."), 2);
                SetBusy(false);
                proc = null;
                queue = null;
            }
        }

        /// Number of trailing arguments that belong to rcx_tool rather than
        /// to the python launcher, so the $ line stays readable.
        static int CountToolArgs(Step s)
        {
            int n = s.Args.Count;
            for (int i = 0; i < s.Args.Count; i++)
                if (s.Args[i] != null &&
                    (s.Args[i].EndsWith("rcx_tool.py", StringComparison.OrdinalIgnoreCase) ||
                     s.Args[i].EndsWith("nxt_tool.py", StringComparison.OrdinalIgnoreCase)))
                    return n - i - 1;
            return n;
        }

        /// The tools say "Operation not supported" when the device has no driver.
        /// On ARM Zadig does not work, so there is a script instead. On a PC
        /// nxt_tool's own advice is the right one for the NXT.
        static string DriverHint(string line, string arch, bool nxt)
        {
            if (!line.StartsWith("[ERROR] Operation not supported", StringComparison.Ordinal)) return null;
            if (arch == "ARM64")
                return "No USB driver yet: run driver\\arm-driver.bat, then plug the device in again.";
            return nxt ? null : "The tower has no driver yet: see driver\\README-driver.txt.";
        }

        /// The processor of the computer, also when this program is emulated.
        static string MachineArch()
        {
            return Microsoft.Win32.Registry.GetValue(
                @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Session Manager\Environment",
                "PROCESSOR_ARCHITECTURE", "") as string ?? "";
        }

        void Post(string text, bool isErr)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    Color c = isErr ? Ui.P.LogErr : Ui.P.LogOut;
                    // nbc narrates every step with "# Status:" lines: not useful here
                    if (text.StartsWith("# Status", StringComparison.Ordinal)) return;
                    Match nf = NbcFileRe.Match(text);
                    if (nf.Success) int.TryParse(nf.Groups["line"].Value, out nbcLine);
                    if (text.StartsWith("# Error", StringComparison.OrdinalIgnoreCase))
                    {
                        c = Ui.P.LogErr;
                        if (!nbcErrorShown && nbcLine > 0)
                        {
                            nbcErrorShown = true;
                            MarkError(nbcLine);
                        }
                    }
                    else if (text.StartsWith("# Warning", StringComparison.OrdinalIgnoreCase))
                        c = Ui.P.LogInfo;
                    else if (text.StartsWith("#--", StringComparison.Ordinal))
                        c = Ui.P.LogDim;
                    Match m = ErrorRe.Match(text);
                    if (m.Success)
                    {
                        bool warn = string.Equals(m.Groups["sev"].Value, "Warning",
                                                  StringComparison.OrdinalIgnoreCase);
                        c = warn ? Ui.P.LogInfo : Ui.P.LogErr;
                        int ln;
                        if (!warn && int.TryParse(m.Groups["line"].Value, out ln))
                            MarkError(ln);
                    }
                    Log(text, c, false);
                    string hint = DriverHint(text, MachineArch(), IsNxt);
                    if (hint != null) Log(I18n.T(hint), Ui.P.LogInfo, false);
                    if (fwLine != null) fwLine(text);
                    DatalogRow row;
                    if (datalogCapture && Datalog.ParseLine(text, out row))
                    {
                        datalog.Add(row);
                        head.ShowSave(true);
                    }
                });
            }
            catch (Exception) { }
        }

        void PostExit(bool silent)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    watchdog.Stop();
                    int code = -1;
                    try { if (proc != null) code = proc.ExitCode; }
                    catch (Exception) { }
                    proc = null;

                    // Chain: keep going only while each step succeeds.
                    if (!cancelled && code == 0 && queue != null &&
                        queueAt + 1 < queue.Count)
                    {
                        queueAt++;
                        StartStep();
                        return;
                    }

                    queue = null;
                    SetBusy(false);
                    Action<bool> done = fwDone;
                    fwDone = null;
                    fwLine = null;
                    if (done != null) done(!cancelled && code == 0);
                    if (!silent)
                    {
                        if (cancelled)
                        {
                            Log(I18n.T("Stopped."), Ui.P.LogInfo, true);
                            SetStatus(I18n.T("Stopped."), 2);
                        }
                        else if (code == 0)
                        {
                            Log("✔ " + I18n.T("Finished."), Ui.P.LogOk, true);
                            SetStatus(I18n.T("Command finished."), 0);
                            SetBrick(2, IsNxt ? "NXT connected" : "RCX tower connected");
                            if (datalogCapture && datalog.Count == 0)
                                Log(I18n.T("The datalog is empty."), Ui.P.LogInfo, false);
                        }
                        else
                        {
                            Log("✘ " + I18n.T("Finished with errors."), Ui.P.LogErr, true);
                            SetStatus(I18n.T("Finished with errors."), 2);
                        }
                    }
                });
            }
            catch (Exception) { }
        }

        void SetBusy(bool busy)
        {
            bottom.Run.Enabled = !busy;
            bottom.Download.Enabled = !busy;
            bottom.Stop.Enabled = busy;
        }

        public void CancelRun()
        {
            cancelled = true;
            watchdog.Stop();
            try
            {
                if (proc != null && !proc.HasExited) proc.Kill();
            }
            catch (Exception) { }
            SetBusy(false);
        }

        void Log(string text, Color c, bool bold)
        {
            console.Log.Append(text + "\n", c, bold);
        }

        // -------------------------------------------------------------------
        // Settings file
        // -------------------------------------------------------------------
        string SettingsPath
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "BrickCodeStudio");
                return Path.Combine(dir, "settings.txt");
            }
        }

        void LoadSettings()
        {
            try
            {
                string p = SettingsPath;
                if (!File.Exists(p)) return;
                string[] lines = File.ReadAllLines(p);
                for (int i = 0; i < lines.Length; i++)
                {
                    int eq = lines[i].IndexOf('=');
                    if (eq <= 0) continue;
                    string k = lines[i].Substring(0, eq).Trim();
                    string v = lines[i].Substring(eq + 1).Trim();
                    int n;
                    switch (k)
                    {
                        case "dark": dark = v == "1"; break;
                        case "lang":
                            I18n.Spanish = v == "es";
                            langDd.Select(I18n.Spanish ? 1 : 0, false);
                            break;
                        case "target":
                            for (int t = 0; t < App.Targets.Length; t++)
                                if (App.Targets[t] == v) settings.Target.Select(t, false);
                            break;
                        case "slot":
                            if (int.TryParse(v, out n) && n >= 1 && n <= 5)
                                bottom.Slot.Select(n - 1, false);
                            break;
                        case "port": settings.Port.Text = v; break;
                        case "tab": savedTabs.Add(v); break;
                        case "front": if (int.TryParse(v, out n)) savedFront = n; break;
                        case "firmware": settings.Firmware.Text = v; break;
                        case "shutoff": settings.Shutoff.Text = v; break;
                        case "consoleH": if (int.TryParse(v, out n) && n > 60) consoleH = n; break;
                        case "console": consoleVisible = v == "1"; break;
                        case "w": if (int.TryParse(v, out n) && n >= 1000) Width = n; break;
                        case "h": if (int.TryParse(v, out n) && n >= 660) Height = n; break;
                    }
                }
            }
            catch (Exception) { }
        }

        void SaveSettings()
        {
            try
            {
                string p = SettingsPath;
                string dir = Path.GetDirectoryName(p);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("dark=" + (dark ? "1" : "0"));
                sb.AppendLine("lang=" + (I18n.Spanish ? "es" : "en"));
                sb.AppendLine("target=" + settings.Target.SelectedItem);
                sb.AppendLine("slot=" + bottom.Slot.SelectedItem);
                sb.AppendLine("port=" + settings.Port.Text);
                sb.AppendLine("firmware=" + settings.Firmware.Text);
                sb.AppendLine("shutoff=" + settings.Shutoff.Text);
                sb.AppendLine("consoleH=" + consoleH.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("console=" + (consoleVisible ? "1" : "0"));
                sb.AppendLine("w=" + Width.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("h=" + Height.ToString(CultureInfo.InvariantCulture));
                SaveTabs(sb);
                File.WriteAllText(p, sb.ToString());
            }
            catch (Exception) { }
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), App.Name + " - error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
