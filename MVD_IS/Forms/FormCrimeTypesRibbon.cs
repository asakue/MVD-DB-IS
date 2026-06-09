using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormCrimeTypesRibbon : Form
    {
        private DataTable _dt;
        private int _pos;
        private TextBox txtName, txtArticle, txtPunishment, txtTerm;
        private Label lblRecord;

        public FormCrimeTypesRibbon()
        {
            Text = "Виды преступлений — ленточная форма";
            Size = new Size(560, 430);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(MakeHeader("Виды преступлений"));

            int y = 58;
            txtName = AddField("Наименование:", ref y);
            txtArticle = AddField("Статья:", ref y);
            txtPunishment = AddField("Наказание:", ref y);
            txtTerm = AddField("Срок (лет):", ref y);

            lblRecord = new Label { Location = new Point(20, y), AutoSize = true, Font = new Font("Arial", 9), ForeColor = Color.FromArgb(60, 80, 120) };
            Controls.Add(lblRecord);
            AddNavButtons(y + 25);
            AddActionButtons(y + 65);
            LoadData();
        }

        private void LoadData() { _dt = DBHelper.GetCrimeTypes(); _pos = 0; ShowRecord(); }

        private void ShowRecord()
        {
            if (_dt.Rows.Count == 0) { lblRecord.Text = "Записей нет"; return; }
            var r = _dt.Rows[_pos];
            txtName.Text = r["Наименование"].ToString();
            txtArticle.Text = r["Статья"].ToString();
            txtPunishment.Text = r["Наказание"].ToString();
            txtTerm.Text = r["Срок"].ToString();
            lblRecord.Text = $"Запись {_pos + 1} из {_dt.Rows.Count}";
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
            var btnAdd = AB("Добавить", 0); btnAdd.Click += (s, e) => { txtName.Text = txtArticle.Text = txtPunishment.Text = txtTerm.Text = ""; _pos = -1; lblRecord.Text = "Новая запись"; };
            var btnSave = AB("Сохранить", 95); btnSave.Click += (s, e) => Save();
            var btnDel = AB("Удалить", 190); btnDel.Click += (s, e) => Delete();
            var btnTable = AB("Таблица", 285); btnTable.Click += (s, e) => new FormCrimeTypesTable().Show();
            var btnRep = AB("Отчёт", 380); btnRep.Click += (s, e) => new FormCrimeTypesReport().Show();
            var btnClose = AB("Закрыть", 475); btnClose.Click += (s, e) => Close();
            foreach (var b in new[] { btnAdd, btnSave, btnDel, btnTable, btnRep, btnClose }) pnl.Controls.Add(b);
            Controls.Add(pnl);
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введите наименование"); return; }
            if (!int.TryParse(txtTerm.Text, out int term)) { MessageBox.Show("Срок должен быть числом"); return; }
            if (_pos == -1)
                DBHelper.Execute("INSERT INTO ВидыПреступлений(Наименование,Статья,Наказание,Срок) VALUES(@n,@a,@p,@t)",
                    P("@n", txtName.Text), P("@a", txtArticle.Text), P("@p", txtPunishment.Text), P("@t", term));
            else
            {
                int id = (int)_dt.Rows[_pos]["КодВидаПреступления"];
                DBHelper.Execute("UPDATE ВидыПреступлений SET Наименование=@n,Статья=@a,Наказание=@p,Срок=@t WHERE КодВидаПреступления=@id",
                    P("@n", txtName.Text), P("@a", txtArticle.Text), P("@p", txtPunishment.Text), P("@t", term), P("@id", id));
            }
            LoadData();
        }

        private void Delete()
        {
            if (_pos < 0 || _dt.Rows.Count == 0) return;
            if (MessageBox.Show("Удалить?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DBHelper.Execute("DELETE FROM ВидыПреступлений WHERE КодВидаПреступления=@id", P("@id", (int)_dt.Rows[_pos]["КодВидаПреступления"]));
            LoadData();
        }

        private TextBox AddField(string lbl, ref int y)
        {
            Controls.Add(new Label { Text = lbl, Location = new Point(20, y + 2), AutoSize = true, Font = new Font("Arial", 9) });
            var tb = new TextBox { Location = new Point(200, y), Size = new Size(320, 23), Font = new Font("Arial", 9) };
            Controls.Add(tb); y += 33; return tb;
        }
        private Label MakeHeader(string t) => new Label { Text = t, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
        private Button Btn(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(45, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(88, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
        private System.Data.SqlClient.SqlParameter P(string n, object v) => new System.Data.SqlClient.SqlParameter(n, v);
    }
}
