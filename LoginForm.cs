using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PassManagementSystem
{
    public partial class LoginForm : Form
    {
        private Database db = new Database();
        public static string CurrentUser { get; private set; }
        public static string CurrentRole { get; private set; }
        public static int CurrentEmployeeId { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            CreateBeautifulInterface();
        }

        private void CreateBeautifulInterface()
        {
            // Настройки формы
            this.Text = "Авторизация";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(400, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "🔐 АВТОРИЗАЦИЯ";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(100, 30);
            this.Controls.Add(lblTitle);

            // Иконка
            PictureBox pictureBox = new PictureBox();
            pictureBox.Image = SystemIcons.Shield.ToBitmap();
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.Size = new Size(80, 80);
            pictureBox.Location = new Point(160, 70);
            this.Controls.Add(pictureBox);

            int y = 160;

            // Логин
            Label lblLogin = new Label();
            lblLogin.Text = "Логин:";
            lblLogin.Font = new Font("Segoe UI", 11);
            lblLogin.Location = new Point(50, y);
            lblLogin.AutoSize = true;
            this.Controls.Add(lblLogin);

            TextBox txtUsername = new TextBox();
            txtUsername.Font = new Font("Segoe UI", 11);
            txtUsername.Location = new Point(50, y + 30);
            txtUsername.Size = new Size(300, 30);
            txtUsername.Text = "admin"; // для теста
            this.Controls.Add(txtUsername);

            y += 70;

            // Пароль
            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Font = new Font("Segoe UI", 11);
            lblPassword.Location = new Point(50, y);
            this.Controls.Add(lblPassword);

            TextBox txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.Location = new Point(50, y + 30);
            txtPassword.Size = new Size(300, 30);
            txtPassword.PasswordChar = '*';
            txtPassword.Text = "admin123"; // для теста
            this.Controls.Add(txtPassword);

            y += 70;

            // Кнопки
            Panel buttonPanel = new Panel();
            buttonPanel.BackColor = Color.White;
            buttonPanel.BorderStyle = BorderStyle.FixedSingle;
            buttonPanel.Location = new Point(50, y);
            buttonPanel.Size = new Size(300, 50);
            this.Controls.Add(buttonPanel);

            // Кнопка Войти
            Button btnLogin = new Button();
            btnLogin.Text = "🚪 Войти";
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            btnLogin.ForeColor = Color.White;
            btnLogin.BackColor = Color.FromArgb(46, 204, 113);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Size = new Size(140, 40);
            btnLogin.Location = new Point(10, 5);
            btnLogin.Cursor = Cursors.Hand;

            btnLogin.MouseEnter += (s, e) => { btnLogin.BackColor = Color.FromArgb(39, 174, 96); };
            btnLogin.MouseLeave += (s, e) => { btnLogin.BackColor = Color.FromArgb(46, 204, 113); };

            btnLogin.Click += (s, e) =>
            {
                Authenticate(txtUsername.Text, txtPassword.Text);
            };
            buttonPanel.Controls.Add(btnLogin);

            // Кнопка Выход
            Button btnExit = new Button();
            btnExit.Text = "❌ Выход";
            btnExit.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            btnExit.ForeColor = Color.White;
            btnExit.BackColor = Color.FromArgb(231, 76, 60);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Size = new Size(140, 40);
            btnExit.Location = new Point(160, 5);
            btnExit.Cursor = Cursors.Hand;

            btnExit.MouseEnter += (s, e) => { btnExit.BackColor = Color.FromArgb(192, 57, 43); };
            btnExit.MouseLeave += (s, e) => { btnExit.BackColor = Color.FromArgb(231, 76, 60); };

            btnExit.Click += (s, e) => Application.Exit();
            buttonPanel.Controls.Add(btnExit);
        }

        private void Authenticate(string username, string password)
        {
            try
            {
                string query = $"SELECT * FROM users WHERE username = '{username.Replace("'", "''")}' AND password = '{password.Replace("'", "''")}'";
                DataTable dt = db.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    CurrentUser = dt.Rows[0]["username"].ToString();
                    CurrentRole = dt.Rows[0]["role_name"].ToString();
                    CurrentEmployeeId = Convert.ToInt32(dt.Rows[0]["employee_id"]);

                    MessageBox.Show($"Добро пожаловать, {CurrentUser}!\nРоль: {CurrentRole}", "Успешный вход");

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка авторизации: " + ex.Message);
            }
        }

        // Метод для проверки прав
        public static bool IsAdmin()
        {
            return CurrentRole == "admin";
        }

        public static bool IsUser()
        {
            return CurrentRole == "user";
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Пустой метод
        }
    }
}