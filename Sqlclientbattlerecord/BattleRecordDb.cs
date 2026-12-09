using System.Data;
using Microsoft.Data.Sqlite;

namespace Test.Sqlclientbattlerecord
{
    // sqlite because too poor for sql server express
    public static class BattleRecordDb
    {
        // db next to exe 
        static string Db => $"Data Source={Path.Combine(AppContext.BaseDirectory, "battlerecords.db")}";

        // vreate table if none yet
        public static void EnsureCreated() => Run(Db, @"CREATE TABLE IF NOT EXISTS BattleRecords (
            BattleId     INTEGER PRIMARY KEY AUTOINCREMENT,
            HostPlayer   TEXT NOT NULL,
            ClientPlayer TEXT NOT NULL,
            Winner       TEXT NOT NULL,
            Loser        TEXT NOT NULL,
            FinalScore   TEXT NOT NULL,
            BattleDate   TEXT NOT NULL);");

        public static DataTable GetAll()
        {
            EnsureCreated();
            var table = new DataTable();
            table.Columns.Add("BattleId", typeof(int));
            foreach (var name in new[] { "HostPlayer", "ClientPlayer", "Winner", "Loser", "FinalScore" })
                table.Columns.Add(name, typeof(string));
            table.Columns.Add("BattleDate", typeof(DateTime));

            using var con = new SqliteConnection(Db);
            con.Open();
            using var cmd = new SqliteCommand(@"SELECT BattleId, HostPlayer, ClientPlayer, Winner, Loser, FinalScore, BattleDate
                                                FROM BattleRecords ORDER BY BattleId DESC", con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                table.Rows.Add(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3),
                               r.GetString(4), r.GetString(5), r.GetDateTime(6));
            return table;
        }

        // winner: hostname/client's name/null for a draw
        public static void Add(string host, string client, string? winner, string score, DateTime date)
        {
            EnsureCreated();
            Run(Db, @"INSERT INTO BattleRecords (HostPlayer, ClientPlayer, Winner, Loser, FinalScore, BattleDate)
                      VALUES (@h, @c, @w, @l, @s, @d)", Values(host, client, winner, score, date));
        }

        public static void Update(int id, string host, string client, string? winner, string score, DateTime date) =>
            Run(Db, @"UPDATE BattleRecords SET HostPlayer=@h, ClientPlayer=@c, Winner=@w, Loser=@l,
                      FinalScore=@s, BattleDate=@d WHERE BattleId=@id",
                [.. Values(host, client, winner, score, date), new("@id", id)]);

        public static void Delete(int id) =>
            Run(Db, "DELETE FROM BattleRecords WHERE BattleId=@id", new SqliteParameter("@id", id));

        static SqliteParameter[] Values(string host, string client, string? winner, string score, DateTime date) =>
        [
            new("@h", host), new("@c", client),
            new("@w", winner ?? "Draw"),
            new("@l", winner == null ? "Draw" : winner == host ? client : host),
            new("@s", score), new("@d", date),
        ];

        static void Run(string connectionString, string sql, params SqliteParameter[] parameters)
        {
            using var con = new SqliteConnection(connectionString);
            using var cmd = new SqliteCommand(sql, con);
            cmd.Parameters.AddRange(parameters);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
