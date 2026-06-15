using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Services;

public class ReaderService
{
    public List<Reader> GetAll()
    {
        using var db = new LibraryDbContext();
        return db.Readers.OrderBy(r => r.FullName).ToList();
    }

    public Reader? GetById(int id)
    {
        using var db = new LibraryDbContext();
        return db.Readers.Find(id);
    }

    public void Add(Reader reader)
    {
        using var db = new LibraryDbContext();
        db.Readers.Add(reader);
        db.SaveChanges();
    }

    public void Update(Reader reader)
    {
        using var db = new LibraryDbContext();
        var existing = db.Readers.Find(reader.Id);
        if (existing == null) return;

        existing.FullName = reader.FullName;
        existing.Phone = reader.Phone;
        existing.Email = reader.Email;
        db.SaveChanges();
    }

    public bool Delete(int id)
    {
        using var db = new LibraryDbContext();
        var reader = db.Readers.Include(r => r.Loans).FirstOrDefault(r => r.Id == id);
        if (reader == null) return false;

        if (reader.Loans.Any(l => l.IsActive))
            return false;

        db.Readers.Remove(reader);
        db.SaveChanges();
        return true;
    }

    public int GetTotalCount()
    {
        using var db = new LibraryDbContext();
        return db.Readers.Count();
    }
}
