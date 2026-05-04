using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PassManagementSystem
{
    public partial class PassesForm : Form
    {
        private Database db = new Database();
        private DataGridView dataGridView1;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnClose;
        private Label lblTitle;

        public PassesForm()
        {
            if (SimpleLoginForm.CurrentUserRole == "security")
            {
                MessageBox.Show("Охрана не может управлять пропусками", "Доступ запрещён");
                this.Close();
                return;
            }
            InitializeForm();
            LoadPasses();
        }

        private void InitializeForm()
        {
            this.Text = "🎫 Управление пропусками";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 600);

            lblTitle = new Label
            {
                Text = "🎫 УПРАВЛЕНИЕ ПРОПУСКАМИ",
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

            btnAdd = CreateButton("➕ Добавить", Color.FromArgb(46, 204, 113), 0);
            btnAdd.Click += BtnAdd_Click;
            panel.Controls.Add(btnAdd);

            btnEdit = CreateButton("✏️ Редактировать", Color.FromArgb(52, 152, 219), 190);
            btnEdit.Click += BtnEdit_Click;
            panel.Controls.Add(btnEdit);

            btnDelete = CreateButton("🗑️ Удалить", Color.FromArgb(231, 76, 60), 380);
            btnDelete.Click += BtnDelete_Click;
            panel.Controls.Add(btnDelete);

            btnRefresh = CreateButton("🔄 Обновить", Color.FromArgb(155, 89, 182), 570);
            btnRefresh.Click += (s, e) => LoadPasses();
            panel.Controls.Add(btnRefresh);

            btnClose = CreateButton("🚪 Закрыть", Color.FromArgb(149, 165, 166), 760);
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

        private void LoadPasses()
        {
            try
            {
                // 🔥 Минимальный запрос — только существующие колонки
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
                    ORDER BY p.start_date DESC";

                DataTable dt = db.ExecuteQuery(query);
                dataGridView1.DataSource = dt;

                // Настройка колонок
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
                MessageBox.Show($"Ошибка загрузки пропусков:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            PassEditForm form = new PassEditForm { PassId = 0 };
            if (form.ShowDialog() == DialogResult.OK)
                LoadPasses();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пропуск для редактирования", "Внимание");
                return;
            }

            try
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                int passId = 0;

                // Получаем pass_id из скрытой колонки
                if (dataGridView1.Columns.Contains("pass_id") && row.Cells["pass_id"].Value != null)
                    passId = Convert.ToInt32(row.Cells["pass_id"].Value);
                else if (row.DataBoundItem is DataRowView drv)
                    passId = Convert.ToInt32(drv["pass_id"]);

                if (passId <= 0)
                {
                    MessageBox.Show("Не удалось определить ID пропуска", "Ошибка");
                    return;
                }

                PassEditForm form = new PassEditForm { PassId = passId };
                if (form.ShowDialog() == DialogResult.OK)
                    LoadPasses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка редактирования:\n{ex.Message}", "Ошибка");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пропуск для удаления", "Внимание");
                return;
            }

            try
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                int passId = GetPassIdFromRow(row);
                if (passId == 0) throw new Exception("Не удалось определить ID");

                // Получаем ФИО сотрудника через индекс (если знаешь порядок)
                string employee = "";
                if (row.Cells.Count > 1 && row.Cells[1].Value != null)
                    employee = row.Cells[1].Value.ToString();
                else
                    employee = "неизвестен";

                // Альтернатива: через DataBoundItem
                if (employee == "неизвестен" && row.DataBoundItem is DataRowView drv)
                {
                    var dt = drv.Row.Table;
                    if (dt.Columns.Contains("employee_name"))
                        employee = drv["employee_name"].ToString();
                    else if (dt.Columns.Contains("full_name"))
                        employee = drv["full_name"].ToString();
                }

                string type = "";
                if (row.Cells.Count > 2 && row.Cells[2].Value != null)
                    type = row.Cells[2].Value.ToString();

                if (MessageBox.Show($"Удалить пропуск у {employee} ({type})?", "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    string query = "DELETE FROM passes WHERE pass_id = @passId";
                    var p = new Dictionary<string, object> { { "@passId", passId } };
                    if (db.ExecuteNonQuery(query, p) > 0)
                    {
                        MessageBox.Show("Пропуск удалён", "Успех");
                        LoadPasses();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка");
            }
        }
        private int GetPassIdFromRow(DataGridViewRow row)
        {
            // Способ 1: через DataBoundItem (самый надёжный)
            if (row.DataBoundItem is DataRowView drv && drv.Row.Table.Columns.Contains("pass_id"))
                return Convert.ToInt32(drv.Row["pass_id"]);

            // Способ 2: через скрытую колонку
            if (dataGridView1.Columns.Contains("pass_id") && row.Cells["pass_id"].Value != null)
                return Convert.ToInt32(row.Cells["pass_id"].Value);

            // Способ 3: через первый элемент
            for (int i = 0; i < row.Cells.Count; i++)
            {
                if (row.Cells[i].Value != null)
                {
                    try
                    {
                        return Convert.ToInt32(row.Cells[i].Value);
                    }
                    catch { }
                }
            }

            return 0;
        }
    }
}