using LibrarySystem.Services;

namespace LibrarySystem.FormControls;

public class DashboardPanel : UserControl, IRefreshable
{
    private readonly BookService _bookService = new();
    private readonly ReaderService _readerService = new();
    private readonly LoanService _loanService = new();

    private Label _lblTotalBooks = null!;
    private Label _lblOnShelf = null!;
    private Label _lblIssued = null!;
    private Label _lblReaders = null!;
    private Label _lblActiveLoans = null!;

    public DashboardPanel()
    {
        InitializeControls();
    }

    private void InitializeControls()
    {
        var lblDescription = new Label
        {
            Text = "Раздел \"Склад / фонд\" показывает текущее наличие книг: сколько экземпляров числит в библиотеке, сколько доступно и сколько выдано.",
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(80, 80, 80),
            Location = new Point(15, 15),
            Size = new Size(700, 25)
        };

        var cardsPanel = new FlowLayoutPanel
        {
            Location = new Point(15, 50),
            Size = new Size(1050, 90),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        _lblTotalBooks = CreateStatLabel();
        _lblOnShelf = CreateStatLabel();
        _lblIssued = CreateStatLabel();
        _lblReaders = CreateStatLabel();
        _lblActiveLoans = CreateStatLabel();

        cardsPanel.Controls.Add(CreateStatCard("Всего в фонде", _lblTotalBooks));
        cardsPanel.Controls.Add(CreateStatCard("На полке", _lblOnShelf));
        cardsPanel.Controls.Add(CreateStatCard("Выдано", _lblIssued));
        cardsPanel.Controls.Add(CreateStatCard("Читателей", _lblReaders));
        cardsPanel.Controls.Add(CreateStatCard("Активных выдач", _lblActiveLoans));

        Controls.Add(lblDescription);
        Controls.Add(cardsPanel);
    }

    private static Panel CreateStatCard(string title, Label valueLabel)
    {
        var card = new Panel
        {
            Size = new Size(160, 75),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(5)
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(100, 100, 100),
            Location = new Point(10, 8),
            AutoSize = true
        };

        valueLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        valueLabel.ForeColor = Color.FromArgb(0, 120, 120);
        valueLabel.Location = new Point(10, 35);
        valueLabel.AutoSize = true;

        card.Controls.Add(lblTitle);
        card.Controls.Add(valueLabel);

        return card;
    }

    private static Label CreateStatLabel() => new() { Text = "0" };

    public void RefreshData()
    {
        _lblTotalBooks.Text = _bookService.GetTotalCount().ToString();
        _lblOnShelf.Text = _bookService.GetAvailableCount().ToString();
        _lblIssued.Text = _bookService.GetIssuedCount().ToString();
        _lblReaders.Text = _readerService.GetTotalCount().ToString();
        _lblActiveLoans.Text = _loanService.GetActiveLoansCount().ToString();
    }
}
