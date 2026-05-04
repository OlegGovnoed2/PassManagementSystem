using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PassManagementSystem
{
    public partial class SimpleLoginForm : Form
    {
        private Database db = new Database();
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblTitle, lblUser, lblPass;
        private Button btnLogin, btnCancel;
        private Panel mainPanel;

        public static string CurrentUsername { get; private set; }
        public static string CurrentUserRole { get; private set; }
        public static int CurrentEmployeeId { get; private set; }

        public SimpleLoginForm()
        {
            InitializeAdaptiveInterface();
        }

        private void InitializeAdaptiveInterface()
        {
            this.Text = "Авторизация";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(450, 350);
            this.MinimumSize = new Size(400, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Главная панель
            mainPanel = new Panel();
            mainPanel.BackColor = Color.White;
            mainPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(mainPanel);

            // Заголовок
            lblTitle = new Label();
            lblTitle.Text = "🔐 ВХОД В СИСТЕМУ";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = true;
            mainPanel.Controls.Add(lblTitle);

            // Создаем элементы
            CreateFormElements();

            // Настраиваем компоновку
            SetupLayout();

            // Автофокус
            this.Load += (s, e) => txtUsername.Focus();
        }

        private void SetupLayout()
        {
            // Обработчик изменения размера формы
            this.Layout += (s, e) =>
            {
                int formPadding = 20;

                // Главная панель
                mainPanel.Location = new Point(formPadding, formPadding);
                mainPanel.Size = new Size(
                    this.ClientSize.Width - formPadding * 2,
                    this.ClientSize.Height - formPadding * 2
                );

                // Центрируем заголовок
                lblTitle.Location = new Point(
                    (mainPanel.ClientSize.Width - lblTitle.Width) / 2,
                    20
                );

                // Рассчитываем позиции элементов
                int panelPadding = 40;
                int elementWidth = mainPanel.ClientSize.Width - panelPadding * 2;
                int labelWidth = 100;
                int controlWidth = elementWidth - labelWidth - 10;
                int currentY = lblTitle.Bottom + 30;

                // Логин
                lblUser.Location = new Point(panelPadding, currentY);
                txtUsername.Location = new Point(panelPadding + labelWidth, currentY);
                txtUsername.Size = new Size(controlWidth, 30);
                currentY += 50;

                // Пароль
                lblPass.Location = new Point(panelPadding, currentY);
                txtPassword.Location = new Point(panelPadding + labelWidth, currentY);
                txtPassword.Size = new Size(controlWidth, 30);
                currentY += 60;

                // Кнопки
                int buttonWidth = (elementWidth - 20) / 2;
                btnLogin.Location = new Point(panelPadding, currentY);
                btnLogin.Size = new Size(buttonWidth, 40);

                btnCancel.Location = new Point(panelPadding + buttonWidth + 20, currentY);
                btnCancel.Size = new Size(buttonWidth, 40);
            };
        }

        private void CreateFormElements()
        {
            // Метка логина
            lblUser = new Label();
            lblUser.Text = "Логин:";
            lblUser.Font = new Font("Segoe UI", 12);
            lblUser.AutoSize = true;
            mainPanel.Controls.Add(lblUser);

            // Поле логина
            txtUsername = new TextBox();
            txtUsername.Font = new Font("Segoe UI", 12);
            txtUsername.Text = "admin";
            mainPanel.Controls.Add(txtUsername);

            // Метка пароля
            lblPass = new Label();
            lblPass.Text = "Пароль:";
            lblPass.Font = new Font("Segoe UI", 12);
            lblPass.AutoSize = true;
            mainPanel.Controls.Add(lblPass);

            // Поле пароля
            txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.PasswordChar = '*';
            txtPassword.Text = "admin123";
            mainPanel.Controls.Add(txtPassword);

            // Кнопка Войти
            btnLogin = new Button();
            btnLogin.Text = "ВОЙТИ";
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(46, 204, 113);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;
            mainPanel.Controls.Add(btnLogin);

            // Кнопка Отмена
            btnCancel = new Button();
            btnCancel.Text = "ОТМЕНА";
            btnCancel.Font = new Font("Segoe UI", 12);
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };
            mainPanel.Controls.Add(btnCancel);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SimpleAuth(username, password);
        }

        private void SimpleAuth(string username, string password)
        {
            try
            {
                // Правильный запрос с JOIN
                string query = $@"
            SELECT 
                u.username, 
                u.employee_id,
                ur.role_name,
                ur.role_id
            FROM users u
            JOIN user_roles ur ON u.role_id = ur.role_id
            WHERE u.username = '{username.Replace("'", "''")}' 
              AND u.password = '{password.Replace("'", "''")}' 
              AND u.is_active = TRUE";

                DataTable dt = db.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    CurrentUsername = dt.Rows[0]["username"].ToString();
                    CurrentUserRole = dt.Rows[0]["role_name"].ToString();
                    CurrentEmployeeId = Convert.ToInt32(dt.Rows[0]["employee_id"]);

                    MessageBox.Show($"Вход выполнен!\nПользователь: {CurrentUsername}\nРоль: {CurrentUserRole}");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}");
            }
        }

        private void SimpleLoginForm_Load(object sender, EventArgs e)
        {
            // Пустой метод для совместимости
        }
    }
}