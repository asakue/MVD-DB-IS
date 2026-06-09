using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormPositionsTable : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;
        private Label lblCount;

        public FormPositionsTable()
        {
            Text = "Должности — табличная форма";
            Size = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(Header("Должности"));

            var pnlTop = new Panel { Location = new Point(10, 55), Size = new Size(870, 40) };
            pnlTop.Controls.Add(L("Поиск:", 5, 10));
            txtSearch = new TextBox { Location = new Point(65, 7), Size = new Size(200, 23) };
            var btnSearch = B("Найти", 272, 5); btnSearch.Click += (s, e) => DoSearch();
            var btnReset = B("Сбросить", 365, 5); btnReset.Click += (s, e) => { txtSearch.Clear(); LoadData(); };
            pnlTop.Controls.Add(txtSearch); pnlTop.Controls.Add(btnSearch); pnlTop.Controls.Add(btnReset);
            Controls.Add(pnlTop);

            dgv = MakeDgv();
            dgv.Location = new Point(10, 100);
            dgv.Size = new Size(870, 380);
            Controls.Add(dgv);

            lblCount = new Label { Location = new Point(10, 485), AutoSize = true, Font = new Font("Arial", 9), ForeColor = Color.FromArgb(60, 80, 120) };
            Controls.Add(lblCount);

            var pnlBtn = new Panel { Location = new Point(10, 505), Size = new Size(870, 36) };
            var btnAdd = AB("Добавить", 0); btnAdd.Click += (s, e) => new FormPositionsRibbon().Show();
            var btnDel = AB("Удалить", 95); btnDel.Click += (s, e) => DeleteSelected();
            var btnRep = AB("Отчёт", 190); btnRep.Click += (s, e) => new FormPositionsReport().Show();
            var btnClose = AB("Закрыть", 285); btnClose.Click += (s, e) => Close();
            foreach (var b in new[] { btnAdd, btnDel, btnRep, btnClose }) pnlBtn.Controls.Add(b);
            Controls.Add(pnlBtn);
            LoadData();
        }

        private void LoadData()
        {
            var dt = DBHelper.GetPositions();
            dgv.DataSource = dt;
            lblCount.Text = $"Всего записей: {dt.Rows.Count}";
        }

        private void DoSearch()
        {
            var q = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(q)) { LoadData(); return; }
            var dt = DBHelper.Query($"SELECT * FROM Должности WHERE НаименованиеДолжности LIKE N'%{q}%' ORDER BY КодДолжности");
            dgv.DataSource = dt;
            lblCount.Text = $"Найдено: {dt.Rows.Count}";
        }

        private void DeleteSelected()
        {
            if (dgv.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Удалить?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["КодДолжности"].Value);
            DBHelper.Execute("DELETE FROM Должности WHERE КодДолжности=@id", new System.Data.SqlClient.SqlParameter("@id", id));
            LoadData();
        }

        private static DataGridView MakeDgv()
        {
            var g = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, Font = new Font("Arial", 9) };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 40, 100);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 245);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 140, 200);
            return g;
        }
        private Label L(string t, int x, int y) => new Label { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9) };
        private Button B(string t, int x, int y) => new Button { Text = t, Location = new Point(x, y), Size = new Size(85, 26), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(88, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
        private Label Header(string t) => new Label { Text = t, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
    }
}
