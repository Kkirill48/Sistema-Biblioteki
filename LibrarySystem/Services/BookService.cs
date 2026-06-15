using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Services;

public class BookService
{
    public List<Book> GetAll()
    {
        using var db = new LibraryDbContext();
        return db.Books.OrderBy(b => b.Title).ToList();
    }

    public List<Book> Search(string query)
    {
        using var db = new LibraryDbContext();
        var q = query.ToLower();
        return db.Books
            .Where(b => b.Title.ToLower().Contains(q)
                     || b.Author.ToLower().Contains(q)
                     || b.ISBN.ToLower().Contains(q)
                     || b.Genre.ToLower().Contains(q))
            .OrderBy(b => b.Title)
            .ToList();
    }

    public Book? GetById(int id)
    {
        using var db = new LibraryDbContext();
        return db.Books.Find(id);
    }

    public void Add(Book book)
    {
        using var db = new LibraryDbContext();
        book.IsAvailable = true;
        db.Books.Add(book);
        db.SaveChanges();
    }

    public void Update(Book book)
    {
        using var db = new LibraryDbContext();
        var existing = db.Books.Find(book.Id);
        if (existing == null) return;

        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.ISBN = book.ISBN;
        existing.Genre = book.Genre;
        existing.Year = book.Year;
        existing.Publisher = book.Publisher;
        db.SaveChanges();
    }

    public bool Delete(int id)
    {
        using var db = new LibraryDbContext();
        var book = db.Books.Include(b => b.Loans).FirstOrDefault(b => b.Id == id);
        if (book == null) return false;

        if (book.Loans.Any(l => l.IsActive))
            return false;

        db.Books.Remove(book);
        db.SaveChanges();
        return true;
    }

    public int GetTotalCount()
    {
        using var db = new LibraryDbContext();
        return db.Books.Count();
    }

    public int GetAvailableCount()
    {
        using var db = new LibraryDbContext();
        return db.Books.Count(b => b.IsAvailable);
    }

    public int GetIssuedCount()
    {
        using var db = new LibraryDbContext();
        return db.Books.Count(b => !b.IsAvailable);
    }

    public void SetAvailability(int bookId, bool isAvailable)
    {
        using var db = new LibraryDbContext();
        var book = db.Books.Find(bookId);
        if (book != null)
        {
            book.IsAvailable = isAvailable;
            db.SaveChanges();
        }
    }
}
