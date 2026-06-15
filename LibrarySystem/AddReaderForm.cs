using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem;

public class AddReaderForm : Form
{
    private readonly ReaderService _service = new();
    private readonly Reader? _editReader;

    private TextBox _txtFullName = null!;
    private TextBox _txtPhone = null!;
    private TextBox _txtEmail = null!;

    public AddReaderForm()
    {
        InitializeControls();
    }

    public AddReaderForm(Reader reader) : this()
    {
        _editReader = reader;
        Text = "Изменить читателя";
        _txtFullName.Text = reader.FullName;
        _txtPhone.Text = reader.Phone;
        _txtEmail.Text = reader.Email;
    }

    private void InitializeControls()
    {
        Text = "Добавить читателя";
        Size = new Size(380, 250);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        int y = 20;
        int labelX = 20;
        int inputX = 110;
        int inputW = 230;
        int spacing = 45;

        Controls.Add(CreateLabel("ФИО", labelX, y));
        _txtFullName = CreateTextBox(inputX, y, inputW);
        Controls.Add(_txtFullName);
        y += spacing;

        Controls.Add(CreateLabel("Телефон", labelX, y));
        _txtPhone = CreateTextBox(inputX, y, inputW);
        Controls.Add(_txtPhone);
        y += spacing;

        Controls.Add(CreateLabel("Почта", labelX, y));
        _txtEmail = CreateTextBox(inputX, y, inputW);
        Controls.Add(_txtEmail);
        y += spacing;

        var btnCancel = new Button
        {
            Text = "Отмена",
            DialogResult = DialogResult.Cancel,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(130, y),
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
            Location = new Point(240, y),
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
        if (string.IsNullOrWhiteSpace(_txtFullName.Text))
        {
            MessageBox.Show("ФИО обязательно для заполнения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var reader = new Reader
        {
            Id = _editReader?.Id ?? 0,
            FullName = _txtFullName.Text.Trim(),
            Phone = _txtPhone.Text.Trim(),
            Email = _txtEmail.Text.Trim()
        };

        if (_editReader != null)
            _service.Update(reader);
        else
            _service.Add(reader);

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
