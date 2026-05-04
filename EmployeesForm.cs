using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PassManagementSystem
{
    public partial class EmployeesForm : Form
    {
        private Database db = new Database();
        private DataGridView dataGridView1;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnClose;
        private Label lblTitle;
        private Panel buttonPanel;

        public EmployeesForm()
        {
            if (SimpleLoginForm.CurrentUserRole != "admin" &&
                SimpleLoginForm.CurrentUserRole != "hr_manager")
            {
                MessageBox.Show("У вас нет прав для доступа к этой форме!", "Доступ запрещен");
                this.Close();
                return;
            }

            InitializeInterface();
            LoadEmployees();
        }

        private void InitializeInterface()
        {
            this.Text = "Управление сотрудниками";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 600);
            this.MinimumSize = new Size(800, 500);

            // Заголовок
            lblTitle = new Label();
            lblTitle.Text = "👥 УПРАВЛЕНИЕ СОТРУДНИКАМИ";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);
            this.Controls.Add(lblTitle);

            // Панель для кнопок
            buttonPanel = new Panel();
            buttonPanel.BackColor = Color.White;
            buttonPanel.BorderStyle = BorderStyle.FixedSingle;
            buttonPanel.Location = new Point(20, 70);
            buttonPanel.Size = new Size(this.ClientSize.Width - 40, 80);
            this.Controls.Add(buttonPanel);

            // Кнопки
            btnAdd = CreateButton("➕ Добавить", Color.FromArgb(46, 204, 113), 20);
            btnAdd.Click += btnAdd_Click;
            buttonPanel.Controls.Add(btnAdd);

            btnEdit = CreateButton("✏️ Редактировать", Color.FromArgb(52, 152, 219), 200);
            btnEdit.Click += btnEdit_Click;
            buttonPanel.Controls.Add(btnEdit);

            btnDelete = CreateButton("🗑️ Удалить", Color.FromArgb(231, 76, 60), 380);
            btnDelete.Click += btnDelete_Click;
            buttonPanel.Controls.Add(btnDelete);

            btnRefresh = CreateButton("🔄 Обновить", Color.FromArgb(155, 89, 182), 560);
            btnRefresh.Click += btnRefresh_Click;
            buttonPanel.Controls.Add(btnRefresh);

            btnClose = CreateButton("🚪 Закрыть", Color.FromArgb(149, 165, 166), 740);
            btnClose.Click += (s, e) => this.Close();
            buttonPanel.Controls.Add(btnClose);

            // DataGridView
            dataGridView1 = new DataGridView();
            dataGridView1.Location = new Point(20, 170);
            dataGridView1.Size = new Size(this.ClientSize.Width - 40, this.ClientSize.Height - 210);
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.FixedSingle;
            dataGridView1.Font = new Font("Segoe UI", 10);
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            this.Controls.Add(dataGridView1);

            // Обработчик изменения размера
            this.Resize += (s, e) =>
            {
                buttonPanel.Size = new Size(this.ClientSize.Width - 40, 80);
                dataGridView1.Size = new Size(this.ClientSize.Width - 40, this.ClientSize.Height - 210);
            };
        }

        private Button CreateButton(string text, Color color, int x)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 11);
            btn.ForeColor = Color.White;
            btn.BackColor = color;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Size = new Size(170, 50);
            btn.Location = new Point(x, 15);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) => btn.BackColor = DarkenColor(color);
            btn.MouseLeave += (s, e) => btn.BackColor = color;

            return btn;
        }

        private Color DarkenColor(Color color)
        {
            return Color.FromArgb(
                Math.Max(color.R - 30, 0),
                Math.Max(color.G - 30, 0),
                Math.Max(color.B - 30, 0));
        }

        // ========== СТАРЫЕ РАБОЧИЕ МЕТОДЫ ==========

        private void LoadEmployees()
        {
            try
            {
                string query = @"
                    SELECT 
                        e.employee_id,
                        e.last_name,
                        e.first_name,
                        e.middle_name,
                        COALESCE(d.department_name, 'Не указан') as department,
                        COALESCE(p.position_name, 'Не указана') as position,
                        e.hire_date
                    FROM employees e
                    LEFT JOIN departments d ON e.department_id = d.department_id
                    LEFT JOIN positions p ON e.position_id = p.position_id
                    ORDER BY e.last_name, e.first_name";

                DataTable dt = db.ExecuteQuery(query);
                dataGridView1.DataSource = dt;
                ApplyColumnSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка");
            }
        }

        private void ApplyColumnSettings()
        {
            if (dataGridView1.Columns.Count == 0) return;

            RenameColumn("employee_id", "ID", true);
            RenameColumn("last_name", "Фамилия");
            RenameColumn("first_name", "Имя");
            RenameColumn("middle_name", "Отчество");
            RenameColumn("department", "Отдел");
            RenameColumn("position", "Должность");
            RenameColumn("hire_date", "Дата приёма");

            if (dataGridView1.Columns.Contains("Дата приёма"))
            {
                dataGridView1.Columns["Дата приёма"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dataGridView1.Columns["Дата приёма"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void RenameColumn(string originalName, string newName, bool hide = false)
        {
            if (dataGridView1.Columns.Contains(originalName))
            {
                dataGridView1.Columns[originalName].HeaderText = newName;
                dataGridView1.Columns[originalName].Visible = !hide;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            EmployeeEditForm editForm = new EmployeeEditForm();
            editForm.EmployeeId = 0;

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
                MessageBox.Show("Новый сотрудник добавлен!", "Успех");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Внимание");
                return;
            }

            try
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                int employeeId = 0;

                // Способ 1: через DataBoundItem — самый надёжный
                if (row.DataBoundItem is DataRowView drv && drv.Row.Table.Columns.Contains("employee_id"))
                {
                    employeeId = Convert.ToInt32(drv.Row["employee_id"]);
                }
                // Способ 2: через скрытую колонку
                else if (dataGridView1.Columns.Contains("employee_id") && row.Cells["employee_id"].Value != null)
                {
                    employeeId = Convert.ToInt32(row.Cells["employee_id"].Value);
                }

                if (employeeId == 0)
                {
                    MessageBox.Show("Не удалось определить ID сотрудника", "Ошибка");
                    return;
                }

                // Создаём форму и УСТАНАВЛИВАЕМ EmployeeId ДО ShowDialog
                EmployeeEditForm editForm = new EmployeeEditForm();
                editForm.EmployeeId = employeeId; // ← ключевая строка!

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployees();
                    MessageBox.Show("Данные сотрудника обновлены!", "Успех");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия редактирования: {ex.Message}", "Ошибка");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника для удаления", "Внимание");
                return;
            }

            try
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                int employeeId = 0;

                // Получаем ID сотрудника (как в твоём коде)
                if (dataGridView1.Columns.Contains("employee_id"))
                {
                    int columnIndex = dataGridView1.Columns["employee_id"].Index;
                    if (row.Cells[columnIndex].Value != null)
                    {
                        employeeId = Convert.ToInt32(row.Cells[columnIndex].Value);
                    }
                }

                if (employeeId == 0)
                {
                    MessageBox.Show("Не удалось определить ID сотрудника", "Ошибка");
                    return;
                }

                string lastName = row.Cells["last_name"]?.Value?.ToString() ?? "";
                string firstName = row.Cells["first_name"]?.Value?.ToString() ?? "";
                string fullName = $"{lastName} {firstName}".Trim();

                // ПРОВЕРЯЕМ, ЕСТЬ ЛИ СВЯЗАННЫЕ ДАННЫЕ
                string checkQuery = @"
            SELECT 
                (SELECT COUNT(*) FROM users WHERE employee_id = @employeeId) as user_count,
                (SELECT COUNT(*) FROM passes WHERE employee_id = @employeeId) as pass_count,
                (SELECT COUNT(*) FROM approvers WHERE approver_employee_id = @employeeId) as approver_count";

                var checkParams = new Dictionary<string, object> { { "@employeeId", employeeId } };
                DataTable checkResult = db.ExecuteQuery(checkQuery, checkParams);

                if (checkResult.Rows.Count > 0)
                {
                    int userCount = Convert.ToInt32(checkResult.Rows[0]["user_count"]);
                    int passCount = Convert.ToInt32(checkResult.Rows[0]["pass_count"]);
                    int approverCount = Convert.ToInt32(checkResult.Rows[0]["approver_count"]);
                    int totalReferences = userCount + passCount + approverCount;

                    if (totalReferences > 0)
                    {
                        string message = $"Нельзя удалить сотрудника {fullName}, т.к. существуют связанные записи:\n\n";
                        if (userCount > 0) message += $"• Учетные записи пользователей: {userCount}\n";
                        if (passCount > 0) message += $"• Пропуска: {passCount}\n";
                        if (approverCount > 0) message += $"• Роли согласующих: {approverCount}\n\n";
                        message += "Сначала удалите все связанные записи.";

                        MessageBox.Show(message, "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Подтверждение удаления
                DialogResult result = MessageBox.Show(
                    $"Удалить сотрудника: {fullName} (ID: {employeeId})?\n\n" +
                    $"Это действие нельзя отменить!",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Используем параметризованный запрос
                    string deleteQuery = "DELETE FROM employees WHERE employee_id = @employeeId";
                    var deleteParams = new Dictionary<string, object> { { "@employeeId", employeeId } };
                    int affected = db.ExecuteNonQuery(deleteQuery, deleteParams);

                    if (affected > 0)
                    {
                        MessageBox.Show($"Сотрудник {fullName} удален!", "Успех");
                        LoadEmployees();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить сотрудника.", "Ошибка");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void EmployeesForm_Load(object sender, EventArgs e) { }
    }
}