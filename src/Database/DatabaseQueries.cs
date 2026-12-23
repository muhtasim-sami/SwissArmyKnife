using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;
using SwissArmyKnife.NetworkScanning;
using SwissArmyKnife.WebPentest;

namespace Database
{
    public static class DatabaseQueries
    {
        private static string connectionString = ";UID:Login ID=?;PWD:Password=?;Trusted_Connection:Use Integrated Security=?;*APP:AppName=?;*WSID:WorkStation ID=?;";
          // "Server=localhost;Database=SwissArmyKnife;Integrated Security=True;TrustServerCertificate=True;";

        #region Helper Methods

        private static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        private static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        #endregion

        #region User Authentication

        public class UserInfo
        {
            public int UserId { get; set; }
            public string Username { get; set; }
            public string Role { get; set; }
            public int RoleId { get; set; }
            public bool IsActive { get; set; }
            public string Email { get; set; }
            public DateTime? LastLogin { get; set; }
        }

        public static UserInfo AuthenticateUser(string username, string password)
        {
            string hashedPassword = HashPassword(password);

            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT u.UserId, u.Username, u.Email, u.RoleId, r.Name as RoleName, u.IsActive, u.LastLogin
                    FROM dbo.Users u
                    INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
                    WHERE u.Username = @Username AND u.PasswordHash = @PasswordHash";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserInfo
                            {
                                UserId = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Email = reader.IsDBNull(2) ? null : reader.GetString(2),
                                RoleId = reader.GetInt32(3),
                                Role = reader.GetString(4),
                                IsActive = reader.GetBoolean(5),
                                LastLogin = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static void UpdateLastLogin(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "UPDATE dbo.Users SET LastLogin = @LastLogin WHERE UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@LastLogin", DateTime.UtcNow);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool UsernameExists(string username)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public static bool EmailExists(string email)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT COUNT(1) FROM dbo.Users WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    conn.Open();
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public static bool RegisterUser(string username, string email, string password, int roleId)
        {
            string hashedPassword = HashPassword(password);

            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.Users (Username, PasswordHash, Email, RoleId, IsActive, CreatedAt)
                    VALUES (@Username, @PasswordHash, @Email, @RoleId, 1, @CreatedAt)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@RoleId", roleId);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        #endregion

        #region Roles

        public static int GetRoleId(string roleName)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT RoleId FROM dbo.Roles WHERE Name = @RoleName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleName", roleName);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? (int)result : 1;
                }
            }
        }

        public static List<string> GetAllRoles()
        {
            List<string> roles = new List<string>();
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT Name FROM dbo.Roles ORDER BY RoleId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(reader.GetString(0));
                        }
                    }
                }
            }
            return roles;
        }

        #endregion

        #region Audit Log

        public static void LogAudit(int userId, string action, string targetType, string targetId, string details)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.AuditLog (UserId, Action, TargetType, TargetId, Details, CreatedAt)
                    VALUES (@UserId, @Action, @TargetType, @TargetId, @Details, @CreatedAt)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId > 0 ? (object)userId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Action", action);
                    cmd.Parameters.AddWithValue("@TargetType", targetType ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TargetId", targetId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Details", details ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public class AuditEntry
        {
            public int AuditId { get; set; }
            public int? UserId { get; set; }
            public string Username { get; set; }
            public string Action { get; set; }
            public string TargetType { get; set; }
            public string TargetId { get; set; }
            public string Details { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public static List<AuditEntry> GetAuditLogs(int limit = 100)
        {
            List<AuditEntry> logs = new List<AuditEntry>();
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT TOP (@Limit) a.AuditId, a.UserId, u.Username, a.Action, a.TargetType, a.TargetId, a.Details, a.CreatedAt
                    FROM dbo.AuditLog a
                    LEFT JOIN dbo.Users u ON a.UserId = u.UserId
                    ORDER BY a.CreatedAt DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Limit", limit);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            logs.Add(new AuditEntry
                            {
                                AuditId = reader.GetInt32(0),
                                UserId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                                Username = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Action = reader.GetString(3),
                                TargetType = reader.IsDBNull(4) ? null : reader.GetString(4),
                                TargetId = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Details = reader.IsDBNull(6) ? null : reader.GetString(6),
                                CreatedAt = reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }
            return logs;
        }

        #endregion

        #region Scans

        public class ScanInfo
        {
            public int ScanId { get; set; }
            public int? UserId { get; set; }
            public string Username { get; set; }
            public string Type { get; set; }
            public string Target { get; set; }
            public string Mode { get; set; }
            public string Options { get; set; }
            public DateTime? StartTime { get; set; }
            public DateTime? EndTime { get; set; }
            public string Status { get; set; }
            public string ResultReference { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public static int InsertScan(int userId, string type, string target, string mode, string options, string status)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.Scans (UserId, Type, Target, Mode, Options, Status, StartTime, CreatedAt)
                    VALUES (@UserId, @Type, @Target, @Mode, @Options, @Status, @StartTime, @CreatedAt);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId > 0 ? (object)userId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@Target", target);
                    cmd.Parameters.AddWithValue("@Mode", mode ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Options", options ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@StartTime", DateTime.UtcNow);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateScanStatus(int scanId, string status, DateTime? endTime = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "UPDATE dbo.Scans SET Status = @Status, EndTime = @EndTime WHERE ScanId = @ScanId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@EndTime", endTime ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ScanId", scanId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<ScanInfo> GetUserScans(int userId, int daysLimit = 0)
        {
            List<ScanInfo> scans = new List<ScanInfo>();
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT s.ScanId, s.UserId, u.Username, s.Type, s.Target, s.Mode, s.Options, 
                           s.StartTime, s.EndTime, s.Status, s.ResultReference, s.CreatedAt
                    FROM dbo.Scans s
                    LEFT JOIN dbo.Users u ON s.UserId = u.UserId
                    WHERE s.UserId = @UserId";

                if (daysLimit > 0)
                    query += " AND s.StartTime >= DATEADD(DAY, -@DaysLimit, GETUTCDATE())";

                query += " ORDER BY s.StartTime DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    if (daysLimit > 0)
                        cmd.Parameters.AddWithValue("@DaysLimit", daysLimit);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            scans.Add(new ScanInfo
                            {
                                ScanId = reader.GetInt32(0),
                                UserId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                                Username = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Type = reader.GetString(3),
                                Target = reader.GetString(4),
                                Mode = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Options = reader.IsDBNull(6) ? null : reader.GetString(6),
                                StartTime = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7),
                                EndTime = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                                Status = reader.GetString(9),
                                ResultReference = reader.IsDBNull(10) ? null : reader.GetString(10),
                                CreatedAt = reader.GetDateTime(11)
                            });
                        }
                    }
                }
            }
            return scans;
        }

        public static int GetUserScanCountToday(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT COUNT(1) FROM dbo.Scans 
                    WHERE UserId = @UserId AND StartTime >= DATEADD(DAY, 0, GETUTCDATE())";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public static int GetUserTotalScanCount(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT COUNT(1) FROM dbo.Scans WHERE UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public static bool UpdateScanNotes(int scanId, int userId, string notes)
        {
            using (SqlConnection conn = GetConnection())
            {
          string query = @"UPDATE dbo.Scans
               SET Notes = @Notes
               WHERE ScanId = @ScanId AND UserId = @UserId";
          using (SqlCommand cmd = new SqlCommand(query, conn))
          {
              cmd.Parameters.AddWithValue("@Notes", notes ?? (object)DBNull.Value);
              cmd.Parameters.AddWithValue("@ScanId", scanId);
              cmd.Parameters.AddWithValue("@UserId", userId);
              conn.Open();
              return cmd.ExecuteNonQuery() > 0;
          }
            }
        }

        public static bool DeleteUserScan(int scanId, int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
          // Cascades delete HostResults and PortResults via the FK ON DELETE CASCADE
          string query = "DELETE FROM dbo.Scans WHERE ScanId = @ScanId AND UserId = @UserId";
          using (SqlCommand cmd = new SqlCommand(query, conn))
          {
              cmd.Parameters.AddWithValue("@ScanId", scanId);
              cmd.Parameters.AddWithValue("@UserId", userId);
              conn.Open();
              return cmd.ExecuteNonQuery() > 0;
          }
            }
        }

        // Populate the Hosts Up / Open Ports counts for the history list.
        public static int GetHostCountForScan(int scanId)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.HostResults WHERE ScanId = @ScanId", conn);
            cmd.Parameters.AddWithValue("@ScanId", scanId);
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public static int GetOpenPortCountForScan(int scanId)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT COUNT(1) FROM dbo.PortResults p
                INNER JOIN dbo.HostResults h ON p.HostResultId = h.HostResultId
                WHERE h.ScanId = @ScanId", conn);
            cmd.Parameters.AddWithValue("@ScanId", scanId);
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        // Update a scheduled scan's NextRun / Enabled state.
        public static bool UpdateScheduledScan(int scheduleId, int userId, bool enabled, DateTime? nextRun)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
                UPDATE dbo.ScheduledScans
                SET Enabled = @Enabled, NextRun = @NextRun
                WHERE ScheduleId = @ScheduleId AND UserId = @UserId", conn);
            cmd.Parameters.AddWithValue("@Enabled", enabled);
            cmd.Parameters.AddWithValue("@NextRun", nextRun.HasValue ? (object)nextRun.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
            cmd.Parameters.AddWithValue("@UserId", userId);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        // Load a single saved config so the scan form can be pre-filled.
        public static SavedConfigInfo GetConfigurationById(int configId, int userId)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT ConfigId, UserId, Name, Options, CreatedAt
                FROM dbo.SavedConfigs
                WHERE ConfigId = @ConfigId AND UserId = @UserId", conn);
            cmd.Parameters.AddWithValue("@ConfigId", configId);
            cmd.Parameters.AddWithValue("@UserId", userId);
            conn.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new SavedConfigInfo
            {
                ConfigId  = r.GetInt32(0),
                UserId    = r.GetInt32(1),
                Name      = r.GetString(2),
                Options   = r.GetString(3),
                CreatedAt = r.GetDateTime(4)
            };
        }

        // Convenience wrapper: persist an nmap result into Scans/HostResults/PortResults.
        public static int PersistScanResult(
            int userId, string type, string target, string mode,
            string optionsJson, IList<HostResult> hosts, string notes = null)
        {
            int scanId = InsertScan(userId, type, target, mode, optionsJson, "Running");
            try
            {
                foreach (var h in hosts)
                {
                    int hostId = InsertHostResult(
                        scanId, h.IpAddress,
                        string.IsNullOrEmpty(h.Hostname) ? null : h.Hostname,
                        h.IsAlive,
                        h.PingMs > 0 ? (int?)h.PingMs : null,
                        string.IsNullOrEmpty(h.OsHint) ? null : h.OsHint);

                    foreach (var p in h.OpenPorts)
                    {
                        InsertPortResult(
                            hostId, p.Port, p.Protocol, p.ServiceName,
                            string.IsNullOrEmpty(p.Banner) ? null : p.Banner,
                            p.ResponseMs > 0 ? (int?)p.ResponseMs : null);
                    }
                }

                if (!string.IsNullOrEmpty(notes))
                    UpdateScanNotes(scanId, userId, notes);

                UpdateScanStatus(scanId, "Completed", DateTime.UtcNow);
                return scanId;
            }
            catch
            {
                UpdateScanStatus(scanId, "Error", DateTime.UtcNow);
                throw;
            }
        }

        public static class ScanRecordPersister
        {
            // Persist an entire NmapRunner result set into Scans/HostResults/PortResults
            public static int Persist(int userId, string target, string mode, string optionsJson,
                    IList<SwissArmyKnife.NetworkScanning.HostResult> hosts,
                    string notes = null)
            {
          int scanId = InsertScan(userId, "Network", target, mode, optionsJson, "Done");

          try
          {
              foreach (var h in hosts)
              {
            int hostId = InsertHostResult(
                scanId,
                h.IpAddress,
                string.IsNullOrEmpty(h.Hostname) ? null : h.Hostname,
                h.IsAlive,
                h.PingMs > 0 ? (int?)h.PingMs : null,
                string.IsNullOrEmpty(h.OsHint) ? null : h.OsHint);

            foreach (var p in h.OpenPorts)
            {
                InsertPortResult(
              hostId,
              p.Port,
              p.Protocol,
              p.ServiceName,
              string.IsNullOrEmpty(p.Banner) ? null : p.Banner,
              p.ResponseMs > 0 ? (int?)p.ResponseMs : null);
            }
              }

              if (!string.IsNullOrEmpty(notes))
            UpdateScanNotes(scanId, userId, notes);

              UpdateScanStatus(scanId, "Done", DateTime.UtcNow);
              return scanId;
          }
          catch
          {
              UpdateScanStatus(scanId, "Error", DateTime.UtcNow);
              throw;
          }
            }
        }


        // Load the full host+port tree for a scan, for the history drill-down
        // and for the compare form's diff.
        public static List<(HostResultInfo host, List<PortResultInfo> ports)> GetScanTree(int scanId, int userId)
        {
            var result = new List<(HostResultInfo, List<PortResultInfo>)>();

            // Verify ownership first
            using (var conn = GetConnection())
            {
                using var check = new SqlCommand(
                    "SELECT COUNT(1) FROM dbo.Scans WHERE ScanId = @ScanId AND UserId = @UserId", conn);
                check.Parameters.AddWithValue("@ScanId", scanId);
                check.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                if ((int)check.ExecuteScalar() == 0) return result;
            }

            var hosts = GetHostResultsByScan(scanId);
            foreach (var h in hosts)
            {
                var ports = GetPortResultsByHost(h.HostResultId);
                result.Add((h, ports));
            }
            return result;
        }

        // Aggregate stats for the analytics dashboard.
        public class AnalyticsSnapshot
        {
            public int TotalScans { get; set; }
            public int ScansLast7Days { get; set; }
            public int ScansLast30Days { get; set; }
            public int NetworkScans { get; set; }
            public int WebScans { get; set; }
            public int TotalHostsDiscovered { get; set; }
            public int TotalOpenPorts { get; set; }
            public List<(string target, int count)> TopTargets { get; set; } = new();
            public List<(int port, string service, int count)> TopPorts { get; set; } = new();
            public List<(DateTime day, int count)> DailyCounts { get; set; } = new();
        }

        public static AnalyticsSnapshot GetAnalyticsSnapshot(int userId)
        {
            var snap = new AnalyticsSnapshot();

            using var conn = GetConnection();
            conn.Open();

            // Totals by type
            using (var cmd = new SqlCommand(@"
                SELECT
                    COUNT(1),
                    SUM(CASE WHEN Type = 'Network' THEN 1 ELSE 0 END),
                    SUM(CASE WHEN Type = 'Web'     THEN 1 ELSE 0 END),
                    SUM(CASE WHEN StartTime >= DATEADD(DAY, -7,  SYSUTCDATETIME()) THEN 1 ELSE 0 END),
                    SUM(CASE WHEN StartTime >= DATEADD(DAY, -30, SYSUTCDATETIME()) THEN 1 ELSE 0 END)
                FROM dbo.Scans
                WHERE UserId = @uid", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    snap.TotalScans       = r.GetInt32(0);
                    snap.NetworkScans     = r.IsDBNull(1) ? 0 : r.GetInt32(1);
                    snap.WebScans         = r.IsDBNull(2) ? 0 : r.GetInt32(2);
                    snap.ScansLast7Days   = r.IsDBNull(3) ? 0 : r.GetInt32(3);
                    snap.ScansLast30Days  = r.IsDBNull(4) ? 0 : r.GetInt32(4);
                }
            }

            // Host/port totals across all this user's scans
            using (var cmd = new SqlCommand(@"
                SELECT
                    (SELECT COUNT(1) FROM dbo.HostResults h
                     INNER JOIN dbo.Scans s ON h.ScanId = s.ScanId
                     WHERE s.UserId = @uid),
                    (SELECT COUNT(1) FROM dbo.PortResults p
                     INNER JOIN dbo.HostResults h ON p.HostResultId = h.HostResultId
                     INNER JOIN dbo.Scans s ON h.ScanId = s.ScanId
                     WHERE s.UserId = @uid)", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    snap.TotalHostsDiscovered = r.GetInt32(0);
                    snap.TotalOpenPorts       = r.GetInt32(1);
                }
            }

            // Top targets
            using (var cmd = new SqlCommand(@"
                SELECT TOP 10 Target, COUNT(1) AS Cnt
                FROM dbo.Scans WHERE UserId = @uid
                GROUP BY Target
                ORDER BY Cnt DESC", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    snap.TopTargets.Add((r.GetString(0), r.GetInt32(1)));
            }

            // Top open ports
            using (var cmd = new SqlCommand(@"
                SELECT TOP 10 p.Port, ISNULL(p.ServiceName, 'unknown'), COUNT(1) AS Cnt
                FROM dbo.PortResults p
                INNER JOIN dbo.HostResults h ON p.HostResultId = h.HostResultId
                INNER JOIN dbo.Scans s ON h.ScanId = s.ScanId
                WHERE s.UserId = @uid
                GROUP BY p.Port, p.ServiceName
                ORDER BY Cnt DESC", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    snap.TopPorts.Add((r.GetInt32(0), r.GetString(1), r.GetInt32(2)));
            }

            // Daily counts for the last 14 days
            using (var cmd = new SqlCommand(@"
                SELECT CAST(StartTime AS DATE) AS Day, COUNT(1)
                FROM dbo.Scans
                WHERE UserId = @uid
                  AND StartTime >= DATEADD(DAY, -14, SYSUTCDATETIME())
                GROUP BY CAST(StartTime AS DATE)
                ORDER BY Day", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    snap.DailyCounts.Add((r.GetDateTime(0), r.GetInt32(1)));
            }

            return snap;
        }
        #endregion

        #region Host Results

        public class HostResultInfo
        {
            public int HostResultId { get; set; }
            public int ScanId { get; set; }
            public string IpAddress { get; set; }
            public string Hostname { get; set; }
            public bool IsAlive { get; set; }
            public int? PingMs { get; set; }
            public string OsHint { get; set; }
            public DateTime ScanTime { get; set; }
        }

        public static int InsertHostResult(int scanId, string ipAddress, string hostname, bool isAlive, int? pingMs, string osHint)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.HostResults (ScanId, IpAddress, Hostname, IsAlive, PingMs, OsHint, ScanTime)
                    VALUES (@ScanId, @IpAddress, @Hostname, @IsAlive, @PingMs, @OsHint, @ScanTime);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ScanId", scanId);
                    cmd.Parameters.AddWithValue("@IpAddress", ipAddress);
                    cmd.Parameters.AddWithValue("@Hostname", hostname ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsAlive", isAlive);
                    cmd.Parameters.AddWithValue("@PingMs", pingMs.HasValue ? (object)pingMs.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@OsHint", osHint ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ScanTime", DateTime.UtcNow);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static List<HostResultInfo> GetHostResultsByScan(int scanId)
        {
            var list = new List<HostResultInfo>();
            using (var conn = GetConnection())
            {
                string query = @"
                    SELECT HostResultId, ScanId, IpAddress, Hostname, IsAlive, PingMs, OsHint, ScanTime
                    FROM dbo.HostResults
                    WHERE ScanId = @ScanId
                    ORDER BY IpAddress";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ScanId", scanId);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new HostResultInfo
                            {
                                HostResultId = r.GetInt32(0),
                                ScanId       = r.GetInt32(1),
                                IpAddress    = r.GetString(2),
                                Hostname     = r.IsDBNull(3) ? null : r.GetString(3),
                                IsAlive      = r.GetBoolean(4),
                                PingMs       = r.IsDBNull(5) ? (int?)null : r.GetInt32(5),
                                OsHint       = r.IsDBNull(6) ? null : r.GetString(6),
                                ScanTime     = r.GetDateTime(7)
                            });
                        }
                    }
                }
            }
            return list;
        }

        #endregion

        #region Port Results

        public class PortResultInfo
        {
            public int PortResultId { get; set; }
            public int HostResultId { get; set; }
            public int Port { get; set; }
            public string Protocol { get; set; }
            public string ServiceName { get; set; }
            public string Banner { get; set; }
            public int? ResponseMs { get; set; }
        }

        public static void InsertPortResult(int hostResultId, int port, string protocol, string serviceName, string banner, int? responseMs)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.PortResults (HostResultId, Port, Protocol, ServiceName, Banner, ResponseMs)
                    VALUES (@HostResultId, @Port, @Protocol, @ServiceName, @Banner, @ResponseMs)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@HostResultId", hostResultId);
                    cmd.Parameters.AddWithValue("@Port", port);
                    cmd.Parameters.AddWithValue("@Protocol", protocol);
                    cmd.Parameters.AddWithValue("@ServiceName", serviceName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Banner", banner ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ResponseMs", responseMs.HasValue ? (object)responseMs.Value : DBNull.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<PortResultInfo> GetPortResultsByHost(int hostResultId)
        {
            var list = new List<PortResultInfo>();
            using (var conn = GetConnection())
            {
                string query = @"
                    SELECT PortResultId, HostResultId, Port, Protocol, ServiceName, Banner, ResponseMs
                    FROM dbo.PortResults
                    WHERE HostResultId = @HostResultId
                    ORDER BY Port";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@HostResultId", hostResultId);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new PortResultInfo
                            {
                                PortResultId = r.GetInt32(0),
                                HostResultId = r.GetInt32(1),
                                Port         = r.GetInt32(2),
                                Protocol     = r.GetString(3),
                                ServiceName  = r.IsDBNull(4) ? null : r.GetString(4),
                                Banner       = r.IsDBNull(5) ? null : r.GetString(5),
                                ResponseMs   = r.IsDBNull(6) ? (int?)null : r.GetInt32(6)
                            });
                        }
                    }
                }
            }
            return list;
        }

        #endregion

        #region Web Audit Results

        public class WebAuditInfo
        {
            public int WebAuditId { get; set; }
            public int ScanId { get; set; }
            public string Url { get; set; }
            public int? StatusCode { get; set; }
            public string Headers { get; set; }
            public string BodySnippet { get; set; }
            public string Findings { get; set; }
            public DateTime ScanTime { get; set; }
        }

        public static void InsertWebAuditResult(int scanId, string url, int? statusCode, string headers, string bodySnippet, string findings)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.WebAuditResults (ScanId, Url, StatusCode, Headers, BodySnippet, Findings, ScanTime)
                    VALUES (@ScanId, @Url, @StatusCode, @Headers, @BodySnippet, @Findings, @ScanTime)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ScanId", scanId);
                    cmd.Parameters.AddWithValue("@Url", url);
                    cmd.Parameters.AddWithValue("@StatusCode", statusCode.HasValue ? (object)statusCode.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Headers", headers ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@BodySnippet", bodySnippet ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Findings", findings ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ScanTime", DateTime.UtcNow);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region Findings

        public class FindingInfo
        {
            public int FindingId { get; set; }
            public int ScanId { get; set; }
            public string Severity { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
            public string Remediation { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public static void InsertFinding(int scanId, string severity, string category, string description, string remediation)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.Findings (ScanId, Severity, Category, Description, Remediation, CreatedAt)
                    VALUES (@ScanId, @Severity, @Category, @Description, @Remediation, @CreatedAt)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ScanId", scanId);
                    cmd.Parameters.AddWithValue("@Severity", severity);
                    cmd.Parameters.AddWithValue("@Category", category ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@Remediation", remediation ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<FindingInfo> GetFindingsByScanId(int scanId)
        {
            List<FindingInfo> findings = new List<FindingInfo>();
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT FindingId, ScanId, Severity, Category, Description, Remediation, CreatedAt FROM dbo.Findings WHERE ScanId = @ScanId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ScanId", scanId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            findings.Add(new FindingInfo
                            {
                                FindingId = reader.GetInt32(0),
                                ScanId = reader.GetInt32(1),
                                Severity = reader.GetString(2),
                                Category = reader.IsDBNull(3) ? null : reader.GetString(3),
                                Description = reader.GetString(4),
                                Remediation = reader.IsDBNull(5) ? null : reader.GetString(5),
                                CreatedAt = reader.GetDateTime(6)
                            });
                        }
                    }
                }
            }
            return findings;
        }

        #endregion

        #region Saved Configurations

        public class SavedConfigInfo
        {
            public int ConfigId { get; set; }
            public int UserId { get; set; }
            public string Name { get; set; }
            public string Options { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public static int SaveConfiguration(int userId, string name, string options)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.SavedConfigs (UserId, Name, Options, CreatedAt)
                    VALUES (@UserId, @Name, @Options, @CreatedAt);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Options", options);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static List<SavedConfigInfo> GetUserConfigurations(int userId)
        {
            List<SavedConfigInfo> configs = new List<SavedConfigInfo>();
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT ConfigId, UserId, Name, Options, CreatedAt FROM dbo.SavedConfigs WHERE UserId = @UserId ORDER BY CreatedAt DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            configs.Add(new SavedConfigInfo
                            {
                                ConfigId = reader.GetInt32(0),
                                UserId = reader.GetInt32(1),
                                Name = reader.GetString(2),
                                Options = reader.GetString(3),
                                CreatedAt = reader.GetDateTime(4)
                            });
                        }
                    }
                }
            }
            return configs;
        }

        public static void DeleteConfiguration(int configId, int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "DELETE FROM dbo.SavedConfigs WHERE ConfigId = @ConfigId AND UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ConfigId", configId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region Tool Config

        public static class ToolConfigKeys
        {
            public const string NmapPath            = "NmapPath";
            public const string MitmDumpPath        = "MitmDumpPath";
            public const string DefaultNmapArgs     = "DefaultNmapArgs";
            public const string DefaultScriptTimeout = "DefaultScriptTimeout";
            public const string ShowRawOutput       = "ShowRawOutput";
        }

        /// <summary>Returns the effective value for a key: user override else global else null.</summary>
        public static string? GetToolConfig(int userId, string key)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT TOP 1 ConfigValue
                FROM dbo.ToolConfigs
                WHERE ConfigKey = @k
                  AND (UserId = @uid OR UserId IS NULL)
                ORDER BY CASE WHEN UserId = @uid THEN 0 ELSE 1 END", conn);
            cmd.Parameters.AddWithValue("@k", key);
            cmd.Parameters.AddWithValue("@uid", userId);
            conn.Open();
            var v = cmd.ExecuteScalar();
            return v == null || v == DBNull.Value ? null : (string)v;
        }

        /// <summary>Returns the value with no user context — for global-only lookups.</summary>
        public static string? GetGlobalToolConfig(string key)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(
                "SELECT TOP 1 ConfigValue FROM dbo.ToolConfigs WHERE ConfigKey = @k AND UserId IS NULL", conn);
            cmd.Parameters.AddWithValue("@k", key);
            conn.Open();
            var v = cmd.ExecuteScalar();
            return v == null || v == DBNull.Value ? null : (string)v;
        }

        /// <summary>Insert or update the user's row for the given key.</summary>
        public static bool SetToolConfig(int userId, string key, string? value)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                // Try update first.
                using (var upd = new SqlCommand(@"
                    UPDATE dbo.ToolConfigs
                    SET ConfigValue = @v, UpdatedAt = SYSUTCDATETIME()
                    WHERE UserId = @uid AND ConfigKey = @k", conn, tx))
                {
                    upd.Parameters.AddWithValue("@v", (object?)value ?? DBNull.Value);
                    upd.Parameters.AddWithValue("@uid", userId);
                    upd.Parameters.AddWithValue("@k", key);
                    if (upd.ExecuteNonQuery() > 0)
                    {
                        tx.Commit();
                        return true;
                    }
                }

                // No row — insert.
                using (var ins = new SqlCommand(@"
                    INSERT INTO dbo.ToolConfigs (UserId, ConfigKey, ConfigValue, UpdatedAt)
                    VALUES (@uid, @k, @v, SYSUTCDATETIME())", conn, tx))
                {
                    ins.Parameters.AddWithValue("@uid", userId);
                    ins.Parameters.AddWithValue("@k", key);
                    ins.Parameters.AddWithValue("@v", (object?)value ?? DBNull.Value);
                    ins.ExecuteNonQuery();
                }

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>Returns every key for this user, with the effective value already merged.</summary>
        public static Dictionary<string, string?> GetAllToolConfigs(int userId)
        {
            var result = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            var keys = new[]
            {
                ToolConfigKeys.NmapPath,
                ToolConfigKeys.MitmDumpPath,
                ToolConfigKeys.DefaultNmapArgs,
                ToolConfigKeys.DefaultScriptTimeout,
                ToolConfigKeys.ShowRawOutput
            };
            foreach (var k in keys)
                result[k] = GetToolConfig(userId, k);
            return result;
        }

        #endregion
        
        #region Scheduled Scans

        public class ScheduledScanInfo
        {
            public int ScheduleId { get; set; }
            public int UserId { get; set; }
            public string Name { get; set; }
            public string ScanOptions { get; set; }
            public string CronExpression { get; set; }
            public DateTime? NextRun { get; set; }
            public bool Enabled { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public static int AddScheduledScan(int userId, string name, string scanOptions, string cronExpression, DateTime? nextRun)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.ScheduledScans (UserId, Name, ScanOptions, CronExpression, NextRun, Enabled, CreatedAt)
                    VALUES (@UserId, @Name, @ScanOptions, @CronExpression, @NextRun, 1, @CreatedAt);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@ScanOptions", scanOptions);
                    cmd.Parameters.AddWithValue("@CronExpression", cronExpression ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@NextRun", nextRun.HasValue ? (object)nextRun.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static List<ScheduledScanInfo> GetUserScheduledScans(int userId)
        {
            List<ScheduledScanInfo> schedules = new List<ScheduledScanInfo>();
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT ScheduleId, UserId, Name, ScanOptions, CronExpression, NextRun, Enabled, CreatedAt FROM dbo.ScheduledScans WHERE UserId = @UserId ORDER BY NextRun";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            schedules.Add(new ScheduledScanInfo
                            {
                                ScheduleId = reader.GetInt32(0),
                                UserId = reader.GetInt32(1),
                                Name = reader.GetString(2),
                                ScanOptions = reader.GetString(3),
                                CronExpression = reader.IsDBNull(4) ? null : reader.GetString(4),
                                NextRun = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5),
                                Enabled = reader.GetBoolean(6),
                                CreatedAt = reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }
            return schedules;
        }

        public static void DeleteScheduledScan(int scheduleId, int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "DELETE FROM dbo.ScheduledScans WHERE ScheduleId = @ScheduleId AND UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool EditScheduledScan(
            int scheduleId, int userId, string name, string scanOptions,
            string cronExpression, DateTime? nextRun)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
          UPDATE dbo.ScheduledScans
          SET Name = @Name, ScanOptions = @ScanOptions,
              CronExpression = @Cron, NextRun = @NextRun
          WHERE ScheduleId = @ScheduleId AND UserId = @UserId", conn);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@ScanOptions", scanOptions);
            cmd.Parameters.AddWithValue("@Cron", cronExpression ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@NextRun", nextRun.HasValue ? (object)nextRun.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
            cmd.Parameters.AddWithValue("@UserId", userId);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        #endregion

        #region Reports

        public class ReportInfo
        {
            public int ReportId { get; set; }
            public int? ScanId { get; set; }
            public int? UserId { get; set; }
            public string Title { get; set; }
            public string ContentPath { get; set; }
            public string Content { get; set; }
            public string Format { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public static int SaveReport(int? scanId, int? userId, string title, string contentPath, string content, string format)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO dbo.Reports (ScanId, UserId, Title, ContentPath, Content, Format, CreatedAt)
                    VALUES (@ScanId, @UserId, @Title, @ContentPath, @Content, @Format, @CreatedAt);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ScanId", scanId.HasValue ? (object)scanId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserId", userId.HasValue ? (object)userId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@ContentPath", contentPath ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Content", content ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Format", format);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static List<ReportInfo> GetReportsForUser(int userId, int limit = 50)
        {
            List<ReportInfo> reports = new List<ReportInfo>();
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT TOP (@Limit) ReportId, ScanId, UserId, Title, ContentPath, Content, Format, CreatedAt
                    FROM dbo.Reports
                    WHERE UserId = @UserId
                    ORDER BY CreatedAt DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Limit", limit);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reports.Add(new ReportInfo
                            {
                                ReportId = reader.GetInt32(0),
                                ScanId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                                UserId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                                Title = reader.GetString(3),
                                ContentPath = reader.IsDBNull(4) ? null : reader.GetString(4),
                                Content = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Format = reader.GetString(6),
                                CreatedAt = reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }
            return reports;
        }

        // List reports that belong to a specific user (typically a Viewer or Premium user).
        public static List<ReportInfo> GetReportsForUserEx(int userId, int limit = 200)
        {
            var list = new List<ReportInfo>();
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT TOP (@Limit) ReportId, ScanId, UserId, Title, ContentPath, Content, Format, CreatedAt
                FROM dbo.Reports
                WHERE UserId = @UserId
                ORDER BY CreatedAt DESC", conn);
            cmd.Parameters.AddWithValue("@Limit", limit);
            cmd.Parameters.AddWithValue("@UserId", userId);
            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ReportInfo
                {
                    ReportId    = r.GetInt32(0),
                    ScanId      = r.IsDBNull(1) ? (int?)null : r.GetInt32(1),
                    UserId      = r.IsDBNull(2) ? (int?)null : r.GetInt32(2),
                    Title       = r.GetString(3),
                    ContentPath = r.IsDBNull(4) ? null : r.GetString(4),
                    Content     = r.IsDBNull(5) ? null : r.GetString(5),
                    Format      = r.GetString(6),
                    CreatedAt   = r.GetDateTime(7)
                });
            }
            return list;
        }

        // Load one report, verifying the caller is allowed to see it.
        public static ReportInfo? GetReportById(int reportId, int userId, bool isAdmin = false)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT ReportId, ScanId, UserId, Title, ContentPath, Content, Format, CreatedAt
                FROM dbo.Reports
                WHERE ReportId = @rid
                  AND (@admin = 1 OR UserId = @UserId)", conn);
            cmd.Parameters.AddWithValue("@rid", reportId);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@admin", isAdmin ? 1 : 0);
            conn.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new ReportInfo
            {
                ReportId    = r.GetInt32(0),
                ScanId      = r.IsDBNull(1) ? (int?)null : r.GetInt32(1),
                UserId      = r.IsDBNull(2) ? (int?)null : r.GetInt32(2),
                Title       = r.GetString(3),
                ContentPath = r.IsDBNull(4) ? null : r.GetString(4),
                Content     = r.IsDBNull(5) ? null : r.GetString(5),
                Format      = r.GetString(6),
                CreatedAt   = r.GetDateTime(7)
            };
        }

        // Assign a report to a viewer (change the report's UserId).
        public static bool AssignReportToUser(int reportId, int newUserId, int adminId)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
                UPDATE dbo.Reports SET UserId = @newUid WHERE ReportId = @rid", conn);
            cmd.Parameters.AddWithValue("@newUid", newUserId);
            cmd.Parameters.AddWithValue("@rid", reportId);
            conn.Open();
            bool ok = cmd.ExecuteNonQuery() > 0;
            if (ok)
                LogAudit(adminId, "ASSIGN_REPORT", "Report", reportId.ToString(),
                         $"Report #{reportId} assigned to user #{newUserId}");
            return ok;
        }

        /// <summary>
        /// Every report in the database, newest first.
        /// Used by the public ViewerForm — no ownership check because it's
        /// intended for shared report browsing.
        /// </summary>
        public static List<ReportInfo> GetAllReports(int limit = 500)
        {
            var list = new List<ReportInfo>();
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT TOP (@Limit) ReportId, ScanId, UserId, Title, ContentPath, Content, Format, CreatedAt
                FROM dbo.Reports
                ORDER BY CreatedAt DESC", conn);
            cmd.Parameters.AddWithValue("@Limit", limit);
            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ReportInfo
                {
                    ReportId    = r.GetInt32(0),
                    ScanId      = r.IsDBNull(1) ? (int?)null : r.GetInt32(1),
                    UserId      = r.IsDBNull(2) ? (int?)null : r.GetInt32(2),
                    Title       = r.GetString(3),
                    ContentPath = r.IsDBNull(4) ? null : r.GetString(4),
                    Content     = r.IsDBNull(5) ? null : r.GetString(5),
                    Format      = r.GetString(6),
                    CreatedAt   = r.GetDateTime(7)
                });
            }
            return list;
        }

        /// <summary>
        /// Load one report by id without ownership verification.
        /// Use only for the public ViewerForm. Privileged callers should
        /// still use GetReportById which checks access.
        /// </summary>
        public static ReportInfo? GetReportByIdPublic(int reportId)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT ReportId, ScanId, UserId, Title, ContentPath, Content, Format, CreatedAt
                FROM dbo.Reports
                WHERE ReportId = @rid", conn);
            cmd.Parameters.AddWithValue("@rid", reportId);
            conn.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new ReportInfo
            {
                ReportId    = r.GetInt32(0),
                ScanId      = r.IsDBNull(1) ? (int?)null : r.GetInt32(1),
                UserId      = r.IsDBNull(2) ? (int?)null : r.GetInt32(2),
                Title       = r.GetString(3),
                ContentPath = r.IsDBNull(4) ? null : r.GetString(4),
                Content     = r.IsDBNull(5) ? null : r.GetString(5),
                Format      = r.GetString(6),
                CreatedAt   = r.GetDateTime(7)
            };
        }
        #endregion

        #region Admin Functions

        public class UserManagementInfo
        {
            public int UserId { get; set; }
            public string Username { get; set; }
            public string Email { get; set; }
            public string Role { get; set; }
            public int RoleId { get; set; }
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime? LastLogin { get; set; }
        }

        public static List<UserManagementInfo> GetAllUsers()
        {
            List<UserManagementInfo> users = new List<UserManagementInfo>();
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT u.UserId, u.Username, u.Email, r.Name as Role, u.RoleId, u.IsActive, u.CreatedAt, u.LastLogin
                    FROM dbo.Users u
                    INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
                    ORDER BY u.UserId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new UserManagementInfo
                            {
                                UserId = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Email = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Role = reader.GetString(3),
                                RoleId = reader.GetInt32(4),
                                IsActive = reader.GetBoolean(5),
                                CreatedAt = reader.GetDateTime(6),
                                LastLogin = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }
            return users;
        }

        public static void UpdateUserRole(int userId, int roleId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "UPDATE dbo.Users SET RoleId = @RoleId WHERE UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleId", roleId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateUserStatus(int userId, bool isActive)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "UPDATE dbo.Users SET IsActive = @IsActive WHERE UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteUser(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "DELETE FROM dbo.Users WHERE UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static Dictionary<string, int> GetSystemStatistics()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT (SELECT COUNT(1) FROM dbo.Users) AS TotalUsers,
                           (SELECT COUNT(1) FROM dbo.Scans) AS TotalScans,
                           (SELECT COUNT(1) FROM dbo.Scans WHERE StartTime >= DATEADD(DAY, -30, GETUTCDATE())) AS ScansLast30Days,
                           (SELECT COUNT(1) FROM dbo.Findings WHERE Severity = 'High') AS HighFindings,
                           (SELECT COUNT(1) FROM dbo.Findings WHERE Severity = 'Medium') AS MediumFindings,
                           (SELECT COUNT(1) FROM dbo.Findings WHERE Severity = 'Low') AS LowFindings";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            stats["TotalUsers"] = reader.GetInt32(0);
                            stats["TotalScans"] = reader.GetInt32(1);
                            stats["ScansLast30Days"] = reader.GetInt32(2);
                            stats["HighFindings"] = reader.GetInt32(3);
                            stats["MediumFindings"] = reader.GetInt32(4);
                            stats["LowFindings"] = reader.GetInt32(5);
                        }
                    }
                }
            }
            return stats;
        }

        #endregion

        #region Premium User Functions
        public static int GetUserScanCountThisMonth(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
            SELECT COUNT(1) FROM dbo.Scans 
            WHERE UserId = @UserId 
            AND StartTime >= DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public static int GetUserScanCountByDateRange(int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
            SELECT COUNT(1) FROM dbo.Scans 
            WHERE UserId = @UserId 
            AND StartTime BETWEEN @StartDate AND @EndDate";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public static List<ScanInfo> GetUserScansByType(int userId, string scanType, int limit = 50)
        {
            List<ScanInfo> scans = new List<ScanInfo>();
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
            SELECT TOP (@Limit) ScanId, UserId, NULL as Username, Type, Target, Mode, Options, 
                   StartTime, EndTime, Status, ResultReference, CreatedAt
            FROM dbo.Scans
            WHERE UserId = @UserId AND Type = @ScanType
            ORDER BY StartTime DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Limit", limit);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@ScanType", scanType);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            scans.Add(new ScanInfo
                            {
                                ScanId = reader.GetInt32(0),
                                UserId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                                Type = reader.GetString(3),
                                Target = reader.GetString(4),
                                Mode = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Options = reader.IsDBNull(6) ? null : reader.GetString(6),
                                StartTime = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7),
                                EndTime = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                                Status = reader.GetString(9),
                                ResultReference = reader.IsDBNull(10) ? null : reader.GetString(10),
                                CreatedAt = reader.GetDateTime(11)
                            });
                        }
                    }
                }
            }
            return scans;
        }

        #endregion

        #region Role Management
        public static bool UpgradeUserToPremium(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                // Get PremiumUser RoleId
                int premiumRoleId = GetRoleId("PremiumUser");

                string query = "UPDATE dbo.Users SET RoleId = @RoleId WHERE UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleId", premiumRoleId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public static bool IsUserPremium(int userId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"
            SELECT COUNT(1) FROM dbo.Users u
            INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
            WHERE u.UserId = @UserId AND r.Name = 'PremiumUser'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public static bool RequestPremiumUpgrade(int userId, string paymentMethod = null, string transactionId = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                // First check if audit log table has UpgradeRequests, or use existing AuditLog
                string query = @"
            INSERT INTO dbo.AuditLog (UserId, Action, TargetType, Details, CreatedAt)
            VALUES (@UserId, @Action, @TargetType, @Details, @CreatedAt)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    string details = $"Premium upgrade requested. Payment Method: {paymentMethod ?? "None"}, Transaction ID: {transactionId ?? "Pending"}";

                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Action", "UPGRADE_REQUEST");
                    cmd.Parameters.AddWithValue("@TargetType", "Subscription");
                    cmd.Parameters.AddWithValue("@Details", details);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool ApprovePremiumUpgrade(int userId, int approvedByAdminId)
        {
            using (SqlConnection conn = GetConnection())
            {
                // Start transaction
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Update user role to Premium
                        int premiumRoleId = GetRoleId("PremiumUser");
                        string updateQuery = "UPDATE dbo.Users SET RoleId = @RoleId WHERE UserId = @UserId";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RoleId", premiumRoleId);
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            cmd.ExecuteNonQuery();
                        }

                        // Log the approval
                        string logQuery = @"
                    INSERT INTO dbo.AuditLog (UserId, Action, TargetType, TargetId, Details, CreatedAt)
                    VALUES (@UserId, @Action, @TargetType, @TargetId, @Details, @CreatedAt)";

                        using (SqlCommand cmd = new SqlCommand(logQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserId", approvedByAdminId);
                            cmd.Parameters.AddWithValue("@Action", "UPGRADE_APPROVED");
                            cmd.Parameters.AddWithValue("@TargetType", "User");
                            cmd.Parameters.AddWithValue("@TargetId", userId.ToString());
                            cmd.Parameters.AddWithValue("@Details", $"User {userId} upgraded to Premium by Admin {approvedByAdminId}");
                            cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        #endregion

        #region Upgarde Request

        public class UpgradeRequest
        {
            public int UserId { get; set; }
            public string Username { get; set; }
            public string Email { get; set; }
            public DateTime RequestDate { get; set; }
            public string PaymentMethod { get; set; }
            public string TransactionId { get; set; }
        }

        public static List<UpgradeRequest> GetUpgradeRequests()
        {
            List<UpgradeRequest> requests = new List<UpgradeRequest>();

            using (SqlConnection conn = GetConnection())
            {
                string query = @"
            SELECT a.UserId, u.Username, u.Email, a.CreatedAt, a.Details
            FROM dbo.AuditLog a
            INNER JOIN dbo.Users u ON a.UserId = u.UserId
            WHERE a.Action = 'UPGRADE_REQUEST'
            AND a.UserId NOT IN (
                SELECT UserId FROM dbo.AuditLog WHERE Action = 'UPGRADE_APPROVED'
            )
            ORDER BY a.CreatedAt DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UpgradeRequest request = new UpgradeRequest();
                            request.UserId = reader.GetInt32(0);
                            request.Username = reader.GetString(1);
                            request.Email = reader.IsDBNull(2) ? null : reader.GetString(2);
                            request.RequestDate = reader.GetDateTime(3);

                            string details = reader.GetString(4);
                            // Parse payment method and transaction ID from details
                            request.PaymentMethod = "Demo";
                            request.TransactionId = $"REQ_{request.RequestDate:yyyyMMddHHmmss}_{request.UserId}";

                            requests.Add(request);
                        }
                    }
                }
            }
            return requests;
        }

        #endregion
    }
}
