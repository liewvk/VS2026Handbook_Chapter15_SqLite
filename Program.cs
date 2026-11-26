using Microsoft.Data.Sqlite;
using var db = new SqliteConnection("Data Source=store.db");
db.Open();
using (var create = db.CreateCommand())
{
    create.CommandText = "CREATE TABLE IF NOT EXISTS items " +
    "(id INTEGER PRIMARY KEY, name TEXT NOT NULL)";
    create.ExecuteNonQuery();
}
using (var insert = db.CreateCommand())
{
    insert.CommandText = "INSERT OR IGNORE INTO items(id,name) " +
    "VALUES ($id,$name)";
    insert.Parameters.AddWithValue("$id", 1);
    insert.Parameters.AddWithValue("$name", "Notebook");
    insert.ExecuteNonQuery();
}
Console.WriteLine("Database updated");
