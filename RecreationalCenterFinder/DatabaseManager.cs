using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.IO;

public class DatabaseManager
{
    private string connectionString;

    public DatabaseManager(string dbPath = "RecCenter.db")
    {
        connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();

            string createCenters = @"
                    CREATE TABLE IF NOT EXISTS Centers (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Address TEXT NOT NULL,
                        LocationX INTEGER NOT NULL,
                        LocationY INTEGER NOT NULL
                    )";

            string createSports = @"
                    CREATE TABLE IF NOT EXISTS Sports (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CenterId INTEGER NOT NULL,
                        SportName TEXT NOT NULL,
                        Fee DECIMAL NOT NULL,
                        FOREIGN KEY(CenterId) REFERENCES Centers(Id) ON DELETE CASCADE
                    )";

            string createConnections = @"
                    CREATE TABLE IF NOT EXISTS Connections (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FromCenterId INTEGER NOT NULL,
                        ToCenterId INTEGER NOT NULL,
                        Distance REAL NOT NULL,
                        FOREIGN KEY(FromCenterId) REFERENCES Centers(Id) ON DELETE CASCADE,
                        FOREIGN KEY(ToCenterId) REFERENCES Centers(Id) ON DELETE CASCADE
                    )";

            using (var cmd = new SqliteCommand(createCenters, conn))
                cmd.ExecuteNonQuery();
            using (var cmd = new SqliteCommand(createSports, conn))
                cmd.ExecuteNonQuery();
            using (var cmd = new SqliteCommand(createConnections, conn))
                cmd.ExecuteNonQuery();
        }
    }

    public int AddCenter(RecreationalCenter center)
    {
        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();
            string sql = "INSERT INTO Centers (Name, Address, LocationX, LocationY) VALUES (@name, @address, @x, @y)";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", center.Name);
                cmd.Parameters.AddWithValue("@address", center.Address);
                cmd.Parameters.AddWithValue("@x", center.Location.X);
                cmd.Parameters.AddWithValue("@y", center.Location.Y);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "SELECT last_insert_rowid()";
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }

    public void AddSport(int centerId, Sport sport)
    {
        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();
            string sql = "INSERT INTO Sports (CenterId, SportName, Fee) VALUES (@centerId, @sportName, @fee)";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@centerId", centerId);
                cmd.Parameters.AddWithValue("@sportName", sport.Name);
                cmd.Parameters.AddWithValue("@fee", sport.Fee);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public void AddConnection(int fromId, int toId, double distance)
    {
        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();

            string checkSql = "SELECT COUNT(*) FROM Connections WHERE (FromCenterId = @from AND ToCenterId = @to) OR (FromCenterId = @to AND ToCenterId = @from)";
            using (var checkCmd = new SqliteCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@from", fromId);
                checkCmd.Parameters.AddWithValue("@to", toId);

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (count > 0) return;
            }

            string sql = "INSERT INTO Connections (FromCenterId, ToCenterId, Distance) VALUES (@from, @to, @distance)";
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@from", fromId);
                cmd.Parameters.AddWithValue("@to", toId);
                cmd.Parameters.AddWithValue("@distance", distance);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public List<RecreationalCenter> LoadAllCenters()
    {
        var centers = new List<RecreationalCenter>();

        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();
            string sql = "SELECT Id, Name, Address, LocationX, LocationY FROM Centers";

            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var center = new RecreationalCenter(
                        reader.GetString(1),
                        reader.GetString(2),
                        new Point(reader.GetInt32(3), reader.GetInt32(4))
                    );
                    center.Id = reader.GetInt32(0);
                    centers.Add(center);
                }
            }

            foreach (var center in centers)
            {
                string sportSql = "SELECT Id, SportName, Fee FROM Sports WHERE CenterId = @centerId";
                using (var cmd = new SqliteCommand(sportSql, conn))
                {
                    cmd.Parameters.AddWithValue("@centerId", center.Id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var sport = new Sport(reader.GetString(1), reader.GetDecimal(2));
                            sport.Id = reader.GetInt32(0);
                            center.Sports.Add(sport);
                        }
                    }
                }
            }
        }

        return centers;
    }

    public List<(int fromId, int toId, double distance)> LoadAllConnections()
    {
        var connections = new List<(int, int, double)>();

        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();
            string sql = "SELECT FromCenterId, ToCenterId, Distance FROM Connections";

            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    connections.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetDouble(2)));
                }
            }
        }

        return connections;
    }

    public void DeleteCenter(int centerId)
    {
        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();
            using (var pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = ON", conn))
            {
                pragmaCmd.ExecuteNonQuery();
            }

            string sql = "DELETE FROM Centers WHERE Id = @id";
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", centerId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

