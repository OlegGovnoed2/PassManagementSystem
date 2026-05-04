using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PassManagementSystem
{
    public partial class PassEditForm : Form
    {
        private Database db = new Database();
        public int PassId { get; set; } = 0;
        private bool IsEditMode => PassId > 0;

        private ComboBox cmbEmployee, cmbPassType, cmbStatus;
        private DateTimePicker dtpStart, dtpEnd;
        private TextBox txtReason;
        private Button btnSave, btnCancel;
        private Label lblTitle;

        public PassEditForm()
        {
            CreateBeautifulInterface();
            this.Load += PassEditForm_Load;
        }

        private void CreateBeautifulInterface()
        {
            this.Text = IsEditMode ? "✏️ РЕДАКТИРОВАНИЕ ПРОПУСКА" : "➕ ДОБАВЛЕНИЕ ПРОПУСКА";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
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

            AddLabel("Сотрудник*:", labelX, y);
            cmbEmployee = AddComboBox(controlX, y, width);
            y += 45;

            AddLabel("Тип пропуска*:", labelX, y);
            cmbPassType = AddComboBox(controlX, y, width);
            y += 45;

            AddLabel("Статус*:", labelX, y);
            cmbStatus = AddComboBox(controlX, y, width);
            y += 45;

            AddLabel("Дата начала*:", labelX, y);
            dtpStart = AddDatePicker(controlX, y, width);
            y += 45;

            AddLabel("Дата окончания*:", labelX, y);
            dtpEnd = AddDatePicker(controlX, y, width);
            y += 45;

            AddLabel("Причина*:", labelX, y);
            txtReason = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(controlX, y),
                Size = new Size(width, 80),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            this.Controls.Add(txtReason);

            Panel panel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(20, y + 60),
                Size = new Size(440, 60)
            };
            this.Controls.Add(panel);

            btnSave = CreateButton("💾 Сохранить", Color.FromArgb(46, 204, 113), new Point(20, 10));
            btnSave.Click += btnSave_Click;
            panel.Controls.Add(btnSave);

            btnCancel = CreateButton("❌ Отмена", Color.FromArgb(149, 165, 166), new Point(240, 10));
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            panel.Controls.Add(btnCancel);

            this.Resize += (s, e) =>
            {
                dtpStart.Size = new Size(width, 30);
                dtpEnd.Size = new Size(width, 30);
                txtReason.Size = new Size(width, 80);
                panel.Location = new Point(20, this.ClientSize.Height - 80);
                panel.Size = new Size(this.ClientSize.Width - 40, 60);
            };
        }

        private void AddLabel(string text, int x, int y)
        {
            this.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11),
                Location = new Point(x, y),
                AutoSize = true
            });
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            var txt = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(x, y),
                Size = new Size(width, 30)
            };
            this.Controls.Add(txt);
            return txt;
        }

        private ComboBox AddComboBox(int x, int y, int width)
        {
            var cmb = new ComboBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(x, y),
                Size = new Size(width, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(cmb);
            return cmb;
        }

        private DateTimePicker AddDatePicker(int x, int y, int width)
        {
            var dtp = new DateTimePicker
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(x, y),
                Size = new Size(width, 30),
                Format = DateTimePickerFormat.Short
            };
            this.Controls.Add(dtp);
            return dtp;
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

        private void PassEditForm_Load(object sender, EventArgs e)
        {
            this.Text = IsEditMode ? "✏️ РЕДАКТИРОВАНИЕ ПРОПУСКА" : "➕ ДОБАВЛЕНИЕ ПРОПУСКА";
            lblTitle.Text = this.Text;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем справочники
                LoadEmployees();
                LoadPassTypes();
                LoadPassStatuses();

                if (IsEditMode)
                {
                    var dt = db.ExecuteQuery("SELECT * FROM passes WHERE pass_id = @passId",
                        new Dictionary<string, object> { { "@passId", PassId } });

                    if (dt.Rows.Count == 0) { MessageBox.Show("Пропуск не найден"); this.Close(); return; }

                    var row = dt.Rows[0];
                    txtReason.Text = row["reason"]?.ToString() ?? "";
                    if (row["start_date"] != DBNull.Value) dtpStart.Value = Convert.ToDateTime(row["start_date"]);
                    if (row["end_date"] != DBNull.Value) dtpEnd.Value = Convert.ToDateTime(row["end_date"]);
                    SetComboBoxValue(cmbEmployee, row["employee_id"]);
                    SetComboBoxValue(cmbPassType, row["type_id"]);
                    SetComboBoxValue(cmbStatus, row["status_id"]);
                }
                else
                {
                    dtpStart.Value = DateTime.Now;
                    dtpEnd.Value = DateTime.Now.AddDays(30); // По умолчанию 30 дней
                    txtReason.Text = "Первичная выдача"; // Причина по умолчанию
                    txtReason.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка");
            }
        }

        private void LoadEmployees()
        {
            var dt = db.ExecuteQuery("SELECT employee_id, last_name || ' ' || first_name AS full_name FROM employees ORDER BY full_name");
            cmbEmployee.DisplayMember = "full_name";
            cmbEmployee.ValueMember = "employee_id";
            cmbEmployee.DataSource = dt;
        }

        private void LoadPassTypes()
        {
            var dt = db.ExecuteQuery("SELECT type_id, type_name FROM pass_types ORDER BY type_name");
            cmbPassType.DisplayMember = "type_name";
            cmbPassType.ValueMember = "type_id";
            cmbPassType.DataSource = dt;
        }

        private void LoadPassStatuses()
        {
            var dt = db.ExecuteQuery("SELECT status_id, status_name FROM pass_statuses ORDER BY status_name");
            cmbStatus.DisplayMember = "status_name";
            cmbStatus.ValueMember = "status_id";
            cmbStatus.DataSource = dt;
        }

        private void SetComboBoxValue(ComboBox combo, object dbValue)
        {
            if (dbValue == DBNull.Value) return;
            combo.SelectedValue = Convert.ToInt32(dbValue);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                MessageBox.Show("Причина обязательна!", "Ошибка");
                return;
            }

            try
            {
                var p = new Dictionary<string, object>
                {
                    { "@employeeId", cmbEmployee.SelectedValue },
                    { "@typeId", cmbPassType.SelectedValue },
                    { "@statusId", cmbStatus.SelectedValue },
                    { "@startDate", dtpStart.Value },
                    { "@endDate", dtpEnd.Value },
                    { "@reason", txtReason.Text.Trim() }
                };

                string query = IsEditMode
                    ? @"UPDATE passes SET 
                        employee_id = @employeeId, 
                        type_id = @typeId, 
                        status_id = @statusId, 
                        start_date = @startDate, 
                        end_date = @endDate, 
                        reason = @reason 
                        WHERE pass_id = @passId"
                    : @"INSERT INTO passes (employee_id, type_id, status_id, start_date, end_date, reason) 
                        VALUES (@employeeId, @typeId, @statusId, @startDate, @endDate, @reason)";

                if (IsEditMode) p.Add("@passId", PassId);

                if (db.ExecuteNonQuery(query, p) > 0)
                {
                    MessageBox.Show(IsEditMode ? "Данные обновлены!" : "Пропуск добавлен!", "Успех");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }
    }
}