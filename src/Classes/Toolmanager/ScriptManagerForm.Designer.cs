using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class ScriptManagerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabs         = new TabControl();
            tabEditor    = new TabPage();
            tabTest      = new TabPage();

            // Editor tab
            pnlList      = new Panel();
            lvScripts    = new ListView();
            lblListStatus = new Label();
            btnNewNse    = new Button();
            btnNewPy     = new Button();
            btnRefreshList = new Button();

            lblEditorHeader = new Label();
            rtbEditor    = new RichTextBox();
            btnSave      = new Button();
            btnDelete    = new Button();
            btnValidate  = new Button();
            lblEditorStatus = new Label();

            // Test tab
            btnTest      = new Button();
            lblTestStatus = new Label();
            rtbTestOutput = new RichTextBox();

            SuspendLayout();

            // ── Editor tab ────────────────────────────────────────────
            tabEditor.Text = "Editor";
            tabEditor.BackColor = Color.FromArgb(30, 30, 38);

            // Left panel: script list + new buttons
            pnlList.Dock = DockStyle.Left;
            pnlList.Width = 260;
            pnlList.BackColor = Color.FromArgb(26, 26, 34);

            lvScripts.Dock = DockStyle.Top;
            lvScripts.Height = 360;
            lvScripts.View = View.Details;
            lvScripts.FullRowSelect = true;
            lvScripts.GridLines = false;
            lvScripts.BackColor = Color.FromArgb(35, 35, 43);
            lvScripts.ForeColor = Color.FromArgb(220, 220, 230);
            lvScripts.Font = new Font("Consolas", 9);
            lvScripts.Columns.Add("Name", 130);
            lvScripts.Columns.Add("Type", 55);
            lvScripts.Columns.Add("Size", 55);
            lvScripts.Columns.Add("Modified", 115);

            lblListStatus.AutoSize = false;
            lblListStatus.Height = 22;
            lblListStatus.Dock = DockStyle.Bottom;
            lblListStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblListStatus.ForeColor = Color.FromArgb(150, 150, 160);
            lblListStatus.Font = new Font("Consolas", 9);
            lblListStatus.Padding = new Padding(6, 0, 0, 0);

            btnNewNse.Dock = DockStyle.Bottom;
            btnNewNse.Height = 28;
            btnNewNse.Text = "+ New NSE (Lua)";
            btnNewNse.BackColor = Color.FromArgb(34, 140, 60);
            btnNewNse.ForeColor = Color.White;
            btnNewNse.FlatStyle = FlatStyle.Flat;
            btnNewNse.FlatAppearance.BorderSize = 0;

            btnNewPy.Dock = DockStyle.Bottom;
            btnNewPy.Height = 28;
            btnNewPy.Text = "+ New Python";
            btnNewPy.BackColor = Color.FromArgb(34, 140, 60);
            btnNewPy.ForeColor = Color.White;
            btnNewPy.FlatStyle = FlatStyle.Flat;
            btnNewPy.FlatAppearance.BorderSize = 0;

            btnRefreshList.Dock = DockStyle.Bottom;
            btnRefreshList.Height = 24;
            btnRefreshList.Text = "Refresh";
            btnRefreshList.BackColor = Color.FromArgb(60, 60, 70);
            btnRefreshList.ForeColor = Color.White;
            btnRefreshList.FlatStyle = FlatStyle.Flat;
            btnRefreshList.FlatAppearance.BorderSize = 0;

            // Dock order: bottom stack is added in reverse order of how
            // they should appear from top to bottom.
            pnlList.Controls.Add(lvScripts);
            pnlList.Controls.Add(lblListStatus);
            pnlList.Controls.Add(btnNewNse);
            pnlList.Controls.Add(btnNewPy);
            pnlList.Controls.Add(btnRefreshList);

            // Right side: editor + toolbar
            lblEditorHeader.AutoSize = false;
            lblEditorHeader.Height = 26;
            lblEditorHeader.Dock = DockStyle.Top;
            lblEditorHeader.BackColor = Color.FromArgb(26, 26, 34);
            lblEditorHeader.ForeColor = Color.FromArgb(220, 220, 230);
            lblEditorHeader.Font = new Font("Consolas", 10, FontStyle.Bold);
            lblEditorHeader.Text = "(no file open)";
            lblEditorHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblEditorHeader.Padding = new Padding(8, 0, 0, 0);

            rtbEditor.Dock = DockStyle.Fill;
            rtbEditor.BackColor = Color.FromArgb(18, 18, 22);
            rtbEditor.ForeColor = Color.FromArgb(220, 220, 230);
            rtbEditor.Font = new Font("Consolas", 10);
            rtbEditor.WordWrap = false;
            rtbEditor.AcceptsTab = true;
            rtbEditor.BorderStyle = BorderStyle.None;

            lblEditorStatus.AutoSize = false;
            lblEditorStatus.Height = 22;
            lblEditorStatus.Dock = DockStyle.Bottom;
            lblEditorStatus.BackColor = Color.FromArgb(26, 26, 34);
            lblEditorStatus.ForeColor = Color.FromArgb(150, 150, 160);
            lblEditorStatus.Font = new Font("Consolas", 9);
            lblEditorStatus.Text = "Ready";
            lblEditorStatus.Padding = new Padding(8, 0, 0, 0);

            // Toolbar at bottom of editor
            var pnlToolbar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                BackColor = Color.FromArgb(26, 26, 34)
            };

            btnSave.Location = new Point(8, 4);
            btnSave.Size = new Size(70, 28);
            btnSave.Text = "Save";
            btnSave.BackColor = Color.FromArgb(34, 140, 60);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;

            btnDelete.Location = new Point(84, 4);
            btnDelete.Size = new Size(70, 28);
            btnDelete.Text = "Delete";
            btnDelete.BackColor = Color.FromArgb(160, 40, 40);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;

            btnValidate.Location = new Point(160, 4);
            btnValidate.Size = new Size(80, 28);
            btnValidate.Text = "Validate";
            btnValidate.BackColor = Color.FromArgb(40, 80, 140);
            btnValidate.ForeColor = Color.White;
            btnValidate.FlatStyle = FlatStyle.Flat;
            btnValidate.FlatAppearance.BorderSize = 0;

            pnlToolbar.Controls.Add(btnSave);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnValidate);

            tabEditor.Controls.Add(rtbEditor);
            tabEditor.Controls.Add(lblEditorHeader);
            tabEditor.Controls.Add(pnlToolbar);
            tabEditor.Controls.Add(lblEditorStatus);
            tabEditor.Controls.Add(pnlList);

            // ── Test tab ──────────────────────────────────────────────
            tabTest.Text = "Test";
            tabTest.BackColor = Color.FromArgb(30, 30, 38);

            btnTest.Location = new Point(12, 12);
            btnTest.Size = new Size(200, 32);
            btnTest.Text = "Run against 127.0.0.1";
            btnTest.BackColor = Color.FromArgb(40, 80, 140);
            btnTest.ForeColor = Color.White;
            btnTest.FlatStyle = FlatStyle.Flat;
            btnTest.FlatAppearance.BorderSize = 0;

            lblTestStatus.AutoSize = true;
            lblTestStatus.Location = new Point(220, 20);
            lblTestStatus.ForeColor = Color.FromArgb(150, 150, 160);
            lblTestStatus.Text = "No test yet.";

            rtbTestOutput.Location = new Point(12, 56);
            rtbTestOutput.Size = new Size(770, 460);
            rtbTestOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbTestOutput.BackColor = Color.FromArgb(18, 18, 22);
            rtbTestOutput.ForeColor = Color.FromArgb(180, 220, 180);
            rtbTestOutput.Font = new Font("Consolas", 9);
            rtbTestOutput.ReadOnly = true;
            rtbTestOutput.WordWrap = false;
            rtbTestOutput.ScrollBars = RichTextBoxScrollBars.Both;

            tabTest.Controls.Add(rtbTestOutput);
            tabTest.Controls.Add(lblTestStatus);
            tabTest.Controls.Add(btnTest);

            // ── Tabs container ────────────────────────────────────────
            tabs.Dock = DockStyle.Fill;
            tabs.TabPages.Add(tabEditor);
            tabs.TabPages.Add(tabTest);

            ClientSize = new Size(800, 560);
            Controls.Add(tabs);
            Font = new Font("Segoe UI", 9);
            Text = "Script Manager";
            StartPosition = FormStartPosition.CenterParent;

            ResumeLayout(false);
            PerformLayout();
        }

        private TabControl tabs;
        private TabPage    tabEditor;
        private TabPage    tabTest;
        private Panel      pnlList;
        private ListView   lvScripts;
        private Label      lblListStatus;
        private Button     btnNewNse;
        private Button     btnNewPy;
        private Button     btnRefreshList;
        private Label      lblEditorHeader;
        private RichTextBox rtbEditor;
        private Button     btnSave;
        private Button     btnDelete;
        private Button     btnValidate;
        private Label      lblEditorStatus;
        private Button     btnTest;
        private Label      lblTestStatus;
        private RichTextBox rtbTestOutput;
    }
}
