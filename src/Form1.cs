using System;
using System.Drawing;
using System.Windows.Forms;

namespace Kalkulator
{
    public partial class Form1 : Form
    {
        //  Panggil logic
        private readonly CalculatorLogic _calc = new CalculatorLogic();
        // ── Konstanta Warna ──────────────────────────────────
        private readonly Color BG_COLOR       = Color.FromArgb(28, 28, 30);
        private readonly Color BTN_DARK       = Color.FromArgb(51, 51, 51);
        private readonly Color BTN_MEDIUM     = Color.FromArgb(80, 80, 80);
        private readonly Color BTN_OPERATOR   = Color.FromArgb(255, 159, 10);
        private readonly Color TEXT_PRIMARY   = Color.White;
        private readonly Color TEXT_SECONDARY = Color.FromArgb(142, 142, 147);

        // ── Kontrol UI ───────────────────────────────────────
        private Label lblExpression;
        private Label lblDisplay;
        private TableLayoutPanel btnPanel;

        // ── Constructor ──────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
            SetupForm();
            SetupButtons(); // ← kamu lupa panggil ini sebelumnya!
            SetupDisplay();
        }

        // ── Setup Form ───────────────────────────────────────
        private void SetupForm()
        {
            Text            = "Kalkulator";
            Size            = new Size(380, 600);
            MinimumSize     = new Size(340, 560);
            BackColor       = BG_COLOR;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterScreen;
            Font            = new Font("Segoe UI", 10f, FontStyle.Regular);
            Icon = new Icon("public/icon/logo.ico");
        }

        // ── Setup Display ────────────────────────────────────
        private void SetupDisplay()
        {
            var displayPanel = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 140,
                BackColor = BG_COLOR,
                Padding   = new Padding(16, 10, 16, 0)
            };

            lblExpression = new Label
            {
                Dock      = DockStyle.Top,
                Height    = 36,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = TEXT_SECONDARY,
                BackColor = BG_COLOR,
                Font      = new Font("Segoe UI", 13f),
                Text      = ""
            };

            lblDisplay = new Label
            {
                Dock      = DockStyle.Top,
                Height    = 90,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = TEXT_PRIMARY,
                BackColor = BG_COLOR,
                Font      = new Font("Segoe UI", 42f, FontStyle.Bold),
                Text      = "0"
            };

            // Perhatikan urutan Add — yang di-Add terakhir tampil paling atas
            displayPanel.Controls.Add(lblExpression);
            displayPanel.Controls.Add(lblDisplay);

            Controls.Add(displayPanel);
        }

        // ── Setup Tombol ─────────────────────────────────────
        private void SetupButtons()
        {
            btnPanel = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 4,
                RowCount    = 5,
                Padding     = new Padding(10),
                BackColor   = BG_COLOR
            };

            // Distribusi kolom & baris merata
            // Distribusi kolom merata
            btnPanel.ColumnStyles.Clear();
            for (int i = 0; i < 4; i++)
                btnPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            // Distribusi baris merata
            btnPanel.RowStyles.Clear();
            for (int i = 0; i < 5; i++)
                btnPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));
            // Definisi tombol: (Label, Kolom, Baris, ColSpan, Tipe)
            var buttons = new (string Label, int Col, int Row, int Span, string Type)[]
            {
                ("AC",  0, 0, 1, "dark"),
                ("+/-", 1, 0, 1, "dark"),
                ("%",   2, 0, 1, "dark"),
                ("÷",   3, 0, 1, "operator"),

                ("7",   0, 1, 1, "number"),
                ("8",   1, 1, 1, "number"),
                ("9",   2, 1, 1, "number"),
                ("×",   3, 1, 1, "operator"),

                ("4",   0, 2, 1, "number"),
                ("5",   1, 2, 1, "number"),
                ("6",   2, 2, 1, "number"),
                ("−",   3, 2, 1, "operator"),

                ("1",   0, 3, 1, "number"),
                ("2",   1, 3, 1, "number"),
                ("3",   2, 3, 1, "number"),
                ("+",   3, 3, 1, "operator"),

                ("0",   0, 4, 2, "number"),  // colspan 2 → tombol 0 lebih lebar
                (".",   2, 4, 1, "number"),
                ("=",   3, 4, 1, "equals"),
            };

            foreach (var (label, col, row, span, type) in buttons)
            {
                var btn = CreateButton(label, type);
                btnPanel.Controls.Add(btn, col, row);

                if (span > 1)
                    btnPanel.SetColumnSpan(btn, span);
            }

            Controls.Add(btnPanel);
        }

        // ── Factory: Buat Tombol ─────────────────────────────
        private Button CreateButton(string label, string type)
        {
            // Tentukan warna background berdasarkan tipe tombol
            Color bg = type switch
            {
                "dark"     => BTN_DARK,
                "operator" => BTN_OPERATOR,
                "equals"   => BTN_OPERATOR,
                _          => BTN_MEDIUM,   // default = number
            };

            // Warna teks
            Color fg = type is "dark" or "number" ? TEXT_PRIMARY : Color.White;

            var btn = new Button
            {
                Text      = label,
                Dock      = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = fg,
                Font      = new Font("Segoe UI", 18f, FontStyle.Regular),
                Margin    = new Padding(5),
                Cursor    = Cursors.Hand,
                Tag       = type
            };

            btn.FlatAppearance.BorderSize         = 0;
            btn.FlatAppearance.MouseOverBackColor = Lighten(bg, 20);
            btn.FlatAppearance.MouseDownBackColor = Darken(bg, 20);

            // Efek sudut membulat saat Paint
            btn.Paint += (s, e) =>
            {
                var b    = (Button)s;
                var g    = e.Graphics;
                var rect = new Rectangle(0, 0, b.Width - 1, b.Height - 1);

                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using var path  = RoundedRect(rect, 14);
                using var brush = new SolidBrush(b.BackColor);
                g.FillPath(brush, path);

                using var sf = new StringFormat
                {
                    Alignment     = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                using var textBrush = new SolidBrush(b.ForeColor);
                g.DrawString(b.Text, b.Font, textBrush, rect, sf);
            };

            btn.Region  = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 200, 200, 14, 14));

            btn.Click += Button_Click;
            return btn;
        }

        // ── Event: Klik Tombol ───────────────────────────────
        private void Button_Click(object sender, EventArgs e)
        {
            // Akan diisi nanti setelah CalculatorLogic dibuat
            var btn = (Button) sender;
            string lbl = btn.Text;

            try
            {
                if (lbl == "AC")           _calc.Clear();
                else if (lbl == "+/-")     _calc.ToggleSign();
                else if (lbl == "%")       _calc.Percentange();
                else if (lbl == "=")       _calc.Calculate();
                else if (lbl is "+" or "−" or "×" or "÷")
                                           _calc.SetOperator(lbl);
                else                       _calc.InputDigit(lbl);
            }
            catch (DivideByZeroException)
            {
                lblDisplay.Text = "Error Woyyy!!";
                lblExpression.Text = "Tidak bisa dibagi 0";
                _calc.Clear();
                return ;
            }
            UpdateDisplay();
        }

        // update UI
        private void UpdateDisplay()
        {
            string text = _calc.CurrentDisplay;
            // Auto-resize font agar angka tidak terpotong
            lblDisplay.Font = text.Length > 10
                ? new Font("Segoe UI", 28f, FontStyle.Bold)
                : text.Length > 7
                    ? new Font("Segoe UI", 36f, FontStyle.Bold)
                    : new Font("Segoe UI", 42f, FontStyle.Bold);

            lblDisplay.Text    = text;
            lblExpression.Text = _calc.Expression;
        }


        //  fitur input user dari keybroad
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            string? key = keyData switch
            {
              Keys.D0 or Keys.NumPad0 => "0",
              Keys.D1 or Keys.NumPad1 => "1",
              Keys.D2 or Keys.NumPad2 => "2",
              Keys.D3 or Keys.NumPad3 => "3",
              Keys.D4 or Keys.NumPad4 => "4",
              Keys.D5 or Keys.NumPad5 => "5",
              Keys.D6 or Keys.NumPad6 => "6",
              Keys.D7 or Keys.NumPad7 => "7",
              Keys.D8 or Keys.NumPad8 => "8",
              Keys.D9 or Keys.NumPad9 => "9",
              Keys.Decimal or Keys.OemPeriod      => ".",
              Keys.Add => "+",
              Keys.Subtract => "-",
              Keys.Multiply => "*",
              Keys.Divide => "÷",
              Keys.End => "=",
              Keys.Escape => "AC",
              Keys.Back => "⌫",
              _         => null 
            };
            if (key == null) return base.ProcessCmdKey(ref msg,keyData);
            try
            {
                if      (key == "AC")                        _calc.Clear();
                else if (key == "⌫")                         _calc.BackSpace();
                else if (key == "=")                         _calc.Calculate();
                else if (key is "+" or "−" or "×" or "÷")   _calc.SetOperator(key);
                else                                        _calc.InputDigit(key);
            }
            catch (DivideByZeroException)
            {
                lblDisplay.Text    = "Error Woyyy!!";
                lblExpression.Text = "Tidak bisa dibagi 0";
                _calc.Clear();
                return true;
            }
            UpdateDisplay();
            return true;
        }
        // ── Helper: Rounded Rectangle Region (WinAPI) ────────
        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,    int nTopRect,
            int nRightRect,   int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);

        // ── Helper: Buat Path Sudut Membulat ─────────────────
        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d    = radius * 2;

            path.AddArc(r.X,         r.Y,          d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y,          d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d,   0, 90);
            path.AddArc(r.X,         r.Bottom - d, d, d,  90, 90);
            path.CloseFigure();

            return path;
        }

        // ── Helper: Warna Lebih Terang ────────────────────────
        private static Color Lighten(Color c, int amount) =>
            Color.FromArgb(
                Math.Min(255, c.R + amount),
                Math.Min(255, c.G + amount),
                Math.Min(255, c.B + amount));

        // ── Helper: Warna Lebih Gelap ─────────────────────────
        private static Color Darken(Color c, int amount) =>
            Color.FromArgb(
                Math.Max(0, c.R - amount),
                Math.Max(0, c.G - amount),
                Math.Max(0, c.B - amount));
    }
}