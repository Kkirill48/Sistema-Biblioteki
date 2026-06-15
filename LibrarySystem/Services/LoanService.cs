using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Services;

public class LoanService
{
    public List<Loan> GetAllActive()
    {
        using var db = new LibraryDbContext();
        return db.Loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .Where(l => l.IsActive)
            .OrderBy(l => l.LoanDate)
            .ToList();
    }

    public List<Loan> GetAll()
    {
        using var db = new LibraryDbContext();
        return db.Loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .OrderByDescending(l => l.LoanDate)
            .ToList();
    }

    public Loan? GetById(int id)
    {
        using var db = new LibraryDbContext();
        return db.Loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .FirstOrDefault(l => l.Id == id);
    }

    public bool IssueBook(int bookId, int readerId, DateTime dueDate)
    {
        using var db = new LibraryDbContext();
        var book = db.Books.Find(bookId);
        if (book == null || !book.IsAvailable) return false;

        var reader = db.Readers.Find(readerId);
        if (reader == null) return false;

        var loan = new Loan
        {
            BookId = bookId,
            ReaderId = readerId,
            LoanDate = DateTime.Today,
            DueDate = dueDate,
            IsActive = true
        };

        book.IsAvailable = false;
        db.Loans.Add(loan);
        db.SaveChanges();
        return true;
    }

    public bool ReturnBook(int loanId)
    {
        using var db = new LibraryDbContext();
        var loan = db.Loans.Include(l => l.Book).FirstOrDefault(l => l.Id == loanId);
        if (loan == null || !loan.IsActive) return false;

        loan.ReturnDate = DateTime.Today;
        loan.IsActive = false;
        loan.Book.IsAvailable = true;
        db.SaveChanges();
        return true;
    }

    public int GetActiveLoansCount()
    {
        using var db = new LibraryDbContext();
        return db.Loans.Count(l => l.IsActive);
    }

    public int GetReaderActiveLoansCount(int readerId)
    {
        using var db = new LibraryDbContext();
        return db.Loans.Count(l => l.ReaderId == readerId && l.IsActive);
    }
}
