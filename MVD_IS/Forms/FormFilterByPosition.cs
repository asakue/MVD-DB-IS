using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormFilterByPosition : Form
    {
        private DataGridView dgv;
        private ComboBox cbPosition;
        private Label lblCount;

        public FormFilterByPosition()
        {
            Text = "Фильтр по должности — Отдел кадров";
            Size = new Size(1200, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(Header("Фильтр: Сотрудники по должности"));

            var pnlTop = new Panel { Location = new Point(10, 55), Size = new Size(1165, 45) };
            pnlTop.Controls.Add(L("Выберите должность:", 5, 12));
            cbPosition = new ComboBox { Location = new Point(175, 9), Size = new Size(280, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            var btnApply = B("Применить", 465, 8); btnApply.Click += (s, e) => LoadData();
            var btnAll = B("Показать все", 558, 8); btnAll.Click += (s, e) => { cbPosition.SelectedIndex = 0; LoadData(); };
            pnlTop.Controls.Add(cbPosition); pnlTop.Controls.Add(btnApply); pnlTop.Controls.Add(btnAll);
            Controls.Add(pnlTop);

            dgv = MakeDgv();
            dgv.Location = new Point(10, 105); dgv.Size = new Size(1165, 420);
            Controls.Add(dgv);

            lblCount = new Label { Location = new Point(10, 530), AutoSize = true, Font = new Font("Arial", 9) };
            Controls.Add(lblCount);

            var pnlBtn = new Panel { Location = new Point(10, 550), Size = new Size(1165, 36) };
            var btnRep = AB("Отчёт", 0);
            btnRep.Click += (s, e) => {
                var f = new Form { Text = "Отчёт: Фильтр по должности", Size = new Size(1200, 600), StartPosition = FormStartPosition.CenterScreen };
                f.Controls.Add(new Label { Text = "Отчёт — Фильтр по должности", Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter });
                var g = FormEmployeesReport.MakeReportDgv(); g.Location = new Point(10, 60); g.Size = new Size(1165, 470); g.DataSource = dgv.DataSource; f.Controls.Add(g);
                f.Show();
            };
            var btnClose = AB("Закрыть", 95); btnClose.Click += (s, e) => Close();
            pnlBtn.Controls.Add(btnRep); pnlBtn.Controls.Add(btnClose);
            Controls.Add(pnlBtn);

            LoadCombo();
            LoadData();
        }

        private void LoadCombo()
        {
            var dt = new DataTable();
            dt.Columns.Add("КодДолжности", typeof(int)); dt.Columns.Add("НаименованиеДолжности");
            dt.Rows.Add(0, "— Все должности —");
            foreach (DataRow r in DBHelper.GetPositions().Rows)
                dt.Rows.Add(r["КодДолжности"], r["НаименованиеДолжности"]);
            cbPosition.DisplayMember = "НаименованиеДолжности"; cbPosition.ValueMember = "КодДолжности"; cbPosition.DataSource = dt;
        }

        private void LoadData()
        {
            int? id = (int)cbPosition.SelectedValue > 0 ? (int?)((int)cbPosition.SelectedValue) : null;
            var dt = DBHelper.GetHRDepartment(id, null);
            dgv.DataSource = dt;
            lblCount.Text = $"Записей: {dt.Rows.Count}";
        }

        private static DataGridView MakeDgv() { var g = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, Font = new Font("Arial", 9) }; g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 40, 100); g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold); g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 245); g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 140, 200); return g; }
        private Label L(string t, int x, int y) => new Label { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9) };
        private Button B(string t, int x, int y) => new Button { Text = t, Location = new Point(x, y), Size = new Size(85, 26), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(88, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        private Label Header(string t) => new Label { Text = t, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
    }
}
