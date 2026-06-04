using LiveStock_Management.Models;
using SQLite;

namespace LiveStock_Management;

// Handles the SQLite database connection and queries.
public class Database
{
    SQLiteConnection conn;

    public Database()
    {
        // Copy the bundled FarmData.db to a writable folder if it's not there yet
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "FarmData.db");

        if (!File.Exists(dbPath))
        {
            using var stream = FileSystem.OpenAppPackageFileAsync("FarmData.db").Result;
            using var fileStream = File.OpenWrite(dbPath);
            stream.CopyTo(fileStream);
        }

        conn = new SQLiteConnection(dbPath);
        conn.CreateTable<Cow>();
        conn.CreateTable<Sheep>();
    }

    // Get all cows
    public List<Cow> GetCows()
    {
        return conn.Table<Cow>().ToList();
    }

    // Get all sheep
    public List<Sheep> GetSheep()
    {
        return conn.Table<Sheep>().ToList();
    }

    // Find one cow by id
    public Cow? FindCow(int id)
    {
        return conn.Table<Cow>().FirstOrDefault(c => c.Id == id);
    }

    // Find one sheep by id
    public Sheep? FindSheep(int id)
    {
        return conn.Table<Sheep>().FirstOrDefault(s => s.Id == id);
    }

    // Add a new cow
    public void AddCow(Cow cow)
    {
        conn.Insert(cow);
    }

    // Add a new sheep (Sheep IDs start at 50001)
    public void AddSheep(Sheep sheep)
    {
        var last = conn.Table<Sheep>().OrderByDescending(s => s.Id).FirstOrDefault();
        if (last == null)
            sheep.Id = 50001;
        else
            sheep.Id = last.Id + 1;
        conn.Insert(sheep);
    }

    // Update a cow
    public void UpdateCow(Cow cow)
    {
        conn.Update(cow);
    }

    // Update a sheep
    public void UpdateSheep(Sheep sheep)
    {
        conn.Update(sheep);
    }

    // Delete a record by id (works for both)
    public bool Delete(int id)
    {
        var cow = FindCow(id);
        if (cow != null)
        {
            conn.Delete(cow);
            return true;
        }
        var sheep = FindSheep(id);
        if (sheep != null)
        {
            conn.Delete(sheep);
            return true;
        }
        return false;
    }
}
