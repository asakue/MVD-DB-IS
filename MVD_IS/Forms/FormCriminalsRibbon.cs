using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormCriminalsRibbon : Form
    {
        private DataTable _dt;
        private int _pos;
        private TextBox txtFIO, txtBirth, txtGender, txtAddress;
        private ComboBox cbCrimeType, cbVictim, cbEmployee, cbStatus;
        private Label lblRecord;

        public FormCriminalsRibbon()
        {
            Text = "Преступники — ленточная форма";
            Size = new Size(620, 590);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(MakeHeader("Преступники"));

            int y = 58;
            txtFIO = AddField("ФИО:", ref y);
            txtBirth = AddField("Дата рождения (ГГГГ-ММ-ДД):", ref y);
            txtGender = AddField("Пол:", ref y);
            txtAddress = AddField("Адрес:", ref y);

            AddLabel("Вид преступления:", 20, y + 2);
            cbCrimeType = AddCombo(230, y); y += 33;
            AddLabel("Пострадавший:", 20, y + 2);
            cbVictim = AddCombo(230, y); y += 33;
            AddLabel("Состояние:", 20, y + 2);
            cbStatus = new ComboBox { Location = new Point(230, y), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 9) };
            cbStatus.Items.AddRange(new object[] { "Задержан", "Под следствием", "Осуждён", "Оправдан", "В розыске" });
            Controls.Add(cbStatus); y += 33;
            AddLabel("Ответственный сотрудник:", 20, y + 2);
            cbEmployee = AddCombo(230, y); y += 40;

            lblRecord = new Label { Location = new Point(20, y), AutoSize = true, Font = new Font("Arial", 9), ForeColor = Color.FromArgb(60, 80, 120) };
            Controls.Add(lblRecord);
            AddNavButtons(y + 25);
            AddActionButtons(y + 65);

            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            var ct = DBHelper.GetCrimeTypes();
            cbCrimeType.DisplayMember = "Наименование"; cbCrimeType.ValueMember = "КодВидаПреступления"; cbCrimeType.DataSource = ct;

            var v = DBHelper.GetVictims();
            cbVictim.DisplayMember = "ФИО"; cbVictim.ValueMember = "КодПострадавшего"; cbVictim.DataSource = v;

            var e = DBHelper.GetEmployees();
            cbEmployee.DisplayMember = "ФИО"; cbEmployee.ValueMember = "КодСотрудника"; cbEmployee.DataSource = e;
        }

        private void LoadData() { _dt = DBHelper.GetCriminals(); _pos = 0; ShowRecord(); }

        private void ShowRecord()
        {
            if (_dt.Rows.Count == 0) { lblRecord.Text = "Записей нет"; return; }
            var r = _dt.Rows[_pos];
            txtFIO.Text = r["ФИО"].ToString();
            txtBirth.Text = r["ДатаРождения"] is DateTime dt ? dt.ToString("yyyy-MM-dd") : r["ДатаРождения"].ToString();
            txtGender.Text = r["Пол"].ToString();
            txtAddress.Text = r["Адрес"].ToString();
            cbCrimeType.SelectedValue = r["КодВидаПреступления"];
            cbVictim.SelectedValue = r["КодПострадавшего"];
            cbStatus.SelectedItem = r["Состояние"].ToString();
            cbEmployee.SelectedValue = r["КодСотрудника"];
            lblRecord.Text = $"Дело №{r["НомерДела"]}  |  Запись {_pos + 1} из {_dt.Rows.Count}";
        }

        private void AddNavButtons(int y)
        {
            var pnl = new Panel { Location = new Point(20, y), Size = new Size(300, 36) };
            var b1 = Btn("|<", 0); b1.Click += (s, e) => { _pos = 0; ShowRecord(); };
            var b2 = Btn("<", 50); b2.Click += (s, e) => { if (_pos > 0) { _pos--; ShowRecord(); } };
            var b3 = Btn(">", 100); b3.Click += (s, e) => { if (_pos < _dt.Rows.Count - 1) { _pos++; ShowRecord(); } };
            var b4 = Btn(">|", 150); b4.Click += (s, e) => { _pos = _dt.Rows.Count - 1; ShowRecord(); };
            foreach (var b in new[] { b1, b2, b3, b4 }) pnl.Controls.Add(b);
            Controls.Add(pnl);
        }

        private void AddActionButtons(int y)
        {
            var pnl = new Panel { Location = new Point(20, y), Size = new Size(510, 36) };
            var btnAdd = AB("Добавить", 0); btnAdd.Click += (s, e) => { txtFIO.Text = txtBirth.Text = txtGender.Text = txtAddress.Text = ""; _pos = -1; lblRecord.Text = "Новая запись"; };
            var btnSave = AB("Сохранить", 95); btnSave.Click += (s, e) => Save();
            var btnDel = AB("Удалить", 190); btnDel.Click += (s, e) => Delete();
            var btnTable = AB("Таблица", 285); btnTable.Click += (s, e) => new FormCriminalsTable().Show();
            var btnRep = AB("Отчёт", 380); btnRep.Click += (s, e) => new FormCriminalsReport().Show();
            var btnClose = AB("Закрыть", 475); btnClose.Click += (s, e) => Close();
            foreach (var b in new[] { btnAdd, btnSave, btnDel, btnTable, btnRep, btnClose }) pnl.Controls.Add(b);
            Controls.Add(pnl);
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(txtFIO.Text)) { MessageBox.Show("Введите ФИО"); return; }
            int ctId = (int)cbCrimeType.SelectedValue;
            int vId = (int)cbVictim.SelectedValue;
            int eId = (int)cbEmployee.SelectedValue;
            string st = cbStatus.SelectedItem?.ToString() ?? "Задержан";
            if (_pos == -1)
                DBHelper.Execute("INSERT INTO Преступники(ФИО,ДатаРождения,Пол,Адрес,КодВидаПреступления,КодПострадавшего,Состояние,КодСотрудника) VALUES(@f,@b,@g,@a,@ct,@v,@st,@e)",
                    P("@f", txtFIO.Text), P("@b", txtBirth.Text), P("@g", txtGender.Text), P("@a", txtAddress.Text), P("@ct", ctId), P("@v", vId), P("@st", st), P("@e", eId));
            else
            {
                int id = (int)_dt.Rows[_pos]["НомерДела"];
                DBHelper.Execute("UPDATE Преступники SET ФИО=@f,ДатаРождения=@b,Пол=@g,Адрес=@a,КодВидаПреступления=@ct,КодПострадавшего=@v,Состояние=@st,КодСотрудника=@e WHERE НомерДела=@id",
                    P("@f", txtFIO.Text), P("@b", txtBirth.Text), P("@g", txtGender.Text), P("@a", txtAddress.Text), P("@ct", ctId), P("@v", vId), P("@st", st), P("@e", eId), P("@id", id));
            }
            LoadData();
        }

        private void Delete()
        {
            if (_pos < 0 || _dt.Rows.Count == 0) return;
            if (MessageBox.Show("Удалить?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DBHelper.Execute("DELETE FROM Преступники WHERE НомерДела=@id", P("@id", (int)_dt.Rows[_pos]["НомерДела"]));
            LoadData();
        }

        private TextBox AddField(string lbl, ref int y)
        {
            Controls.Add(new Label { Text = lbl, Location = new Point(20, y + 2), AutoSize = true, Font = new Font("Arial", 9) });
            var tb = new TextBox { Location = new Point(230, y), Size = new Size(340, 23), Font = new Font("Arial", 9) };
            Controls.Add(tb); y += 33; return tb;
        }
        private ComboBox AddCombo(int x, int y) { var cb = new ComboBox { Location = new Point(x, y), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 9) }; Controls.Add(cb); return cb; }
        private void AddLabel(string t, int x, int y) => Controls.Add(new Label { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9) });
        private Label MakeHeader(string t) => new Label { Text = t, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
        private Button Btn(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(45, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(88, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
        private System.Data.SqlClient.SqlParameter P(string n, object v) => new System.Data.SqlClient.SqlParameter(n, v);
    }
}
