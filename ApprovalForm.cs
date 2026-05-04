using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PassManagementSystem
{
    public partial class ApprovalForm : Form
    {
        private Database db = new Database();
        private DataGridView dataGridView1;
        private Button btnApprove, btnReject, btnTestData, btnRefresh, btnClose;
        private Label lblTitle;

        public ApprovalForm()
        {
            if (SimpleLoginForm.CurrentUserRole != "hr_manager")
            {
                MessageBox.Show("Только HR-менеджер может согласовывать пропуски", "Доступ запрещён");
                this.Close();
                return;
            }
            InitializeForm();
            LoadPendingPasses();
        }

        private void InitializeForm()
        {
            this.Text = "✅ Согласование пропусков";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 600);

            lblTitle = new Label
            {
                Text = "✅ СОГЛАСОВАНИЕ ПРОПУСКОВ",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            this.Controls.Add(lblTitle);

            dataGridView1 = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(960, 420),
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

            Panel panel = new Panel { Location = new Point(20, 520), Size = new Size(960, 50), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(panel);

            int x = 0;
            btnApprove = CreateButton("✅ Одобрить", Color.FromArgb(46, 204, 113), x);
            btnApprove.Click += BtnApprove_Click;
            panel.Controls.Add(btnApprove);

            x += 190;
            btnReject = CreateButton("❌ Отклонить", Color.FromArgb(231, 76, 60), x);
            btnReject.Click += BtnReject_Click;
            panel.Controls.Add(btnReject);

            x += 190;
            btnTestData = CreateButton("🧪 Тестовые данные", Color.FromArgb(155, 89, 182), x);
            btnTestData.Click += BtnTestData_Click;
            panel.Controls.Add(btnTestData);

            x += 190;
            btnRefresh = CreateButton("🔄 Обновить", Color.FromArgb(243, 156, 18), x);
            btnRefresh.Click += (s, e) => LoadPendingPasses();
            panel.Controls.Add(btnRefresh);

            x += 190;
            btnClose = CreateButton("🚪 Закрыть", Color.FromArgb(149, 165, 166), x);
            btnClose.Click += (s, e) => this.Close();
            panel.Controls.Add(btnClose);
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
                Size = new Size(180, 40),
                Location = new Point(x, 5),
                Cursor = Cursors.Hand
            };
        }

        private void LoadPendingPasses()
        {
            try
            {
                // Предполагается, что статус "На согласовании" = 3
                // Если у тебя другое ID — замени @statusId
                string query = @"
                    SELECT 
                        p.pass_id,
                        e.last_name || ' ' || e.first_name AS employee_name,
                        pt.type_name,
                        p.start_date,
                        p.end_date,
                        ps.status_name,
                        p.reason
                    FROM passes p
                    JOIN employees e ON p.employee_id = e.employee_id
                    JOIN pass_types pt ON p.type_id = pt.type_id
                    JOIN pass_statuses ps ON p.status_id = ps.status_id
                    WHERE p.status_id = @statusId
                    ORDER BY p.start_date";

                var p = new Dictionary<string, object> { { "@statusId", 1 } }; // ← ВАЖНО: твой ID статуса "На согласовании"
                DataTable dt = db.ExecuteQuery(query, p);

                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns.Contains("pass_id")) dataGridView1.Columns["pass_id"].Visible = false;
                if (dataGridView1.Columns.Contains("employee_name")) dataGridView1.Columns["employee_name"].HeaderText = "Сотрудник";
                if (dataGridView1.Columns.Contains("type_name")) dataGridView1.Columns["type_name"].HeaderText = "Тип пропуска";
                if (dataGridView1.Columns.Contains("start_date"))
                {
                    dataGridView1.Columns["start_date"].HeaderText = "Дата начала";
                    dataGridView1.Columns["start_date"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
                if (dataGridView1.Columns.Contains("end_date"))
                {
                    dataGridView1.Columns["end_date"].HeaderText = "Дата окончания";
                    dataGridView1.Columns["end_date"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
                if (dataGridView1.Columns.Contains("status_name")) dataGridView1.Columns["status_name"].HeaderText = "Статус";
                if (dataGridView1.Columns.Contains("reason")) dataGridView1.Columns["reason"].HeaderText = "Причина";

                foreach (DataGridViewColumn col in dataGridView1.Columns)
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка");
            }
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            ChangePassStatus(1); // Активен
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            ChangePassStatus(2); // Аннулирован или Отклонён
        }

        private void ChangePassStatus(int newStatusId)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пропуск для согласования", "Внимание");
                return;
            }

            try
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                int passId = 0;

                if (row.DataBoundItem is DataRowView drv && drv.Row.Table.Columns.Contains("pass_id"))
                    passId = Convert.ToInt32(drv.Row["pass_id"]);
                else if (dataGridView1.Columns.Contains("pass_id") && row.Cells["pass_id"].Value != null)
                    passId = Convert.ToInt32(row.Cells["pass_id"]);

                if (passId == 0)
                {
                    MessageBox.Show("Не удалось определить ID пропуска", "Ошибка");
                    return;
                }

                string query = "UPDATE passes SET status_id = @statusId WHERE pass_id = @passId";
                var p = new Dictionary<string, object>
                {
                    { "@statusId", newStatusId },
                    { "@passId", passId }
                };

                if (db.ExecuteNonQuery(query, p) > 0)
                {
                    MessageBox.Show(newStatusId == 1 ? "Пропуск одобрен!" : "Пропуск отклонён!", "Успех");
                    LoadPendingPasses();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка");
            }
        }

        private void BtnTestData_Click(object sender, EventArgs e)
        {
            try
            {
                // Найдём любого сотрудника и тип пропуска
                var emp = db.ExecuteQuery("SELECT employee_id FROM employees LIMIT 1");
                var type = db.ExecuteQuery("SELECT type_id FROM pass_types LIMIT 1");

                if (emp.Rows.Count == 0 || type.Rows.Count == 0)
                {
                    MessageBox.Show("Нет сотрудников или типов пропусков в БД", "Ошибка");
                    return;
                }

                int empId = Convert.ToInt32(emp.Rows[0]["employee_id"]);
                int typeId = Convert.ToInt32(type.Rows[0]["type_id"]);

                string query = @"
                    INSERT INTO passes (employee_id, type_id, status_id, start_date, end_date, reason)
                    VALUES (@empId, @typeId, @statusId, @start, @end, @reason)";

                var p = new Dictionary<string, object>
                {
                    { "@empId", empId },
                    { "@typeId", typeId },
                    { "@statusId", 1 }, // На согласовании
                    { "@start", DateTime.Now },
                    { "@end", DateTime.Now.AddDays(30) },
                    { "@reason", "Тестовый пропуск для согласования" }
                };

                if (db.ExecuteNonQuery(query, p) > 0)
                {
                    MessageBox.Show("Тестовый пропуск добавлен в очередь на согласование", "Успех");
                    LoadPendingPasses();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления тестового пропуска: {ex.Message}", "Ошибка");
            }
        }
        private void ApprovalForm_Load(object sender, EventArgs e)
        {
            // Пусто — всё уже загружено в конструкторе
        }
    }
}