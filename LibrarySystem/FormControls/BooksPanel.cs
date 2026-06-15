using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.FormControls;

public class BooksPanel : UserControl, IRefreshable
{
    private readonly BookService _service = new();
    private DataGridView _grid = null!;
    private TextBox _txtSearch = null!;

    public BooksPanel()
    {
        InitializeControls();
    }

    private void InitializeControls()
    {
        // Search bar + buttons panel
        var toolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 50
        };

        _txtSearch = new TextBox
        {
            PlaceholderText = "Поиск по названию, автору, ISBN, жанру",
            Location = new Point(15, 12),
            Size = new Size(350, 30),
            Font = new Font("Segoe UI", 10F)
        };
        _txtSearch.TextChanged += (_, _) => SearchBooks();

        var btnAdd = CreateButton("Добавить", Color.FromArgb(0, 122, 122), 400);
        btnAdd.Click += (_, _) => ShowAddForm();

        var btnEdit = CreateButton("Изменить", Color.FromArgb(0, 122, 122), 500);
        btnEdit.Click += (_, _) => ShowEditForm();

        var btnDelete = CreateButton("Удалить", Color.FromArgb(180, 50, 50), 600);
        btnDelete.Click += (_, _) => DeleteSelected();

        toolbar.Controls.AddRange(new Control[] { _txtSearch, btnAdd, btnEdit, btnDelete });

        // Title
        var lblTitle = new Label
        {
            Text = "Книги",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            Location = new Point(15, 55),
            AutoSize = true
        };

        // DataGrid
        _grid = new DataGridView
        {
            Location = new Point(15, 85),
            Size = new Size(1070, 430),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(220, 220, 220),
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 35,
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(240, 240, 240),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 5, 0)
            },
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 10F),
                Padding = new Padding(5, 0, 5, 0),
                SelectionBackColor = Color.FromArgb(0, 122, 122),
                SelectionForeColor = Color.White
            },
            EnableHeadersVisualStyles = false
        };

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "Название", FillWeight = 30 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Author", HeaderText = "Автор", FillWeight = 20 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ISBN", HeaderText = "ISBN", FillWeight = 18 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Genre", HeaderText = "Жанр", FillWeight = 12 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Year", HeaderText = "Год", FillWeight = 8 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Статус", FillWeight = 12 });

        Controls.Add(toolbar);
        Controls.Add(lblTitle);
        Controls.Add(_grid);
    }

    private static Button CreateButton(string text, Color backColor, int x)
    {
        return new Button
        {
            Text = text,
            FlatStyle = FlatStyle.Flat,
            BackColor = backColor,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F),
            Location = new Point(x, 10),
            Size = new Size(100, 35),
            Cursor = Cursors.Hand
        };
    }

    public void RefreshData()
    {
        SearchBooks();
    }

    private void SearchBooks()
    {
        var books = string.IsNullOrWhiteSpace(_txtSearch.Text)
            ? _service.GetAll()
            : _service.Search(_txtSearch.Text);

        _grid.Rows.Clear();
        foreach (var b in books)
        {
            _grid.Rows.Add(
                b.Title,
                b.Author,
                b.ISBN,
                b.Genre,
                b.Year,
                b.IsAvailable ? "На полке" : "Выдана"
            );
            _grid.Rows[^1].Tag = b.Id;
        }
    }

    private void ShowAddForm()
    {
        using var form = new AddBookForm();
        if (form.ShowDialog() == DialogResult.OK)
            SearchBooks();
    }

    private void ShowEditForm()
    {
        if (_grid.SelectedRows.Count == 0) return;
        var bookId = (int)_grid.SelectedRows[0].Tag!;
        var book = _service.GetById(bookId);
        if (book == null) return;

        using var form = new AddBookForm(book);
        if (form.ShowDialog() == DialogResult.OK)
            SearchBooks();
    }

    private void DeleteSelected()
    {
        if (_grid.SelectedRows.Count == 0) return;
        var bookId = (int)_grid.SelectedRows[0].Tag!;

        var result = MessageBox.Show(
            "Вы уверены, что хотите удалить эту книгу?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            if (!_service.Delete(bookId))
            {
                MessageBox.Show("Невозможно удалить книгу с активными выдачами.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SearchBooks();
        }
    }
}
