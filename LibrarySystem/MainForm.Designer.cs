namespace LibrarySystem;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        headerPanel = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        btnDashboard = new Button();
        btnBooks = new Button();
        btnReaders = new Button();
        btnLoans = new Button();
        btnWarehouse = new Button();
        lblStudent = new Label();
        contentPanel = new Panel();

        SuspendLayout();

        // headerPanel
        headerPanel.BackColor = Color.FromArgb(0, 70, 70);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 70;
        headerPanel.Controls.Add(lblStudent);
        headerPanel.Controls.Add(btnWarehouse);
        headerPanel.Controls.Add(btnLoans);
        headerPanel.Controls.Add(btnReaders);
        headerPanel.Controls.Add(btnBooks);
        headerPanel.Controls.Add(btnDashboard);
        headerPanel.Controls.Add(lblSubtitle);
        headerPanel.Controls.Add(lblTitle);

        // lblTitle
        lblTitle.Text = "Библиотека";
        lblTitle.ForeColor = Color.White;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.Location = new Point(15, 8);
        lblTitle.AutoSize = true;

        // lblSubtitle
        lblSubtitle.Text = "Данные сохраняются автоматически";
        lblSubtitle.ForeColor = Color.FromArgb(180, 200, 200);
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.Location = new Point(15, 45);
        lblSubtitle.AutoSize = true;

        // Navigation buttons — icons matching reference design
        int btnX = 230;
        int btnY = 15;
        int btnSize = 40;

        SetupNavButton(btnDashboard, "\u2302", btnX, btnY, btnSize);  // ⌂ home
        btnX += 48;
        SetupNavButton(btnBooks,      "\U0001F4D4", btnX, btnY, btnSize);  // 📔 book
        btnX += 48;
        SetupNavButton(btnReaders,    "\U0001F465", btnX, btnY, btnSize);  // 👥 two people
        btnX += 48;
        SetupNavButton(btnLoans,      "\u21C4", btnX, btnY, btnSize);  // ⇄ exchange
        btnX += 48;
        SetupNavButton(btnWarehouse,  "\u25A3", btnX, btnY, btnSize);  // ▣ warehouse

        // lblStudent
        lblStudent.Text = "Устинов Кириалл\nГруппа - ИСс-32";
        lblStudent.ForeColor = Color.White;
        lblStudent.Font = new Font("Segoe UI", 9F);
        lblStudent.Location = new Point(750, 15);
        lblStudent.Size = new Size(180, 35);
        lblStudent.TextAlign = ContentAlignment.TopRight;

        // contentPanel
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.BackColor = Color.White;
        contentPanel.Padding = new Padding(10);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 580);
        Controls.Add(contentPanel);
        Controls.Add(headerPanel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Система управления библиотекой";
        MinimumSize = new Size(1100, 580);

        ResumeLayout(false);
    }

    private void SetupNavButton(Button btn, string icon, int x, int y, int size)
    {
        btn.Text = icon;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = Color.FromArgb(0, 122, 122);
        btn.ForeColor = Color.White;
        btn.Font = new Font("Segoe UI Emoji", 16F);
        btn.Location = new Point(x, y);
        btn.Size = new Size(size, size);
        btn.Cursor = Cursors.Hand;
        btn.TextAlign = ContentAlignment.MiddleCenter;
    }

    private Panel headerPanel;
    private Label lblTitle;
    private Label lblSubtitle;
    private Button btnDashboard;
    private Button btnBooks;
    private Button btnReaders;
    private Button btnLoans;
    private Button btnWarehouse;
    private Label lblStudent;
    private Panel contentPanel;
}
