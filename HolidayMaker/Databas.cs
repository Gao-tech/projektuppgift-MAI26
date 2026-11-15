using Microsoft.Data.Sqlite;

static class Databas
{
    public static string Anslutning = "";

    public static SqliteConnection Oppna()
    {
        SqliteConnection conn = new SqliteConnection(Anslutning);
        conn.Open();
        return conn;
    }
}
