using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwissArmyKnife.Tools;

namespace SwissArmyKnife
{
    public partial class ScriptManagerForm : Form
    {
        private readonly int _userId;
        private readonly bool _startOnTestTab;

        // Currently open file
        private string? _currentPath;
        private string? _currentType;   // "nse" or "py"

        // Syntax highlight keywords (small set — the whole Lua/Python grammar
        // would be overkill; the editor is a helper, not an IDE).
        private static readonly string[] LuaKeywords = {
            "and","break","do","else","elseif","end","false","for","function",
            "if","in","local","nil","not","or","repeat","return","then","true",
            "until","while"
        };
        private static readonly string[] PyKeywords = {
            "and","as","assert","async","await","break","class","continue","def",
            "del","elif","else","except","False","finally","for","from","global",
            "if","import","in","is","lambda","None","nonlocal","not","or","pass",
            "raise","return","True","try","while","with","yield"
        };

        private bool _suppressSelectionChanged;

        public ScriptManagerForm(int userId) : this(userId, false) { }

        public ScriptManagerForm(int userId, bool startOnTestTab)
        {
            InitializeComponent();
            _userId = userId;
            _startOnTestTab = startOnTestTab;

            Load += ScriptManagerForm_Load;
            rtbEditor.TextChanged += RtbEditor_TextChanged;
            lvScripts.SelectedIndexChanged += LvScripts_SelectedIndexChanged;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnValidate.Click += BtnValidate_Click;
            btnTest.Click += BtnTest_Click;
            btnNewNse.Click += BtnNewNse_Click;
            btnNewPy.Click += BtnNewPy_Click;
            btnRefreshList.Click += (_, _) => RefreshScriptList();
        }

        private void ScriptManagerForm_Load(object sender, EventArgs e)
        {
            RefreshScriptList();
            if (_startOnTestTab && tabs.TabPages.Count > 1)
                tabs.SelectedIndex = 1;
        }

        // ── Script list ───────────────────────────────────────────────────

        private void RefreshScriptList()
        {
            try
            {
                lvScripts.Items.Clear();

                var nse = ScriptLocator.ListNseScripts();
                foreach (var path in nse)
                    AddScriptRow(path, "NSE");

                var py = ScriptLocator.ListMitmAddons();
                foreach (var path in py)
                    AddScriptRow(path, "Python");

                lblListStatus.Text = $"{nse.Length} NSE, {py.Length} Python";
            }
            catch (Exception ex)
            {
                lblListStatus.Text = "list failed: " + ex.Message;
            }
        }

        private void AddScriptRow(string path, string type)
        {
            try
            {
                var fi = new FileInfo(path);
                var item = new ListViewItem(fi.Name) { Tag = path };
                item.SubItems.Add(type);
                item.SubItems.Add($"{fi.Length} B");
                item.SubItems.Add(fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                lvScripts.Items.Add(item);
            }
            catch { /* skip unreadable */ }
        }

        private void LvScripts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvScripts.SelectedItems.Count == 0) return;
            if (lvScripts.SelectedItems[0].Tag is not string path) return;

            LoadScriptIntoEditor(path);
        }

        private void LoadScriptIntoEditor(string path)
        {
            try
            {
                _currentPath = path;
                _currentType = path.EndsWith(".nse", StringComparison.OrdinalIgnoreCase)
                    ? "nse" : "py";

                _suppressSelectionChanged = true;
                rtbEditor.Text = File.ReadAllText(path);
                _suppressSelectionChanged = false;

                lblEditorHeader.Text = $"{Path.GetFileName(path)}  ({_currentType})";
                HighlightSyntax();
                lblEditorStatus.Text = $"Loaded from {path}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── New / Save / Delete ──────────────────────────────────────────

        private void BtnNewNse_Click(object sender, EventArgs e) => NewScript("nse");

        private void BtnNewPy_Click(object sender, EventArgs e)  => NewScript("py");

        private void NewScript(string type)
        {
            string suggested = type == "nse" ? "my-scan.nse" : "my_addon.py";

            using var dlg = new InputBoxForm(
                type == "nse"
                    ? "New NSE script name (must end in .nse):"
                    : "New Python addon name (must end in .py):",
                suggested);

            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            string name = dlg.Value.Trim();
            if (string.IsNullOrWhiteSpace(name)) return;

            if (type == "nse" && !name.EndsWith(".nse", StringComparison.OrdinalIgnoreCase))
                name += ".nse";
            if (type == "py" && !name.EndsWith(".py", StringComparison.OrdinalIgnoreCase))
                name += ".py";

            string dir = type == "nse" ? ScriptLocator.NseScriptsDir : ScriptLocator.MitmAddonsDir;
            Directory.CreateDirectory(dir);
            string fullPath = Path.Combine(dir, name);

            if (File.Exists(fullPath))
            {
                var overwrite = MessageBox.Show(
                    $"'{name}' already exists. Overwrite?",
                    "Overwrite", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (overwrite != DialogResult.Yes) return;
            }

            string template = type == "nse" ? NseTemplate() : PyTemplate();
            File.WriteAllText(fullPath, template);

            RefreshScriptList();
            LoadScriptIntoEditor(fullPath);
            lblEditorStatus.Text = $"Created {name}";
        }

        private static string NseTemplate() =>
@"-- Custom NSE script — read more at https://nmap.org/book/nse.html
-- Required sections: portrule or hostrule, plus an action function.

local shortport = require 'shortport'
local stdnse    = require 'stdnse'

description = [[
  Short description of what this script checks.
]]

author = 'Tool Manager'
license = 'Same as Nmap'
categories = {'safe'}

-- Run only against HTTP ports (or change to any rule you need).
portrule = shortport.http

action = function(host, port)
  return 'hello from custom script against ' .. host.ip .. ':' .. tostring(port.number)
end
";

        private static string PyTemplate() =>
@"# mitmproxy addon — read more at https://docs.mitmproxy.org/stable/addons-examples/
# Save this file to user-scripts/mitmproxy/, then launch mitmdump -s <path>.

from mitmproxy import http

class MyAddon:
    def response(self, flow: http.HTTPFlow) -> None:
        # Called after the response is received from the server.
        # Example: tag requests to a specific host with a header.
        pass

addons = [MyAddon()]
";

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentPath))
            {
                MessageBox.Show("No script open. Use 'New NSE' or 'New Python', or select from the list.",
                    "Nothing to save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                File.WriteAllText(_currentPath, rtbEditor.Text);
                lblEditorStatus.Text = $"Saved {Path.GetFileName(_currentPath)} " +
                                       $"at {DateTime.Now:HH:mm:ss}";
                RefreshScriptList();

                // Re-select the row so it stays highlighted after refresh.
                foreach (ListViewItem it in lvScripts.Items)
                {
                    if (it.Tag is string p && p == _currentPath)
                    {
                        it.Selected = true;
                        it.EnsureVisible();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentPath)) return;

            var confirm = MessageBox.Show(
                $"Delete '{Path.GetFileName(_currentPath)}'?\n\n" +
                "This removes the file from user-scripts/. It cannot be undone.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                File.Delete(_currentPath);
                _currentPath = null;
                _currentType = null;
                rtbEditor.Clear();
                lblEditorHeader.Text = "(no file open)";
                lblEditorStatus.Text = "Deleted";
                RefreshScriptList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Delete failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Validate ─────────────────────────────────────────────────────

        private async void BtnValidate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentPath))
            {
                MessageBox.Show("Open a script first.", "Nothing to validate",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Save first so we validate what's on screen.
            try
            {
                File.WriteAllText(_currentPath, rtbEditor.Text);
                lblEditorStatus.Text = "Saved before validation.";
            }
            catch { /* fall through; validation will read the stale file */ }

            lblEditorStatus.Text = "Validating...";
            btnValidate.Enabled = false;
            try
            {
                var (ok, output) = await ValidateScriptAsync(_currentPath, _currentType!);
                lblEditorStatus.Text = ok ? "Validation: OK" : "Validation: FAILED";

                MessageBox.Show(
                    output,
                    ok ? "Validation passed" : "Validation failed",
                    MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            }
            finally
            {
                btnValidate.Enabled = true;
            }
        }

        private async Task<(bool ok, string output)> ValidateScriptAsync(string path, string type)
        {
            if (type == "nse")
            {
                return await RunProcessAsync(
                    ToolLocator.NmapExe ?? "nmap",
                    $"--script-check \"{path}\"",
                    workingDir: null,
                    timeoutMs: 10_000);
            }

            // Python: prefer bundled python.exe inside mitmproxy, otherwise PATH.
            string python = FindPythonExe();
            if (python == null)
                return (false, "python.exe not found — install Python or mitmproxy to validate .py addons.");

            return await RunProcessAsync(
                python,
                $"-m py_compile \"{path}\"",
                workingDir: Path.GetDirectoryName(python),
                timeoutMs: 15_000);
        }

        private static string? FindPythonExe()
        {
            // Bundled mitmproxy python (in bin/tools/mitmproxy/_internal/python.exe)
            string bundled = Path.Combine(ToolLocator.MitmDir, "_internal", "python.exe");
            if (File.Exists(bundled)) return bundled;

            // PATH fallback
            try
            {
                using var proc = Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c where python",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true
                });
                proc?.WaitForExit(2000);
                if (proc?.ExitCode == 0)
                {
                    string output = proc.StandardOutput.ReadToEnd();
                    var first = output.Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                    if (first != null) return first.Trim();
                }
            }
            catch { }
            return null;
        }

        // ── Test against 127.0.0.1 ───────────────────────────────────────

        private async void BtnTest_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentPath))
            {
                MessageBox.Show("Open a script first.", "Nothing to test",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_currentType == "py")
            {
                MessageBox.Show(
                    "Python addons are tested via mitmdump, not nmap.\n\n" +
                    "Save the file, then open Premium User → Traffic Interception " +
                    "and point it at this addon path.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Save before testing.
            try { File.WriteAllText(_currentPath, rtbEditor.Text); } catch { }

            rtbTestOutput.Clear();
            lblTestStatus.Text = "Running against 127.0.0.1 ...";
            btnTest.Enabled = false;
            try
            {
                string nmapArgs =
                    $"-sT -p 80 --script \"{_currentPath}\" --script-timeout 15s 127.0.0.1";

                string nmapExe = ToolLocator.NmapExe ?? "nmap";
                var (_, output) = await RunProcessAsync(nmapExe, nmapArgs, null, 30_000);

                rtbTestOutput.Text = output;
                lblTestStatus.Text = "Test finished.";
            }
            finally
            {
                btnTest.Enabled = true;
            }
        }

        // ── Process runner ───────────────────────────────────────────────

        private static async Task<(bool ok, string output)> RunProcessAsync(
            string fileName, string arguments, string? workingDir, int timeoutMs)
        {
            var sb = new StringBuilder();
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8,
                    WorkingDirectory = workingDir ?? ""
                };

                using var proc = new Process { StartInfo = psi };
                proc.OutputDataReceived += (_, e) => { if (e.Data != null) sb.AppendLine(e.Data); };
                proc.ErrorDataReceived  += (_, e) => { if (e.Data != null) sb.AppendLine(e.Data); };

                proc.Start();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();

                var completed = await Task.Run(() => proc.WaitForExit(timeoutMs));
                if (!completed)
                {
                    try { proc.Kill(entireProcessTree: true); } catch { }
                    sb.AppendLine($"[timed out after {timeoutMs} ms]");
                    return (false, sb.ToString());
                }

                // Give the async readers a moment to drain.
                await Task.Delay(100);

                return (proc.ExitCode == 0, sb.ToString());
            }
            catch (Exception ex)
            {
                return (false, $"{fileName} failed to start: {ex.Message}");
            }
        }

        // ── Syntax highlighting ──────────────────────────────────────────

        private void RtbEditor_TextChanged(object sender, EventArgs e)
        {
            if (_suppressSelectionChanged) return;
            if (rtbEditor.TextLength == 0) return;

            // Debounce: only re-highlight when there's a reasonable pause.
            // Simpler: just highlight directly — the files are small enough
            // that the cost is invisible.
            HighlightSyntax();
        }

        private void HighlightSyntax()
        {
            if (string.IsNullOrEmpty(_currentType)) return;

            _suppressSelectionChanged = true;
            try
            {
                // Remember caret and scroll position so highlighting doesn't
                // jump the cursor back to the top.
                int caret   = rtbEditor.SelectionStart;
                int selLen  = rtbEditor.SelectionLength;
                int firstVis = rtbEditor.GetCharIndexFromPosition(new Point(0, 0));

                // Start with default colour.
                rtbEditor.SelectAll();
                rtbEditor.SelectionColor = Color.FromArgb(220, 220, 230);
                rtbEditor.Select(0, 0);

                string text = rtbEditor.Text;
                var keywords = _currentType == "nse" ? LuaKeywords : PyKeywords;

                // Comments
                var commentPattern = _currentType == "nse" ? "--[^\r\n]*" : "#[^\r\n]*";
                HighlightMatches(text, commentPattern,
                    Color.FromArgb(120, 160, 120));

                // Strings (single and double quoted, no escapes to keep regex simple)
                HighlightMatches(text, @"""[^""\r\n]*""", Color.FromArgb(220, 180, 100));
                HighlightMatches(text, @"'[^'\r\n]*'", Color.FromArgb(220, 180, 100));

                // Keywords
                var kwPattern = $@"\b({string.Join("|", keywords)})\b";
                HighlightMatches(text, kwPattern, Color.FromArgb(140, 180, 255));

                // Restore selection
                rtbEditor.Select(Math.Min(caret, rtbEditor.TextLength), 0);
                rtbEditor.ScrollToCaret();
            }
            catch { /* highlighting is best-effort */ }
            finally
            {
                _suppressSelectionChanged = false;
            }
        }

        private void HighlightMatches(string text, string pattern, Color color)
        {
            foreach (Match m in Regex.Matches(text, pattern))
            {
                rtbEditor.Select(m.Index, m.Length);
                rtbEditor.SelectionColor = color;
            }
            rtbEditor.Select(0, 0);
        }
    }
}
