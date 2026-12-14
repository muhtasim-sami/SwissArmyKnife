using System;
using System.Drawing;
using System.Text;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class AnalyticsDashboardForm : Form
    {
        private readonly int _userId;

        public AnalyticsDashboardForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            Load += (_, _) => LoadAnalytics();
        }

        private void LoadAnalytics()
        {
            try
            {
                var snap = DatabaseQueries.GetAnalyticsSnapshot(_userId);
                var sb = new StringBuilder();

                sb.AppendLine("ANALYTICS DASHBOARD");
                sb.AppendLine(new string('=', 55));
                sb.AppendLine();

                sb.AppendLine("SCAN VOLUME");
                sb.AppendLine(new string('-', 40));
                sb.AppendLine($"  Total scans (all time)   : {snap.TotalScans}");
                sb.AppendLine($"  Last 7 days              : {snap.ScansLast7Days}");
                sb.AppendLine($"  Last 30 days             : {snap.ScansLast30Days}");
                sb.AppendLine($"  Network scans            : {snap.NetworkScans}");
                sb.AppendLine($"  Web scans                : {snap.WebScans}");
                sb.AppendLine();

                sb.AppendLine("RESULTS");
                sb.AppendLine(new string('-', 40));
                sb.AppendLine($"  Hosts discovered         : {snap.TotalHostsDiscovered}");
                sb.AppendLine($"  Open ports found         : {snap.TotalOpenPorts}");
                sb.AppendLine();

                sb.AppendLine("TOP TARGETS (most scanned)");
                sb.AppendLine(new string('-', 40));
                if (snap.TopTargets.Count == 0)
                    sb.AppendLine("  (no data)");
                else
                    foreach (var (target, count) in snap.TopTargets)
                        sb.AppendLine($"  {target,-40} {count,3} scan(s)");
                sb.AppendLine();

                sb.AppendLine("TOP OPEN PORTS");
                sb.AppendLine(new string('-', 40));
                if (snap.TopPorts.Count == 0)
                    sb.AppendLine("  (no data)");
                else
                    foreach (var (port, svc, count) in snap.TopPorts)
                        sb.AppendLine($"  {port,-6} {svc,-20} {count,3} host(s)");
                sb.AppendLine();

                sb.AppendLine("DAILY ACTIVITY (last 14 days)");
                sb.AppendLine(new string('-', 40));
                if (snap.DailyCounts.Count == 0)
                {
                    sb.AppendLine("  (no scans in the last 14 days)");
                }
                else
                {
                    int max = 1;
                    foreach (var (_, c) in snap.DailyCounts) if (c > max) max = c;
                    foreach (var (day, count) in snap.DailyCounts)
                    {
                        int barLen = (int)Math.Round((double)count / max * 30);
                        string bar = new string('█', barLen);
                        sb.AppendLine($"  {day:MM-dd}  {bar,-30} {count}");
                    }
                }
                sb.AppendLine();

                sb.AppendLine("RECOMMENDATIONS");
                sb.AppendLine(new string('-', 40));
                if (snap.TotalScans == 0)
                    sb.AppendLine("  • Run your first scan to populate analytics.");
                else if (snap.ScansLast7Days == 0)
                    sb.AppendLine("  • No scans in the last week — schedule recurring scans.");
                else
                    sb.AppendLine("  • Schedule weekly scans for continuous monitoring.");
                if (snap.TopPorts.Count > 0)
                    sb.AppendLine($"  • Review port {snap.TopPorts[0].port} ({snap.TopPorts[0].service}) " +
                                  "across hosts for risk.");

                rtbAnalytics.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                rtbAnalytics.Text = $"Failed to load analytics:\n{ex.Message}";
            }
        }
    }
}
