using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.FormControls;

public class ReadersPanel : UserControl, IRefreshable
{
    private readonly ReaderService _service = new();
    private DataGridView _grid = null!;

    public ReadersPanel()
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

        var btnAdd = CreateButton("Добавить", Color.FromArgb(0, 122, 122), 15);
        btnAdd.Click += (_, _) => ShowAddForm();

        var btnEdit = CreateButton("Изменить", Color.FromArgb(0, 122, 122), 120);
        btnEdit.Click += (_, _) => ShowEditForm();

        var btnDelete = CreateButton("Удалить", Color.FromArgb(180, 50, 50), 225);
        btnDelete.Click += (_, _) => DeleteSelected();

        toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });

        var lblTitle = new Label
        {
            Text = "Читатели",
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

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", HeaderText = "ФИО", FillWeight = 30 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "Телефон", FillWeight = 20 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "Почта", FillWeight = 25 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "RegDate", HeaderText = "Дата регистрации", FillWeight = 15 });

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
        LoadReaders();
    }

    private void LoadReaders()
    {
        var readers = _service.GetAll();
        _grid.Rows.Clear();
        foreach (var r in readers)
        {
            _grid.Rows.Add(r.FullName, r.Phone, r.Email, DateTime.Today.ToString("dd.MM.yyyy"));
            _grid.Rows[^1].Tag = r.Id;
        }
    }

    private void ShowAddForm()
    {
        using var form = new AddReaderForm();
        if (form.ShowDialog() == DialogResult.OK)
            LoadReaders();
    }

    private void ShowEditForm()
    {
        if (_grid.SelectedRows.Count == 0) return;
        var readerId = (int)_grid.SelectedRows[0].Tag!;
        var reader = _service.GetById(readerId);
        if (reader == null) return;

        using var form = new AddReaderForm(reader);
        if (form.ShowDialog() == DialogResult.OK)
            LoadReaders();
    }

    private void DeleteSelected()
    {
        if (_grid.SelectedRows.Count == 0) return;
        var readerId = (int)_grid.SelectedRows[0].Tag!;

        var result = MessageBox.Show(
            "Вы уверены, что хотите удалить этого читателя?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            if (!_service.Delete(readerId))
            {
                MessageBox.Show("Невозможно удалить читателя с активными выдачами.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LoadReaders();
        }
    }
}
