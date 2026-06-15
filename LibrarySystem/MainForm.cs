using LibrarySystem.FormControls;

namespace LibrarySystem;

public partial class MainForm : Form
{
    private DashboardPanel _dashboard = null!;
    private BooksPanel _books = null!;
    private ReadersPanel _readers = null!;
    private LoansPanel _loans = null!;
    private WarehousePanel _warehouse = null!;

    private Button? _activeButton;

    public MainForm()
    {
        InitializeComponent();
        SetupNavigation();
        SetupPanels();
        ShowPanel(_dashboard);
    }

    private void SetupNavigation()
    {
        btnDashboard.Click += (_, _) => ShowPanel(_dashboard);
        btnBooks.Click += (_, _) => ShowPanel(_books);
        btnReaders.Click += (_, _) => ShowPanel(_readers);
        btnLoans.Click += (_, _) => ShowPanel(_loans);
        btnWarehouse.Click += (_, _) => ShowPanel(_warehouse);
    }

    private void SetupPanels()
    {
        _dashboard = new DashboardPanel { Dock = DockStyle.Fill };
        _books = new BooksPanel { Dock = DockStyle.Fill };
        _readers = new ReadersPanel { Dock = DockStyle.Fill };
        _loans = new LoansPanel { Dock = DockStyle.Fill };
        _warehouse = new WarehousePanel { Dock = DockStyle.Fill };
    }

    private void ShowPanel(Control panel)
    {
        contentPanel.Controls.Clear();
        contentPanel.Controls.Add(panel);

        SetActiveButton(panel switch
        {
            DashboardPanel => btnDashboard,
            BooksPanel => btnBooks,
            ReadersPanel => btnReaders,
            LoansPanel => btnLoans,
            WarehousePanel => btnWarehouse,
            _ => null
        });

        if (panel is IRefreshable refreshable)
            refreshable.RefreshData();
    }

    private void SetActiveButton(Button? button)
    {
        if (_activeButton != null)
        {
            _activeButton.BackColor = Color.FromArgb(0, 122, 122);
            _activeButton.ForeColor = Color.White;
        }

        _activeButton = button;
        if (_activeButton != null)
        {
            _activeButton.BackColor = Color.FromArgb(0, 90, 90);
            _activeButton.ForeColor = Color.White;
        }
    }
}

public interface IRefreshable
{
    void RefreshData();
}
