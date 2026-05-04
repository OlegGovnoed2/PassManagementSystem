using System;
using System.Drawing;
using System.Windows.Forms;

namespace PassManagementSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeBeautifulInterface();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Пустой метод для совместимости с дизайнером
        }

        private void InitializeBeautifulInterface()
        {
            // Настройки основной формы
            this.Text = "🏢 СИСТЕМА УПРАВЛЕНИЯ ПРОПУСКАМИ";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(900, 650);
            this.MinimumSize = new Size(800, 600);

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "🏢 СИСТЕМА УПРАВЛЕНИЯ ПРОПУСКАМИ";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            // Центрируем заголовок при изменении размера
            this.Layout += (s, e) =>
            {
                lblTitle.Location = new Point((this.ClientSize.Width - lblTitle.Width) / 2, 30);
            };

            // Информация о пользователе
            Label lblUserInfo = new Label();
            lblUserInfo.Text = $"👤 Пользователь: {SimpleLoginForm.CurrentUsername} | Роль: {SimpleLoginForm.CurrentUserRole}";
            lblUserInfo.Font = new Font("Segoe UI", 11, FontStyle.Italic);
            lblUserInfo.ForeColor = Color.FromArgb(52, 152, 219);
            lblUserInfo.AutoSize = true;
            this.Controls.Add(lblUserInfo);

            this.Layout += (s, e) =>
            {
                lblUserInfo.Location = new Point(10, this.ClientSize.Height - lblUserInfo.Height - 10);
            };

            // Панель для кнопок
            Panel mainPanel = new Panel();
            mainPanel.BackColor = Color.White;
            mainPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(mainPanel);

            this.Layout += (s, e) =>
            {
                int panelPadding = 20;
                mainPanel.Location = new Point(panelPadding, 100);
                mainPanel.Size = new Size(
                    this.ClientSize.Width - panelPadding * 2,
                    this.ClientSize.Height - 120 - lblUserInfo.Height
                );
            };

            // Заголовок внутри панели
            Label panelTitle = new Label();
            panelTitle.Text = "ГЛАВНОЕ МЕНЮ";
            panelTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            panelTitle.ForeColor = Color.FromArgb(52, 73, 94);
            panelTitle.AutoSize = true;
            mainPanel.Controls.Add(panelTitle);

            mainPanel.Layout += (s, e) =>
            {
                panelTitle.Location = new Point((mainPanel.ClientSize.Width - panelTitle.Width) / 2, 20);
            };

            // Создаем кнопки БЕЗ массивов (чтобы избежать ошибок индексов)
            CreateMenuButtons(mainPanel);
        }

        private void CreateMenuButtons(Panel container)
        {
            // Определяем кнопки и их свойства прямо в методе
            var buttons = new[]
            {
        new {
            Text = "👥 СОТРУДНИКИ",
            Color = Color.FromArgb(52, 152, 219),
            Handler = new EventHandler((s, e) => OpenForm(new EmployeesForm()))
        },
        new {
            Text = "🎫 ПРОПУСКА",
            Color = Color.FromArgb(46, 204, 113),
            Handler = new EventHandler((s, e) => OpenForm(new PassesForm()))
        },
        new {
            Text = "✅ СОГЛАСОВАНИЕ",
            Color = Color.FromArgb(155, 89, 182),
            Handler = new EventHandler((s, e) => OpenForm(new ApprovalForm()))
        },
        new {
            Text = "📊 ОТЧЕТЫ",
            Color = Color.FromArgb(241, 196, 15),
            Handler = new EventHandler((s, e) => OpenForm(new ReportsForm()))
        },
        new {
            Text = "🚪 ВЫХОД",
            Color = Color.FromArgb(231, 76, 60),
            Handler = new EventHandler((s, e) => Application.Exit())
        }
    };

            // FlowLayoutPanel для автоматического расположения
            FlowLayoutPanel flowPanel = new FlowLayoutPanel();
            flowPanel.FlowDirection = FlowDirection.LeftToRight;
            flowPanel.WrapContents = true;
            flowPanel.AutoScroll = true;
            container.Controls.Add(flowPanel);

            container.Layout += (s, e) =>
            {
                int flowMargin = 50;
                flowPanel.Location = new Point(flowMargin, 80);
                flowPanel.Size = new Size(
                    container.ClientSize.Width - flowMargin * 2,
                    container.ClientSize.Height - 100
                );
            };

            // Создаем кнопки
            foreach (var buttonInfo in buttons)
            {
                Button btn = new Button();
                btn.Text = buttonInfo.Text;
                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btn.ForeColor = Color.White;
                btn.BackColor = buttonInfo.Color;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Size = new Size(280, 80);
                btn.Margin = new Padding(10);
                btn.Cursor = Cursors.Hand;
                btn.TextAlign = ContentAlignment.MiddleCenter;

                // Сохраняем оригинальный цвет для восстановления
                Color originalColor = buttonInfo.Color;

                btn.MouseEnter += (s, e) =>
                {
                    btn.BackColor = DarkenColor(originalColor, 20);
                    btn.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                };

                btn.MouseLeave += (s, e) =>
                {
                    btn.BackColor = originalColor;
                    btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                };

                btn.Click += buttonInfo.Handler;

                flowPanel.Controls.Add(btn);
            }
        }

        private Color DarkenColor(Color color, int amount)
        {
            return Color.FromArgb(
                Math.Max(color.R - amount, 0),
                Math.Max(color.G - amount, 0),
                Math.Max(color.B - amount, 0)
            );
        }

        private void OpenForm(Form form)
        {
            try
            {
                form.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы: {ex.Message}", "Ошибка");
            }
        }
    }
}