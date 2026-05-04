using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace PassManagementSystem
{
    public partial class ReportsForm : Form
    {
        private Database db = new Database();
        private DataGridView dataGridView1;
        private Label lblReportTitle;
        private Button btnReport1, btnReport2, btnReport3, btnClose;

        public ReportsForm()
        {
            InitializeComponent(); // ← вызывается Designer'ом

            if (SimpleLoginForm.CurrentUserRole == "security")
            {
                MessageBox.Show("Охрана не может просматривать отчёты", "Доступ запрещён");
                this.Close();
                return;
            }

            CreateCustomInterface();
            LoadAllPasses();
        }

        private void CreateCustomInterface()
        {
            this.Text = "📊 Отчёты по пропускам";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1100, 650);
            this.MinimumSize = new Size(800, 500);

            Label lblTitle = new Label
            {
                Text = "📊 ОТЧЁТЫ ПО ПРОПУСКАМ",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            this.Controls.Add(lblTitle);

            lblReportTitle = new Label
            {
                Text = "Все пропуски",
                Font = new Font("Segoe UI", 12, FontStyle.Italic),
                ForeColor = Color.FromArgb(52, 152, 219),
                AutoSize = true,
                Location = new Point(20, 70)
            };
            this.Controls.Add(lblReportTitle);

            dataGridView1 = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(1060, 480),
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 10),
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            this.Controls.Add(dataGridView1);

            Panel buttonPanel = new Panel
            {
                Location = new Point(20, 590),
                Size = new Size(1060, 50),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(buttonPanel);

            btnReport1 = CreateButton("📋 Все пропуски", Color.FromArgb(46, 204, 113), 0);
            btnReport1.Click += (s, e) => LoadAllPasses();
            buttonPanel.Controls.Add(btnReport1);

            btnReport2 = CreateButton("👥 По сотрудникам", Color.FromArgb(52, 152, 219), 210);
            btnReport2.Click += (s, e) => LoadPassesByEmployee();
            buttonPanel.Controls.Add(btnReport2);

            btnReport3 = CreateButton("🏷️ По типам", Color.FromArgb(155, 89, 182), 420);
            btnReport3.Click += (s, e) => LoadPassesByType();
            buttonPanel.Controls.Add(btnReport3);

            btnClose = CreateButton("🚪 Закрыть", Color.FromArgb(149, 165, 166), 630);
            btnClose.Click += (s, e) => this.Close();
            buttonPanel.Controls.Add(btnClose);
        }

        private Button CreateButton(string text, Color color, int x)
        {
            return new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 40),
                Location = new Point(x, 5),
                Cursor = Cursors.Hand
            };
        }

        private void LoadAllPasses()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.pass_id,
                        e.last_name || ' ' || e.first_name AS Сотрудник,
                        pt.type_name AS Тип,
                        p.start_date AS Начало,
                        p.end_date AS Окончание,
                        ps.status_name AS Статус,
                        p.reason AS Причина
                    FROM passes p
                    JOIN employees e ON p.employee_id = e.employee_id
                    JOIN pass_types pt ON p.type_id = pt.type_id
                    JOIN pass_statuses ps ON p.status_id = ps.status_id
                    ORDER BY p.start_date DESC";

                DataTable dt = db.ExecuteQuery(query);
                dataGridView1.DataSource = dt;
                FormatDateColumns(new[] { "Начало", "Окончание" });
                lblReportTitle.Text = "Все пропуски (по дате начала)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void LoadPassesByEmployee()
        {
            try
            {
                string query = @"
                    SELECT 
                        e.last_name || ' ' || e.first_name AS Сотрудник,
                        COUNT(*) AS Пропуски,
                        string_agg(DISTINCT pt.type_name, ', ') AS Типы,
                        MIN(p.start_date) AS Первый_пропуск,
                        MAX(p.end_date) AS Последний_пропуск
                    FROM passes p
                    JOIN employees e ON p.employee_id = e.employee_id
                    JOIN pass_types pt ON p.type_id = pt.type_id
                    GROUP BY e.employee_id, e.last_name, e.first_name
                    ORDER BY Пропуски DESC";

                DataTable dt = db.ExecuteQuery(query);
                dataGridView1.DataSource = dt;
                FormatDateColumns(new[] { "Первый_пропуск", "Последний_пропуск" });
                lblReportTitle.Text = "Статистика по сотрудникам";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void LoadPassesByType()
        {
            try
            {
                string query = @"
                    SELECT 
                        pt.type_name AS Тип_пропуска,
                        COUNT(*) AS Всего,
                        COUNT(DISTINCT p.employee_id) AS Уникальных_сотрудников
                    FROM passes p
                    JOIN pass_types pt ON p.type_id = pt.type_id
                    GROUP BY pt.type_id, pt.type_name
                    ORDER BY Всего DESC";

                DataTable dt = db.ExecuteQuery(query);
                dataGridView1.DataSource = dt;
                lblReportTitle.Text = "Статистика по типам пропусков";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void FormatDateColumns(string[] columnNames)
        {
            foreach (string col in columnNames)
            {
                if (dataGridView1.Columns.Contains(col))
                    dataGridView1.Columns[col].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }
    }
}