using LibrarySystem.Services;

namespace LibrarySystem.FormControls;

public class WarehousePanel : UserControl, IRefreshable
{
    private readonly BookService _bookService = new();
    private DataGridView _grid = null!;
    private Label _lblSummary = null!;

    public WarehousePanel()
    {
        InitializeControls();
    }

    private void InitializeControls()
    {
        _lblSummary = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(80, 80, 80),
            Location = new Point(15, 15),
            AutoSize = true
        };

        var lblTitle = new Label
        {
            Text = "Склад / фонд",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            Location = new Point(15, 45),
            AutoSize = true
        };

        _grid = new DataGridView
        {
            Location = new Point(15, 80),
            Size = new Size(1070, 440),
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

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "Название", FillWeight = 25 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Author", HeaderText = "Автор", FillWeight = 18 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ISBN", HeaderText = "ISBN", FillWeight = 18 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Genre", HeaderText = "Жанр", FillWeight = 12 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Location", HeaderText = "Размещение", FillWeight = 15 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Статус", FillWeight = 12 });

        Controls.Add(_lblSummary);
        Controls.Add(lblTitle);
        Controls.Add(_grid);
    }

    public void RefreshData()
    {
        var books = _bookService.GetAll();
        var total = books.Count;
        var onShelf = books.Count(b => b.IsAvailable);
        var issued = books.Count(b => !b.IsAvailable);

        _lblSummary.Text = $"Фонд библиотеки: всего книг - {total}; на полке - {onShelf}; выдано - {issued}.";

        _grid.Rows.Clear();
        foreach (var b in books)
        {
            var location = b.IsAvailable ? "Склад / полка" : "У читателя";
            var status = b.IsAvailable ? "Доступна" : "Выдана";

            _grid.Rows.Add(
                b.Title,
                b.Author,
                b.ISBN,
                b.Genre,
                location,
                status
            );
            _grid.Rows[^1].Tag = b.Id;
        }
    }
}
