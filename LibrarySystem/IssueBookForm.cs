using LibrarySystem.Services;

namespace LibrarySystem;

public class IssueBookForm : Form
{
    private readonly BookService _bookService = new();
    private readonly ReaderService _readerService = new();
    private readonly LoanService _loanService = new();

    private ComboBox _cmbBook = null!;
    private ComboBox _cmbReader = null!;
    private DateTimePicker _dtpDueDate = null!;

    private sealed class ComboItem
    {
        public int Id { get; init; }
        public string Display { get; init; } = string.Empty;
        public override string ToString() => Display;
    }

    private List<ComboItem> _books = new();
    private List<ComboItem> _readers = new();

    public IssueBookForm()
    {
        InitializeControls();
        LoadData();
    }

    private void InitializeControls()
    {
        Text = "Выдать книгу";
        Size = new Size(420, 280);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        int y = 20;
        int labelX = 20;
        int inputX = 110;
        int inputW = 270;
        int spacing = 48;

        Controls.Add(CreateLabel("Книга", labelX, y));
        _cmbBook = new ComboBox
        {
            Location = new Point(inputX, y),
            Size = new Size(inputW, 30),
            Font = new Font("Segoe UI", 10F),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        Controls.Add(_cmbBook);
        y += spacing;

        Controls.Add(CreateLabel("Читатель", labelX, y));
        _cmbReader = new ComboBox
        {
            Location = new Point(inputX, y),
            Size = new Size(inputW, 30),
            Font = new Font("Segoe UI", 10F),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        Controls.Add(_cmbReader);
        y += spacing;

        Controls.Add(CreateLabel("Вернуть до", labelX, y));
        _dtpDueDate = new DateTimePicker
        {
            Location = new Point(inputX, y),
            Size = new Size(inputW, 30),
            Font = new Font("Segoe UI", 10F),
            Format = DateTimePickerFormat.Short,
            MinDate = DateTime.Today.AddDays(1),
            Value = DateTime.Today.AddDays(14)
        };
        Controls.Add(_dtpDueDate);
        y += spacing;

        var btnCancel = new Button
        {
            Text = "Отмена",
            DialogResult = DialogResult.Cancel,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(160, y),
            Size = new Size(100, 35),
            Font = new Font("Segoe UI", 10F)
        };
        Controls.Add(btnCancel);

        var btnIssue = new Button
        {
            Text = "Выдать",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 122, 122),
            ForeColor = Color.White,
            Location = new Point(270, y),
            Size = new Size(100, 35),
            Font = new Font("Segoe UI", 10F)
        };
        btnIssue.Click += IssueClick;
        Controls.Add(btnIssue);

        AcceptButton = btnIssue;
        CancelButton = btnCancel;
    }

    private void LoadData()
    {
        _books = _bookService.GetAll()
            .Where(b => b.IsAvailable)
            .Select(b => new ComboItem { Id = b.Id, Display = $"{b.Title} - {b.Author}" })
            .ToList();

        _readers = _readerService.GetAll()
            .Select(r => new ComboItem { Id = r.Id, Display = r.FullName })
            .ToList();

        _cmbBook.DataSource = _books;
        _cmbBook.DisplayMember = nameof(ComboItem.Display);
        _cmbBook.ValueMember = nameof(ComboItem.Id);

        _cmbReader.DataSource = _readers;
        _cmbReader.DisplayMember = nameof(ComboItem.Display);
        _cmbReader.ValueMember = nameof(ComboItem.Id);
    }

    private void IssueClick(object? sender, EventArgs e)
    {
        if (_cmbBook.SelectedIndex == -1 || _cmbReader.SelectedIndex == -1)
        {
            MessageBox.Show("Выберите книгу и читателя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var bookItem = (ComboItem)_cmbBook.SelectedItem!;
        var readerItem = (ComboItem)_cmbReader.SelectedItem!;

        if (!_loanService.IssueBook(bookItem.Id, readerItem.Id, _dtpDueDate.Value))
        {
            MessageBox.Show("Не удалось выдать книгу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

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
}
