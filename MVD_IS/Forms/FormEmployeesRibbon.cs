using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormEmployeesRibbon : Form
    {
        private DataTable _dt;
        private int _pos;
        private TextBox txtFIO, txtAge, txtGender, txtAddress, txtPhone, txtPassport;
        private ComboBox cbPosition, cbRank;
        private Label lblRecord;

        public FormEmployeesRibbon()
        {
            Text = "Сотрудники — ленточная форма";
            Size = new Size(560, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);

            var lblHeader = MakeHeader("Сотрудники");
            Controls.Add(lblHeader);

            int y = 58;
            txtFIO = AddField("ФИО:", ref y);
            txtAge = AddField("Возраст:", ref y);
            txtGender = AddField("Пол:", ref y);
            txtAddress = AddField("Адрес:", ref y);
            txtPhone = AddField("Телефон:", ref y);
            txtPassport = AddField("Паспортные данные:", ref y);

            var lblPos = new Label { Text = "Должность:", Location = new Point(20, y), AutoSize = true, Font = new Font("Arial", 9) };
            cbPosition = new ComboBox { Location = new Point(190, y - 2), Size = new Size(330, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            y += 35;
            var lblRank = new Label { Text = "Звание:", Location = new Point(20, y), AutoSize = true, Font = new Font("Arial", 9) };
            cbRank = new ComboBox { Location = new Point(190, y - 2), Size = new Size(330, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            y += 40;

            Controls.Add(lblPos); Controls.Add(cbPosition);
            Controls.Add(lblRank); Controls.Add(cbRank);

            lblRecord = new Label { Location = new Point(20, y), AutoSize = true, Font = new Font("Arial", 9), ForeColor = Color.FromArgb(60, 80, 120) };
            Controls.Add(lblRecord);

            var pnlNav = MakeNavPanel(y + 25);
            Controls.Add(pnlNav);

            var pnlActions = MakeActionsPanel(y + 70);
            Controls.Add(pnlActions);

            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            var pos = DBHelper.GetPositions();
            cbPosition.DisplayMember = "НаименованиеДолжности";
            cbPosition.ValueMember = "КодДолжности";
            cbPosition.DataSource = pos;

            var rank = DBHelper.GetRanks();
            cbRank.DisplayMember = "Наименование";
            cbRank.ValueMember = "КодЗвания";
            cbRank.DataSource = rank;
        }

        private void LoadData()
        {
            _dt = DBHelper.GetEmployees();
            _pos = 0;
            ShowRecord();
        }

        private void ShowRecord()
        {
            if (_dt.Rows.Count == 0)
            {
                txtFIO.Text = txtAge.Text = txtGender.Text = txtAddress.Text = txtPhone.Text = txtPassport.Text = "";
                lblRecord.Text = "Записей нет";
                return;
            }
            var row = _dt.Rows[_pos];
            txtFIO.Text = row["ФИО"].ToString();
            txtAge.Text = row["Возраст"].ToString();
            txtGender.Text = row["Пол"].ToString();
            txtAddress.Text = row["Адрес"].ToString();
            txtPhone.Text = row["Телефон"].ToString();
            txtPassport.Text = row["ПаспортныеДанные"].ToString();
            cbPosition.SelectedValue = row["КодДолжности"];
            cbRank.SelectedValue = row["КодЗвания"];
            lblRecord.Text = $"Запись {_pos + 1} из {_dt.Rows.Count}";
        }

        private Panel MakeNavPanel(int y)
        {
            var pnl = new Panel { Location = new Point(20, y), Size = new Size(510, 38) };
            Button[] btns = {
                NavBtn("|<", 0), NavBtn("<", 50), NavBtn(">", 100), NavBtn(">|", 150)
            };
            btns[0].Click += (s, e) => { _pos = 0; ShowRecord(); };
            btns[1].Click += (s, e) => { if (_pos > 0) { _pos--; ShowRecord(); } };
            btns[2].Click += (s, e) => { if (_pos < _dt.Rows.Count - 1) { _pos++; ShowRecord(); } };
            btns[3].Click += (s, e) => { _pos = _dt.Rows.Count - 1; ShowRecord(); };
            foreach (var b in btns) pnl.Controls.Add(b);
            return pnl;
        }

        private Panel MakeActionsPanel(int y)
        {
            var pnl = new Panel { Location = new Point(20, y), Size = new Size(510, 38) };
            var btnAdd = ActionBtn("Добавить", 0);
            var btnSave = ActionBtn("Сохранить", 95);
            var btnDel = ActionBtn("Удалить", 190);
            var btnTable = ActionBtn("Таблица", 285);
            var btnReport = ActionBtn("Отчёт", 380);
            var btnClose = ActionBtn("Закрыть", 475);

            btnAdd.Click += (s, e) => {
                txtFIO.Text = ""; txtAge.Text = ""; txtGender.Text = "М";
                txtAddress.Text = ""; txtPhone.Text = ""; txtPassport.Text = "";
                _pos = -1; lblRecord.Text = "Новая запись";
            };
            btnSave.Click += (s, e) => SaveRecord();
            btnDel.Click += (s, e) => DeleteRecord();
            btnTable.Click += (s, e) => new FormEmployeesTable().Show();
            btnReport.Click += (s, e) => new FormEmployeesReport().Show();
            btnClose.Click += (s, e) => Close();

            pnl.Controls.Add(btnAdd); pnl.Controls.Add(btnSave); pnl.Controls.Add(btnDel);
            pnl.Controls.Add(btnTable); pnl.Controls.Add(btnReport); pnl.Controls.Add(btnClose);
            return pnl;
        }

        private void SaveRecord()
        {
            if (string.IsNullOrWhiteSpace(txtFIO.Text)) { MessageBox.Show("Введите ФИО"); return; }
            if (!int.TryParse(txtAge.Text, out int age)) { MessageBox.Show("Возраст должен быть числом"); return; }
            int posId = (int)cbPosition.SelectedValue;
            int rankId = (int)cbRank.SelectedValue;

            if (_pos == -1)
            {
                DBHelper.Execute("INSERT INTO Сотрудники (ФИО,Возраст,Пол,Адрес,Телефон,ПаспортныеДанные,КодДолжности,КодЗвания) VALUES (@f,@a,@g,@ad,@ph,@pp,@pos,@rk)",
                    new System.Data.SqlClient.SqlParameter("@f", txtFIO.Text),
                    new System.Data.SqlClient.SqlParameter("@a", age),
                    new System.Data.SqlClient.SqlParameter("@g", txtGender.Text),
                    new System.Data.SqlClient.SqlParameter("@ad", txtAddress.Text),
                    new System.Data.SqlClient.SqlParameter("@ph", txtPhone.Text),
                    new System.Data.SqlClient.SqlParameter("@pp", txtPassport.Text),
                    new System.Data.SqlClient.SqlParameter("@pos", posId),
                    new System.Data.SqlClient.SqlParameter("@rk", rankId));
            }
            else
            {
                int id = (int)_dt.Rows[_pos]["КодСотрудника"];
                DBHelper.Execute("UPDATE Сотрудники SET ФИО=@f,Возраст=@a,Пол=@g,Адрес=@ad,Телефон=@ph,ПаспортныеДанные=@pp,КодДолжности=@pos,КодЗвания=@rk WHERE КодСотрудника=@id",
                    new System.Data.SqlClient.SqlParameter("@f", txtFIO.Text),
                    new System.Data.SqlClient.SqlParameter("@a", age),
                    new System.Data.SqlClient.SqlParameter("@g", txtGender.Text),
                    new System.Data.SqlClient.SqlParameter("@ad", txtAddress.Text),
                    new System.Data.SqlClient.SqlParameter("@ph", txtPhone.Text),
                    new System.Data.SqlClient.SqlParameter("@pp", txtPassport.Text),
                    new System.Data.SqlClient.SqlParameter("@pos", posId),
                    new System.Data.SqlClient.SqlParameter("@rk", rankId),
                    new System.Data.SqlClient.SqlParameter("@id", id));
            }
            LoadData();
        }

        private void DeleteRecord()
        {
            if (_pos < 0 || _dt.Rows.Count == 0) return;
            if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int id = (int)_dt.Rows[_pos]["КодСотрудника"];
            DBHelper.Execute("DELETE FROM Сотрудники WHERE КодСотрудника=@id", new System.Data.SqlClient.SqlParameter("@id", id));
            LoadData();
        }

        private TextBox AddField(string label, ref int y)
        {
            Controls.Add(new Label { Text = label, Location = new Point(20, y + 2), AutoSize = true, Font = new Font("Arial", 9) });
            var tb = new TextBox { Location = new Point(190, y), Size = new Size(330, 23), Font = new Font("Arial", 9) };
            Controls.Add(tb);
            y += 33;
            return tb;
        }

        private Label MakeHeader(string title)
        {
            return new Label
            {
                Text = title,
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 40, 100),
                Dock = DockStyle.Top,
                Height = 45,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private Button NavBtn(string text, int x) => new Button
        {
            Text = text, Location = new Point(x, 0), Size = new Size(45, 30),
            BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 9, FontStyle.Bold)
        };

        private Button ActionBtn(string text, int x) => new Button
        {
            Text = text, Location = new Point(x, 0), Size = new Size(88, 30),
            BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8)
        };
    }
}
