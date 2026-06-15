using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem;

public class AddBookForm : Form
{
    private readonly BookService _service = new();
    private readonly Book? _editBook;

    private TextBox _txtTitle = null!;
    private TextBox _txtAuthor = null!;
    private TextBox _txtISBN = null!;
    private TextBox _txtGenre = null!;
    private NumericUpDown _numYear = null!;
    private TextBox _txtPublisher = null!;

    public AddBookForm()
    {
        InitializeControls();
    }

    public AddBookForm(Book book) : this()
    {
        _editBook = book;
        Text = "Изменить книгу";
        _txtTitle.Text = book.Title;
        _txtAuthor.Text = book.Author;
        _txtISBN.Text = book.ISBN;
        _txtGenre.Text = book.Genre;
        _numYear.Value = book.Year;
        _txtPublisher.Text = book.Publisher;
    }

    private void InitializeControls()
    {
        Text = "Добавить книгу";
        Size = new Size(400, 350);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        int y = 20;
        int labelX = 20;
        int inputX = 140;
        int inputW = 220;
        int spacing = 38;

        Controls.Add(CreateLabel("Название", labelX, y));
        _txtTitle = CreateTextBox(inputX, y, inputW);
        Controls.Add(_txtTitle);
        y += spacing;

        Controls.Add(CreateLabel("Автор", labelX, y));
        _txtAuthor = CreateTextBox(inputX, y, inputW);
        Controls.Add(_txtAuthor);
        y += spacing;

        Controls.Add(CreateLabel("ISBN", labelX, y));
        _txtISBN = CreateTextBox(inputX, y, inputW);
        Controls.Add(_txtISBN);
        y += spacing;

        Controls.Add(CreateLabel("Жанр", labelX, y));
        _txtGenre = CreateTextBox(inputX, y, inputW);
        Controls.Add(_txtGenre);
        y += spacing;

        Controls.Add(CreateLabel("Год", labelX, y));
        _numYear = new NumericUpDown
        {
            Location = new Point(inputX, y),
            Size = new Size(inputW, 30),
            Minimum = 1400,
            Maximum = 2100,
            Font = new Font("Segoe UI", 10F)
        };
        Controls.Add(_numYear);
        y += spacing;

        Controls.Add(CreateLabel("Издательство", labelX, y));
        _txtPublisher = CreateTextBox(inputX, y, inputW);
        Controls.Add(_txtPublisher);
        y += spacing + 10;

        var btnCancel = new Button
        {
            Text = "Отмена",
            DialogResult = DialogResult.Cancel,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(140, y),
            Size = new Size(100, 35),
            Font = new Font("Segoe UI", 10F)
        };
        Controls.Add(btnCancel);

        var btnSave = new Button
        {
            Text = "Сохранить",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 122, 122),
            ForeColor = Color.White,
            Location = new Point(250, y),
            Size = new Size(100, 35),
            Font = new Font("Segoe UI", 10F)
        };
        btnSave.Click += SaveClick;
        Controls.Add(btnSave);

        AcceptButton = btnSave;
        CancelButton = btnCancel;
    }

    private void SaveClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtTitle.Text) || string.IsNullOrWhiteSpace(_txtAuthor.Text))
        {
            MessageBox.Show("Название и автор обязательны для заполнения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var book = new Book
        {
            Id = _editBook?.Id ?? 0,
            Title = _txtTitle.Text.Trim(),
            Author = _txtAuthor.Text.Trim(),
            ISBN = _txtISBN.Text.Trim(),
            Genre = _txtGenre.Text.Trim(),
            Year = (int)_numYear.Value,
            Publisher = _txtPublisher.Text.Trim()
        };

        if (_editBook != null)
            _service.Update(book);
        else
            _service.Add(book);

        DialogResult = DialogResult.OK;
    }

    private static Label CreateLabel(string text, int x, int y)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y + 5),
            AutoSize = true,
            Font = new Font("Segoe UI", 10F)
        };
    }

    private static TextBox CreateTextBox(int x, int y, int w)
    {
        return new TextBox
        {
            Location = new Point(x, y),
            Size = new Size(w, 30),
            Font = new Font("Segoe UI", 10F)
        };
    }
}
