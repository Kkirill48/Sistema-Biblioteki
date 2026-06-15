using LibrarySystem.Data;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var dbPath = Path.Combine(appData, "LibrarySystem", "library.db");
        if (File.Exists(dbPath))
            File.Delete(dbPath);

        using (var db = new LibraryDbContext())
        {
            db.Database.EnsureCreated();
        }

        Application.Run(new MainForm());
    }
}
