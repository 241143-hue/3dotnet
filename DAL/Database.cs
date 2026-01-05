using Microsoft.Data.Sqlite;

namespace BookStoreApi.DAL;

public static class Database
{
    public static string ConnectionString = "Data Source=Data/bookstore.db";

    public static SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return conn;
    }
}
