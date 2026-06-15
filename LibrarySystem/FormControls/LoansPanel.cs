using LibrarySystem.Services;

namespace LibrarySystem.FormControls;

public class LoansPanel : UserControl, IRefreshable
{
    private readonly LoanService _loanService = new();
    private DataGridView _grid = null!;

    public LoansPanel()
    {
        InitializeControls();
    }

    private void InitializeControls()
    {
        var toolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 50
        };

        var btnIssue = new Button
        {
            Text = "Выдать книгу",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 122, 122),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F),
            Location = new Point(15, 10),
            Size = new Size(130, 35),
            Cursor = Cursors.Hand
        };
        btnIssue.Click += (_, _) => IssueBook();

        var btnReturn = new Button
        {
            Text = "Вернуть книгу",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 122, 122),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F),
            Location = new Point(155, 10),
            Size = new Size(130, 35),
            Cursor = Cursors.Hand
        };
        btnReturn.Click += (_, _) => ReturnBook();

        toolbar.Controls.AddRange(new Control[] { btnIssue, btnReturn });

        var lblTitle = new Label
        {
            Text = "Выдачи",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            Location = new Point(15, 55),
            AutoSize = true
        };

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

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "BookTitle", HeaderText = "Книга", FillWeight = 25 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ReaderName", HeaderText = "Читатель", FillWeight = 25 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "LoanDate", HeaderText = "Дата выдачи", FillWeight = 15 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "DueDate", HeaderText = "Вернуть до", FillWeight = 15 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Статус", FillWeight = 10 });

        Controls.Add(toolbar);
        Controls.Add(lblTitle);
        Controls.Add(_grid);
    }

    public void RefreshData()
    {
        LoadLoans();
    }

    private void LoadLoans()
    {
        var loans = _loanService.GetAll();
        _grid.Rows.Clear();
        foreach (var l in loans)
        {
            var status = l.IsActive
                ? (l.DueDate < DateTime.Today ? "Просрочена" : "Активна")
                : "Возвращена";

            _grid.Rows.Add(
                l.Book.Title,
                l.Reader.FullName,
                l.LoanDate.ToString("dd.MM.yyyy"),
                l.DueDate.ToString("dd.MM.yyyy"),
                status
            );
            _grid.Rows[^1].Tag = l.Id;
        }
    }

    private void IssueBook()
    {
        using var form = new IssueBookForm();
        if (form.ShowDialog() == DialogResult.OK)
            LoadLoans();
    }

    private void ReturnBook()
    {
        if (_grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Выберите выдачу для возврата.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var loanId = (int)_grid.SelectedRows[0].Tag!;
        var result = MessageBox.Show(
            "Подтвердите возврат книги",
            "Возврат",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            if (_loanService.ReturnBook(loanId))
                LoadLoans();
        }
    }
}
