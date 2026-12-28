// ---------------------------------------------------------------------------
// Editor tabs. Each tab keeps its own editor (so its own text and undo), file,
// language and unsaved mark. The tab in front is in editor, filePath and dirty,
// as the rest of the window expects; its Tab is brought up to date when left.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace BrickCode
{
    class Tab
    {
        public CodeEditor Editor;
        public string File;
        public bool Nxt, Dirty;
    }

    partial class MainForm
    {
        readonly List<Tab> tabs = new List<Tab>();
        int front;
        string rcxTarget = "RCX2";      // what an NQC tab goes back to
        CodeEditor runEditor;           // where compiler errors point

        // what the last run left open, read with the other settings
        readonly List<string> savedTabs = new List<string>();
        int savedFront;

        /// "Save changes?" (the test answers it itself)
        Func<string, DialogResult> Ask;

        string FileOf(int i) { return i == front ? filePath : tabs[i].File; }
        bool DirtyAt(int i) { return i == front ? dirty : tabs[i].Dirty; }

        static bool SameFile(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        /// What a program on disk is written for: its extension says so.
        static bool? NxtFile(string path)
        {
            string ext = path == null ? "" : Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".nxc") return true;
            if (ext == ".nqc") return false;
            return null;
        }

        /// The brick changed under a program of the other one, which its
        /// compiler cannot take: bring a tab of this language forward, or open one.
        void LeaveForeignFile()
        {
            if (NxtFile(filePath) != !IsNxt) return;
            for (int i = 0; i < tabs.Count; i++)
                if (i != front && (NxtFile(tabs[i].File) ?? tabs[i].Nxt) == IsNxt) { SelectTab(i); return; }
            NewFile();
        }

        CodeEditor NewEditor()
        {
            CodeEditor e = new CodeEditor();
            e.DirtyChanged += delegate
            {
                if (e == editor && !dirty) { dirty = true; UpdateChip(); }
            };
            e.Box.MouseDown += delegate { ClosePanels(); };
            editorCard.Controls.Add(e);
            return e;
        }

        /// A new tab at the end, holding the sample of the current language.
        int AddTab()
        {
            Tab t = new Tab();
            t.Nxt = IsNxt;
            t.Editor = NewEditor();
            t.Editor.Visible = false;
            t.Editor.Bounds = editor.Bounds;
            t.Editor.ApplyTheme();
            t.Editor.Code = SampleCode;
            t.Editor.Box.ClearUndo();
            tabs.Add(t);
            return tabs.Count - 1;
        }

        void SelectTab(int i)
        {
            if (i == front) return;
            Tab left = tabs[front];
            left.File = filePath;
            left.Dirty = dirty;
            left.Nxt = NxtFile(filePath) ?? IsNxt;

            Tab t = tabs[i];
            front = i;
            editor = t.Editor;
            filePath = t.File;
            dirty = t.Dirty;
            editor.Name = "editor";
            left.Editor.Name = "";
            editor.Visible = true;
            left.Editor.Visible = false;
            if (t.Nxt != IsNxt) SelectTarget(t.Nxt ? "NXT" : rcxTarget);
            UpdateChip();
            editor.Box.Focus();
        }

        void RemoveTab(int i)
        {
            if (tabs.Count == 1) AddTab();          // there is always one
            if (i == front) SelectTab(i + 1 < tabs.Count ? i + 1 : i - 1);
            Tab t = tabs[i];
            tabs.RemoveAt(i);
            if (front > i) front--;
            editorCard.Controls.Remove(t.Editor);
            t.Editor.Dispose();
            UpdateChip();
        }

        /// Saved tabs just go; an unsaved one is brought forward and asks first.
        void CloseTab(int i)
        {
            if (DirtyAt(i))
            {
                SelectTab(i);
                if (!ConfirmDiscard()) return;
                i = front;
            }
            RemoveTab(i);
        }

        /// Closing the window: every unsaved tab is asked about.
        bool ConfirmAllTabs()
        {
            foreach (Tab t in tabs.ToArray())
            {
                int i = tabs.IndexOf(t);
                if (i < 0 || !DirtyAt(i)) continue;
                SelectTab(i);
                if (!ConfirmDiscard()) return false;
            }
            return true;
        }

        void NewFile()
        {
            SelectTab(AddTab());
        }

        /// UTF-8 (or what the byte order mark says). A file saved as ANSI keeps
        /// its accents instead of turning into question marks.
        static string ReadProgram(string path)
        {
            try
            {
                using (StreamReader r = new StreamReader(path, new UTF8Encoding(false, true), true))
                    return r.ReadToEnd();
            }
            catch (DecoderFallbackException)
            {
                int page = CultureInfo.CurrentCulture.TextInfo.ANSICodePage;
                return File.ReadAllText(path, Encoding.GetEncoding(page));
            }
        }

        /// Shows the file, reusing its tab or an untouched one. False if it
        /// cannot be opened as text.
        bool OpenPath(string path)
        {
            for (int i = 0; i < tabs.Count; i++)
                if (SameFile(FileOf(i), path)) { SelectTab(i); return true; }

            string text;
            try { text = ReadProgram(path); }
            catch (Exception ex)
            {
                Log(ex.Message, Ui.P.LogErr, true);
                return false;
            }
            if (text.IndexOf('\0') >= 0)
            {
                Log(I18n.T("Not opened, it is not a text file: {0}", path), Ui.P.LogErr, true);
                return false;
            }
            if (filePath != null || dirty) NewFile();

            // the extension says which brick the program is for
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".nxc" && !IsNxt) SelectTarget("NXT");
            else if (ext == ".nqc" && IsNxt) SelectTarget(rcxTarget);
            editor.Code = text;
            editor.Box.ClearUndo();
            filePath = path;
            dirty = false;
            editor.SetErrorLine(-1);
            UpdateChip();
            return true;
        }

        void RestoreTabs()
        {
            string want = null;
            for (int i = 0; i < savedTabs.Count; i++)
                if (File.Exists(savedTabs[i]) && OpenPath(savedTabs[i]) && (i == savedFront || want == null))
                    want = savedTabs[i];
            if (want != null) OpenPath(want);
        }

        void SaveTabs(StringBuilder sb)
        {
            int n = 0, at = 0;
            for (int i = 0; i < tabs.Count; i++)
            {
                string file = FileOf(i);
                if (file == null) continue;
                if (i == front) at = n;
                sb.AppendLine("tab=" + file);
                n++;
            }
            sb.AppendLine("front=" + at);
        }

        void ShowTabs()
        {
            top.SetCount(tabs.Count, front);
            for (int i = 0; i < tabs.Count; i++)
            {
                FileChip chip = top.Chips[i];
                chip.Badge = (i == front ? IsNxt : tabs[i].Nxt) ? "NXC" : "NQC";
                chip.FileName = FileOf(i) == null ? I18n.T("untitled") : Path.GetFileName(FileOf(i));
                chip.Dirty = DirtyAt(i);
                chip.Invalidate();
            }
        }
    }
}
