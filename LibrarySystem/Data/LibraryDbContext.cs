using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data;

public class LibraryDbContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<Loan> Loans => Set<Loan>();

    private readonly string _dbPath;

    public LibraryDbContext()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var folder = Path.Combine(appData, "LibrarySystem");
        Directory.CreateDirectory(folder);
        _dbPath = Path.Combine(folder, "library.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite($"Data Source={_dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.Title).IsRequired().HasMaxLength(200);
            e.Property(b => b.Author).IsRequired().HasMaxLength(150);
            e.Property(b => b.ISBN).HasMaxLength(20);
            e.Property(b => b.Genre).HasMaxLength(100);
            e.Property(b => b.Publisher).HasMaxLength(150);
        });

        modelBuilder.Entity<Reader>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.FullName).IsRequired().HasMaxLength(150);
            e.Property(r => r.Phone).HasMaxLength(20);
            e.Property(r => r.Email).HasMaxLength(150);
        });

        modelBuilder.Entity<Loan>(e =>
        {
            e.HasKey(l => l.Id);
            e.HasOne(l => l.Book).WithMany(b => b.Loans).HasForeignKey(l => l.BookId);
            e.HasOne(l => l.Reader).WithMany(r => r.Loans).HasForeignKey(l => l.ReaderId);
        });

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Грокаем алгоритмы", Author = "Адитья Бхаргава", ISBN = "978-5-496-02541-6", Genre = "Алгоритмы", Year = 2022, Publisher = "", IsAvailable = false },
            new Book { Id = 2, Title = "Евгений Онегин", Author = "Александр Пушкин", ISBN = "978-5-389-12031-0", Genre = "Роман в стихах", Year = 1833, Publisher = "", IsAvailable = true },
            new Book { Id = 3, Title = "Искусство программирования", Author = "Дональд Кнут", ISBN = "978-5-8459-0080-7", Genre = "Алгоритмы", Year = 2020, Publisher = "", IsAvailable = true },
            new Book { Id = 4, Title = "Мастер и Маргарита", Author = "Михаил Булгаков", ISBN = "978-5-17-087886-6", Genre = "Роман", Year = 1967, Publisher = "", IsAvailable = true },
            new Book { Id = 5, Title = "Преступление и наказание", Author = "Фёдор Достоевский", ISBN = "978-5-389-06256-6", Genre = "Классика", Year = 1866, Publisher = "", IsAvailable = true },
            new Book { Id = 6, Title = "Чистый код", Author = "Роберт Мартин", ISBN = "978-5-4461-0960-9", Genre = "Программирование", Year = 2019, Publisher = "", IsAvailable = false },
            new Book { Id = 7, Title = "CLR via C#", Author = "Джеффри Рихтер", ISBN = "978-5-496-00433-6", Genre = "Программирование", Year = 2014, Publisher = "", IsAvailable = true },
            new Book { Id = 8, Title = "Война и мир", Author = "Лев Толстой", ISBN = "978-5-17-090013-7", Genre = "Классика", Year = 1869, Publisher = "", IsAvailable = true }
        );

        modelBuilder.Entity<Reader>().HasData(
            new Reader { Id = 1, FullName = "Кузнецова Мария Павловна", Phone = "+7 903 444-55-66", Email = "kuznetsova@example.com" },
            new Reader { Id = 2, FullName = "Петрова Анна Сергеевна", Phone = "+7 901 222-33-44", Email = "petrova@example.com" },
            new Reader { Id = 3, FullName = "Сидоров Максим Олегович", Phone = "+7 902 333-44-55", Email = "sidorov@example.com" },
            new Reader { Id = 4, FullName = "Иванов Иван Иванович", Phone = "+7 904 111-22-33", Email = "ivanov@example.com" }
        );

        modelBuilder.Entity<Loan>().HasData(
            new Loan { Id = 1, BookId = 1, ReaderId = 2, LoanDate = new DateTime(2026, 6, 7), DueDate = new DateTime(2026, 6, 28), ReturnDate = null, IsActive = true },
            new Loan { Id = 2, BookId = 6, ReaderId = 1, LoanDate = new DateTime(2026, 6, 1), DueDate = new DateTime(2026, 6, 15), ReturnDate = null, IsActive = true }
        );
    }
}
