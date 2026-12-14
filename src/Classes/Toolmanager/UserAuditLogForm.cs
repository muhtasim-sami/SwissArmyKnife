using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class UserAuditLogForm : Form
    {
        private readonly int _userId;

        public UserAuditLogForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            Load += (_, _) => LoadLogs();
        }

        private void LoadLogs()
        {
            try
            {
                lvLogs.Items.Clear();

                // GetAuditLogs returns all users' entries. Filter to this user.
                var logs = DatabaseQueries.GetAuditLogs(500)
                    .Where(e => e.UserId == _userId)
                    .ToList();

                foreach (var log in logs)
                {
                    var item = new ListViewItem(log.AuditId.ToString());
                    item.SubItems.Add(log.Action ?? "");
                    item.SubItems.Add(log.TargetType ?? "");
                    item.SubItems.Add(log.TargetId ?? "");
                    item.SubItems.Add(log.Details ?? "");
                    item.SubItems.Add(log.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                    lvLogs.Items.Add(item);
                }

                lblStatus.Text = $"{logs.Count} entr(y/ies) — showing your last 500 actions";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e) => LoadLogs();
    }
}
