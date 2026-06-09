using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormHRDept : Form
    {
        private DataGridView dgv;
        private ComboBox cbPosition, cbRank;
        private Label lblCount;

        public FormHRDept()
        {
            Text = "Запрос: Отдел кадров";
            Size = new Size(1200, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(Header("Запрос — Отдел кадров (Сотрудники + Должности + Звания)"));

            var pnlTop = new Panel { Location = new Point(10, 55), Size = new Size(1165, 45) };
            pnlTop.Controls.Add(L("Фильтр по должности:", 5, 12));
            cbPosition = new ComboBox { Location = new Point(175, 9), Size = new Size(220, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlTop.Controls.Add(cbPosition);

            pnlTop.Controls.Add(L("Фильтр по званию:", 415, 12));
            cbRank = new ComboBox { Location = new Point(565, 9), Size = new Size(200, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlTop.Controls.Add(cbRank);

            var btnApply = B("Применить", 785, 8); btnApply.Click += (s, e) => LoadData();
            var btnReset = B("Сбросить", 878, 8); btnReset.Click += (s, e) => { cbPosition.SelectedIndex = 0; cbRank.SelectedIndex = 0; LoadData(); };
            pnlTop.Controls.Add(btnApply); pnlTop.Controls.Add(btnReset);
            Controls.Add(pnlTop);

            dgv = MakeDgv();
            dgv.Location = new Point(10, 105);
            dgv.Size = new Size(1165, 430);
            Controls.Add(dgv);

            lblCount = new Label { Location = new Point(10, 540), AutoSize = true, Font = new Font("Arial", 9) };
            Controls.Add(lblCount);

            var pnlBtn = new Panel { Location = new Point(10, 560), Size = new Size(1165, 36) };
            var btnHist = AB("Гистограмма", 0); btnHist.Click += (s, e) => new FormHistogram().Show();
            var btnRep = AB("Отчёт", 120); btnRep.Click += (s, e) => new FormHRDeptReport().Show();
            var btnClose = AB("Закрыть", 215); btnClose.Click += (s, e) => Close();
            foreach (var b in new[] { btnHist, btnRep, btnClose }) pnlBtn.Controls.Add(b);
            Controls.Add(pnlBtn);

            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            var pos = new System.Data.DataTable();
            pos.Columns.Add("КодДолжности", typeof(int));
            pos.Columns.Add("НаименованиеДолжности");
            pos.Rows.Add(0, "— Все должности —");
            foreach (System.Data.DataRow r in DBHelper.GetPositions().Rows)
                pos.Rows.Add(r["КодДолжности"], r["НаименованиеДолжности"]);
            cbPosition.DisplayMember = "НаименованиеДолжности"; cbPosition.ValueMember = "КодДолжности"; cbPosition.DataSource = pos;

            var rank = new System.Data.DataTable();
            rank.Columns.Add("КодЗвания", typeof(int));
            rank.Columns.Add("Наименование");
            rank.Rows.Add(0, "— Все звания —");
            foreach (System.Data.DataRow r in DBHelper.GetRanks().Rows)
                rank.Rows.Add(r["КодЗвания"], r["Наименование"]);
            cbRank.DisplayMember = "Наименование"; cbRank.ValueMember = "КодЗвания"; cbRank.DataSource = rank;
        }

        private void LoadData()
        {
            int? posId = (int)cbPosition.SelectedValue > 0 ? (int?)((int)cbPosition.SelectedValue) : null;
            int? rankId = (int)cbRank.SelectedValue > 0 ? (int?)((int)cbRank.SelectedValue) : null;
            var dt = DBHelper.GetHRDepartment(posId, rankId);
            dgv.DataSource = dt;
            lblCount.Text = $"Всего записей: {dt.Rows.Count}";
        }

        private static DataGridView MakeDgv() { var g = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, Font = new Font("Arial", 9) }; g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 40, 100); g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold); g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 245); g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 140, 200); return g; }
        private Label L(string t, int x, int y) => new Label { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9) };
        private Button B(string t, int x, int y) => new Button { Text = t, Location = new Point(x, y), Size = new Size(85, 26), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(108, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
        private Label Header(string t) => new Label { Text = t, Font = new Font("Arial", 12, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
    }
}
