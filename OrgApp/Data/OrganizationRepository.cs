using Microsoft.Data.Sqlite;
using OrgApp.Core;

namespace OrgApp.Data
{
    public class OrganizationRepository : IOrganizationRepository, IDisposable
    {
        private readonly string _connStr;
        private SqliteConnection? _keepAliveConn; // giữ DB in-memory sống

        public OrganizationRepository(string connStr)
        {
            _connStr = connStr;

            // Nếu là in-memory thì mở 1 connection giữ sống
            if (IsInMemory(connStr))
            {
                _keepAliveConn = new SqliteConnection(_connStr);
                _keepAliveConn.Open();
            }
        }

        private static bool IsInMemory(string connStr)
            => connStr.Contains("Data Source=:memory:", StringComparison.OrdinalIgnoreCase);

        private SqliteConnection CreateConnection()
        {
            // in-memory: dùng connection giữ sống
            if (_keepAliveConn != null) return _keepAliveConn;

            // file db: tạo connection mới mỗi lần OK
            var conn = new SqliteConnection(_connStr);
            conn.Open();
            return conn;
        }

        public void EnsureSchema()
        {
            const string sql = @"
CREATE TABLE IF NOT EXISTS ORGANIZATION (
    OrgID       INTEGER PRIMARY KEY AUTOINCREMENT,
    OrgName     TEXT NOT NULL,
    Address     TEXT,
    Phone       TEXT,
    Email       TEXT,
    CreatedDate TEXT NOT NULL DEFAULT (datetime('now'))
);

CREATE UNIQUE INDEX IF NOT EXISTS UX_ORG_OrgName_NoCase
ON ORGANIZATION(OrgName COLLATE NOCASE);
";
            var conn = CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();

            // nếu không phải in-memory (tức conn mới mở), đóng lại
            if (_keepAliveConn == null) conn.Dispose();
        }

        public bool ExistsByNameNoCase(string orgName)
        {
            const string sql = @"
SELECT COUNT(1)
FROM ORGANIZATION
WHERE OrgName = $name COLLATE NOCASE;
";
            var conn = CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("$name", orgName.Trim());

            var count = Convert.ToInt64(cmd.ExecuteScalar());

            if (_keepAliveConn == null) conn.Dispose();
            return count > 0;
        }

        public long Insert(Organization org)
        {
            const string sql = @"
INSERT INTO ORGANIZATION(OrgName, Address, Phone, Email)
VALUES($name, $addr, $phone, $email);
SELECT last_insert_rowid();
";
            var conn = CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("$name", org.OrgName.Trim());
            cmd.Parameters.AddWithValue("$addr", (object?)org.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$phone", (object?)org.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$email", (object?)org.Email ?? DBNull.Value);

            var id = Convert.ToInt64(cmd.ExecuteScalar());

            if (_keepAliveConn == null) conn.Dispose();
            return id;
        }

        public void Dispose()
        {
            _keepAliveConn?.Dispose();
            _keepAliveConn = null;
        }

    }
}
