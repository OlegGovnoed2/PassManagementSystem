using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PassManagementSystem
{
    public partial class EmployeeEditForm : Form
    {
        private Database db = new Database();
        public int EmployeeId { get; set; } = 0;
        private bool IsEditMode => EmployeeId > 0;

        private TextBox txtLastName, txtFirstName, txtMiddleName;
        private ComboBox comboBoxDepartment, comboBoxPosition;
        private DateTimePicker dateTimePickerHireDate;
        private Button btnSave, btnCancel;
        private Label lblTitle;

        public EmployeeEditForm()
        {
            CreateInterface(); // создаём UI
        }

        private void CreateInterface()
        {
            this.Text = IsEditMode ? "✏️ РЕДАКТИРОВАНИЕ СОТРУДНИКА" : "➕ ДОБАВЛЕНИЕ СОТРУДНИКА";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(500, 450);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblTitle = new Label
            {
                Text = this.Text,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            this.Controls.Add(lblTitle);

            int y = 70;
            int labelX = 20;
            int controlX = 150;
            int width = 300;

            AddLabel("Фамилия*:", labelX, y);
            txtLastName = AddTextBox(controlX, y, width);
            y += 45;

            AddLabel("Имя*:", labelX, y);
            txtFirstName = AddTextBox(controlX, y, width);
            y += 45;

            AddLabel("Отчество:", labelX, y);
            txtMiddleName = AddTextBox(controlX, y, width);
            y += 45;

            AddLabel("Подразделение:", labelX, y);
            comboBoxDepartment = AddComboBox(controlX, y, width);
            y += 45;

            AddLabel("Должность:", labelX, y);
            comboBoxPosition = AddComboBox(controlX, y, width);
            y += 45;

            AddLabel("Дата приёма*:", labelX, y);
            dateTimePickerHireDate = new DateTimePicker
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(controlX, y),
                Size = new Size(width, 30),
                Format = DateTimePickerFormat.Short
            };
            this.Controls.Add(dateTimePickerHireDate);

            // Кнопки
            Panel panel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(20, y + 50),
                Size = new Size(440, 60)
            };
            this.Controls.Add(panel);

            btnSave = CreateButton("💾 Сохранить", Color.FromArgb(46, 204, 113), new Point(20, 10));
            btnSave.Click += btnSave_Click;
            panel.Controls.Add(btnSave);

            btnCancel = CreateButton("❌ Отмена", Color.FromArgb(149, 165, 166), new Point(240, 10));
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            panel.Controls.Add(btnCancel);

            // Загружаем данные ПОСЛЕ создания UI
            this.Load += (s, e) => LoadData();
        }

        private void AddLabel(string text, int x, int y)
        {
            this.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 11), Location = new Point(x, y), AutoSize = true });
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            var txt = new TextBox { Font = new Font("Segoe UI", 11), Location = new Point(x, y), Size = new Size(width, 30) };
            this.Controls.Add(txt);
            return txt;
        }

        private ComboBox AddComboBox(int x, int y, int width)
        {
            var cmb = new ComboBox { Font = new Font("Segoe UI", 11), Location = new Point(x, y), Size = new Size(width, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cmb);
            return cmb;
        }

        private Button CreateButton(string text, Color color, Point location)
        {
            return new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 40),
                Location = location,
                Cursor = Cursors.Hand
            };
        }

        private void LoadData()
        {
            try
            {
                // Загрузка справочников
                LoadReferenceData("SELECT department_id, department_name FROM departments ORDER BY department_name", comboBoxDepartment, "department_name", "department_id");
                LoadReferenceData("SELECT position_id, position_name FROM positions ORDER BY position_name", comboBoxPosition, "position_name", "position_id");

                if (IsEditMode)
                {
                    var dt = db.ExecuteQuery("SELECT * FROM employees WHERE employee_id = @employeeId",
                        new Dictionary<string, object> { { "@employeeId", EmployeeId } });

                    if (dt.Rows.Count == 0) { MessageBox.Show("Сотрудник не найден"); this.Close(); return; }

                    var row = dt.Rows[0];
                    txtLastName.Text = row["last_name"]?.ToString() ?? "";
                    txtFirstName.Text = row["first_name"]?.ToString() ?? "";
                    txtMiddleName.Text = row["middle_name"]?.ToString() ?? "";
                    if (row["hire_date"] != DBNull.Value) dateTimePickerHireDate.Value = Convert.ToDateTime(row["hire_date"]);

                    SetComboBoxValue(comboBoxDepartment, row["department_id"]);
                    SetComboBoxValue(comboBoxPosition, row["position_id"]);
                }
                else
                {
                    dateTimePickerHireDate.Value = DateTime.Now;
                    txtLastName.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка");
            }
        }

        private void LoadReferenceData(string query, ComboBox combo, string display, string value)
        {
            var dt = db.ExecuteQuery(query);
            combo.DisplayMember = display;
            combo.ValueMember = value;
            combo.DataSource = dt;
        }

        private void SetComboBoxValue(ComboBox combo, object dbValue)
        {
            if (dbValue == DBNull.Value) return;
            combo.SelectedValue = Convert.ToInt32(dbValue);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Фамилия и имя обязательны!", "Ошибка");
                return;
            }

            try
            {
                var p = new Dictionary<string, object>
                {
                    { "@lastName", txtLastName.Text.Trim() },
                    { "@firstName", txtFirstName.Text.Trim() },
                    { "@middleName", txtMiddleName.Text.Trim() ?? "" },
                    { "@hireDate", dateTimePickerHireDate.Value }
                };

                if (comboBoxDepartment.SelectedValue != null) p.Add("@departmentId", comboBoxDepartment.SelectedValue);
                else p.Add("@departmentId", DBNull.Value);

                if (comboBoxPosition.SelectedValue != null) p.Add("@positionId", comboBoxPosition.SelectedValue);
                else p.Add("@positionId", DBNull.Value);

                string query = IsEditMode
                    ? @"UPDATE employees SET last_name = @lastName, first_name = @firstName, middle_name = @middleName, 
                        department_id = @departmentId, position_id = @positionId, hire_date = @hireDate 
                        WHERE employee_id = @employeeId"
                    : @"INSERT INTO employees (last_name, first_name, middle_name, department_id, position_id, hire_date) 
                        VALUES (@lastName, @firstName, @middleName, @departmentId, @positionId, @hireDate)";

                if (IsEditMode) p.Add("@employeeId", EmployeeId);

                if (db.ExecuteNonQuery(query, p) > 0)
                {
                    MessageBox.Show(IsEditMode ? "Данные обновлены!" : "Сотрудник добавлен!", "Успех");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        private void EmployeeEditForm_Load(object sender, EventArgs e) { }
    }
}