using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Kalkulator
{
    public partial class Form1 : Form
    {
        // ── Logic ─────────────────────────────────────────
        private readonly CalculatorLogic _calc = new CalculatorLogic();

        // ── Colors ────────────────────────────────────────
        private readonly Color BG_COLOR       = Color.FromArgb(28, 28, 30);
        private readonly Color BTN_DARK       = Color.FromArgb(51, 51, 51);
        private readonly Color BTN_MEDIUM     = Color.FromArgb(80, 80, 80);
        private readonly Color BTN_OPERATOR   = Color.FromArgb(255, 159, 10);
        private readonly Color TEXT_PRIMARY   = Color.White;
        private readonly Color TEXT_SECONDARY = Color.FromArgb(142, 142, 147);

        // ── UI Controls ───────────────────────────────────
        private Label lblExpression;
        private Label lblDisplay;
        private TableLayoutPanel btnPanel;
        private Panel displayPanel;
        
        // ── Custom Title Bar Controls (Untuk Fullscreen) ──
        private Panel customControlBox;
        private Label lblTitle;
        private TableLayoutPanel pnlButtons;
        private Button btnCustomMinimize;
        private Button btnCustomMaximize;
        private Button btnCustomClose;

        // ── Fullscreen & Scaling ──────────────────────────
        private bool _isFullScreen = false;
        private FormBorderStyle _originalBorderStyle;
        private Rectangle _originalBounds;
        private readonly float _baseWidth = 380f;
        private float _scaleFactor = 1f;
        private const int BASE_RADIUS = 14;
        private const float MAX_SCALE = 2.5f;

        // ── Constructor ───────────────────────────────────
        public Form1()
        {
            InitializeComponent();
            SetupForm();
            SetupButtons();
            SetupDisplay();
            SetupCustomControlBox(); 
        }

        // ── Setup Form ────────────────────────────────────
        private void SetupForm()
        {
            Text            = "Kalkulator";
            Size            = new Size(380, 600);
            MinimumSize     = new Size(340, 560);
            BackColor       = BG_COLOR;
            FormBorderStyle = FormBorderStyle.Sizable;     
            MaximizeBox     = true;
            MinimizeBox     = true;
            ControlBox      = true;
            StartPosition   = FormStartPosition.CenterScreen;
            Font            = new Font("Segoe UI", 10f, FontStyle.Regular);
            AutoScaleMode   = AutoScaleMode.Dpi;

            Resize += (s, e) => {
                // Jika aplikasi sedang di-minimize, jangan lakukan kalkulasi ulang scaling dahulu
                if (this.WindowState == FormWindowState.Minimized) return;
                ApplyScaling();
            };

            try { Icon = new Icon("public/icon/logo.ico"); } catch { }
        }

        // ── Setup Custom Control Box & Title ──────────────
        private void SetupCustomControlBox()
        {
            customControlBox = new Panel
            {
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.Transparent,
                Visible = false 
            };

            lblTitle = new Label
            {
                Text = this.Text,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 300
            };

            pnlButtons = new TableLayoutPanel
            {
                Dock = DockStyle.Right,
                ColumnCount = 3,
                RowCount = 1,
                Width = 120, 
                BackColor = Color.Transparent
            };

            pnlButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // Tombol minimize diatur agar langsung mengubah WindowState tanpa merusak state fullscreen
            btnCustomMinimize = CreateControlBoxButton("─", (s, e) => this.WindowState = FormWindowState.Minimized);
            btnCustomMaximize = CreateControlBoxButton("❐", (s, e) => ToggleFullScreen());
            btnCustomClose    = CreateControlBoxButton("✕", (s, e) => this.Close());

            pnlButtons.Controls.Add(btnCustomMinimize, 0, 0);
            pnlButtons.Controls.Add(btnCustomMaximize, 1, 0);
            pnlButtons.Controls.Add(btnCustomClose, 2, 0);

            customControlBox.Controls.Add(lblTitle);
            customControlBox.Controls.Add(pnlButtons);

            displayPanel.Controls.Add(customControlBox);
            customControlBox.BringToFront();
        }

        private Button CreateControlBoxButton(string text, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill, 
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(45, 45, 48),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(2) 
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 70, 75);
            btn.Click += onClick;
            return btn;
        }

        // ── Intercept Windows Maximize / Restore ──────────
        protected override void WndProc(ref Message m)
        {
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MAXIMIZE   = 0xF030;
            const int SC_RESTORE    = 0xF120;

            if (m.Msg == WM_SYSCOMMAND)
            {
                int cmd = m.WParam.ToInt32() & 0xFFF0;

                // FIX BUG MINIMIZE: Jika aksi dipicu saat aplikasi sedang minimized, lewatkan intersep agar tidak merusak posisi fullscreen
                if (this.WindowState == FormWindowState.Minimized)
                {
                    base.WndProc(ref m);
                    return;
                }

                if (cmd == SC_MAXIMIZE && !_isFullScreen)
                {
                    ToggleFullScreen();
                    return;
                }
                if (cmd == SC_RESTORE && _isFullScreen)
                {
                    ToggleFullScreen();
                    return;
                }
            }
            base.WndProc(ref m);
        }

        // ── Toggle Fullscreen ─────────────────────────────
        public void ToggleFullScreen()
        {
            if (!_isFullScreen)
            {
                _originalBorderStyle = FormBorderStyle;
                _originalBounds      = Bounds;

                var screen      = Screen.FromControl(this);
                FormBorderStyle = FormBorderStyle.None;
                WindowState     = FormWindowState.Normal;
                Bounds          = screen.Bounds;
                TopMost         = false;
                _isFullScreen   = true;
                
                customControlBox.Visible = true; 
            }
            else
            {
                FormBorderStyle = _originalBorderStyle;
                WindowState     = FormWindowState.Normal;
                Bounds          = _originalBounds;
                TopMost         = false;
                _isFullScreen   = false;
                
                customControlBox.Visible = false; 
            }
            ApplyScaling();
        }

        // ── Apply Scaling to Fonts & Radius ───────────────
        private void ApplyScaling()
        {
            // Jangan lakukan kalkulasi scaling jika window sedang mengecil habis ke taskbar
            if (this.WindowState == FormWindowState.Minimized) return;

            _scaleFactor = Math.Min(this.Width / _baseWidth, MAX_SCALE);

            if (customControlBox != null && _isFullScreen)
            {
                customControlBox.Height = (int)(40 * _scaleFactor);
                
                lblTitle.Font = new Font("Segoe UI", 10f * _scaleFactor, FontStyle.Regular);
                lblTitle.Width = (int)(300 * _scaleFactor);

                pnlButtons.Width = (int)(130 * _scaleFactor); 
                pnlButtons.Height = customControlBox.Height;

                float fontSize = Math.Max(8f, 9f * _scaleFactor);

                foreach (Control c in pnlButtons.Controls)
                {
                    if (c is Button b)
                    {
                        b.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                    }
                }
            }

            displayPanel.Padding = _isFullScreen
                ? new Padding(16, 5, 16, 5)   
                : new Padding(16, 10, 16, 0);  

            if (displayPanel != null)
            {
                displayPanel.Height = _isFullScreen
                ? (int)(220 * _scaleFactor)   
                : (int)(140 * _scaleFactor);  
                
                lblDisplay.Height    = (int)(90  * _scaleFactor);
                lblExpression.Height = (int)(36  * _scaleFactor);
            }

            string text    = _calc?.CurrentDisplay ?? "0";
            float baseSize = text.Length > 10 ? 28f : text.Length > 7 ? 36f : 42f;
            lblDisplay.Font    = new Font("Segoe UI", baseSize * _scaleFactor, FontStyle.Bold);
            lblExpression.Font = new Font("Segoe UI", 13f * _scaleFactor, FontStyle.Regular);

            if (btnPanel == null) return;

            float scaledFont   = 18f * _scaleFactor;
            int   scaledRadius = (int)(BASE_RADIUS * _scaleFactor);

            foreach (Control control in btnPanel.Controls)
            {
                if (control is not Button btn) continue;

                btn.Font   = new Font("Segoe UI", scaledFont, FontStyle.Regular);
                btn.Region = Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, btn.Width, btn.Height, scaledRadius, scaledRadius));
                btn.Invalidate();
            }
            Invalidate();
        }

        // ── Setup Display ─────────────────────────────────
        private void SetupDisplay()
        {
            displayPanel = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 140,
                BackColor = BG_COLOR,
                Padding   = new Padding(16, 10, 16, 0)
            };

            lblExpression = new Label
            {
                Dock      = DockStyle.Bottom, 
                Height    = 36,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = TEXT_SECONDARY,
                BackColor = BG_COLOR,
                Font      = new Font("Segoe UI", 13f),
                Text      = "",
                AutoSize  = false
            };

            lblDisplay = new Label
            {
                Dock      = DockStyle.Bottom, 
                Height    = 90,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = TEXT_PRIMARY,
                BackColor = BG_COLOR,
                Font      = new Font("Segoe UI", 42f, FontStyle.Bold),
                Text      = "0",
                AutoSize  = false
            };

            displayPanel.Controls.Add(lblExpression);
            displayPanel.Controls.Add(lblDisplay);
            Controls.Add(displayPanel);
        }

        // ── Setup Buttons ─────────────────────────────────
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

            for (int i = 0; i < 4; i++)
                btnPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            for (int i = 0; i < 5; i++)
                btnPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));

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

                ("0",   0, 4, 2, "number"),
                (".",   2, 4, 1, "number"),
                ("=",   3, 4, 1, "equals"),
            };

            foreach (var (label, col, row, span, type) in buttons)
            {
                var btn = CreateButton(label, type);
                btnPanel.Controls.Add(btn, col, row);
                if (span > 1) btnPanel.SetColumnSpan(btn, span);
            }

            Controls.Add(btnPanel);
        }

        // ── Create Button ─────────────────────────────────
        private Button CreateButton(string label, string type)
        {
            Color bg = type switch
            {
                "dark"               => BTN_DARK,
                "operator" or "equals" => BTN_OPERATOR,
                _                    => BTN_MEDIUM
            };
            Color fg = type is "dark" or "number" ? TEXT_PRIMARY : Color.White;

            var btn = new Button
            {
                Text                  = label,
                Dock                  = DockStyle.Fill,
                FlatStyle             = FlatStyle.Flat,
                BackColor             = bg,
                ForeColor             = fg,
                Font                  = new Font("Segoe UI", 18f, FontStyle.Regular),
                Margin                = new Padding(5),
                Cursor                = Cursors.Hand,
                Tag                   = type,
                UseVisualStyleBackColor = false
            };

            btn.FlatAppearance.BorderSize         = 0;
            btn.FlatAppearance.MouseOverBackColor = Lighten(bg, 20);
            btn.FlatAppearance.MouseDownBackColor = Darken(bg, 20);

            btn.Paint += (s, e) =>
            {
                var b    = (Button)s;
                var g    = e.Graphics;
                var rect = new Rectangle(0, 0, b.Width - 1, b.Height - 1);
                int radius = (int)(BASE_RADIUS * _scaleFactor);

                g.SmoothingMode = SmoothingMode.AntiAlias;

                using var path  = RoundedRect(rect, radius);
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

            btn.SizeChanged += (s, e) =>
            {
                int radius  = (int)(BASE_RADIUS * _scaleFactor);
                btn.Region  = Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, btn.Width, btn.Height, radius, radius));
            };

            btn.Click += Button_Click;
            return btn;
        }

        // ── Button Click ──────────────────────────────────
        private void Button_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            try
            {
                switch (btn.Text)
                {
                    case "AC":                          _calc.Clear();              break;
                    case "+/-":                         _calc.ToggleSign();         break;
                    case "%":                           _calc.Percentage();         break;
                    case "=":                           _calc.Calculate();          break;
                    case "+" or "−" or "×" or "÷":     _calc.SetOperator(btn.Text); break;
                    default:                            _calc.InputDigit(btn.Text); break;
                }
            }
            catch (DivideByZeroException)
            {
                lblDisplay.Text    = "Error Woyyy!!";
                lblExpression.Text = "Tidak bisa dibagi 0";
                _calc.Clear();
                return;
            }
            UpdateDisplay();
        }

        // ── Update Display ────────────────────────────────
        private void UpdateDisplay()
        {
            string text = _calc.CurrentDisplay;
            float size  = text.Length > 10 ? 28f : text.Length > 7 ? 36f : 42f;

            lblDisplay.Font    = new Font("Segoe UI", size * _scaleFactor, FontStyle.Bold);
            lblDisplay.Text    = text;
            lblExpression.Text = _calc.Expression;
        }

        // ── Keyboard Input ────────────────────────────────
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F11)
            {
                ToggleFullScreen();
                return true;
            }

            if (keyData == Keys.Escape)
            {
                if (_isFullScreen) ToggleFullScreen();
                else _calc.Clear();
                UpdateDisplay();
                return true;
            }

            string? key = keyData switch
            {
                Keys.D0 or Keys.NumPad0        => "0",
                Keys.D1 or Keys.NumPad1        => "1",
                Keys.D2 or Keys.NumPad2        => "2",
                Keys.D3 or Keys.NumPad3        => "3",
                Keys.D4 or Keys.NumPad4        => "4",
                Keys.D5 or Keys.NumPad5        => "5",
                Keys.D6 or Keys.NumPad6        => "6",
                Keys.D7 or Keys.NumPad7        => "7",
                Keys.D8 or Keys.NumPad8        => "8",
                Keys.D9 or Keys.NumPad9        => "9",
                Keys.Decimal or Keys.OemPeriod => ".",
                Keys.Add                       => "+",
                Keys.Subtract                  => "−",
                Keys.Multiply                  => "×",
                Keys.Divide                    => "÷",
                Keys.Enter                     => "=",
                Keys.Back                      => "⌫",
                _                              => null
            };

            if (key == null) return base.ProcessCmdKey(ref msg, keyData);

            try
            {
                switch (key)
                {
                    case "⌫":                       _calc.BackSpace();          break;
                    case "=":                       _calc.Calculate();          break;
                    case "+" or "−" or "×" or "÷": _calc.SetOperator(key);     break;
                    default:                        _calc.InputDigit(key);      break;
                }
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

        // ── WinAPI ───────────────────────────────────────
        [DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int l, int t, int r, int b, int w, int h);

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d    = radius * 2;

            path.AddArc(r.X,         r.Y,          d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y,          d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d,   0, 90);
            path.AddArc(r.X,         r.Bottom - d, d, d,  90, 90);
            path.CloseFigure();

            return path;
        }

        private static Color Lighten(Color color, int amount) =>
            Color.FromArgb(
                Math.Min(255, color.R + amount),
                Math.Min(255, color.G + amount),
                Math.Min(255, color.B + amount));

        private static Color Darken(Color color, int amount) =>
            Color.FromArgb(
                Math.Max(0, color.R - amount),
                Math.Max(0, color.G - amount),
                Math.Max(0, color.B - amount));
    }
}