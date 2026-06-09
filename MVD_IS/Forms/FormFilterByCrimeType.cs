using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormFilterByCrimeType : Form
    {
        private DataGridView dgv;
        private ComboBox cbCrimeType;
        private Label lblCount;

        public FormFilterByCrimeType()
        {
            Text = "Фильтр по виду преступления";
            Size = new Size(1300, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(Header("Фильтр: Преступники по виду преступления"));

            var pnlTop = new Panel { Location = new Point(10, 55), Size = new Size(1265, 45) };
            pnlTop.Controls.Add(L("Вид преступления:", 5, 12));
            cbCrimeType = new ComboBox { Location = new Point(160, 9), Size = new Size(280, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            var btnApply = B("Применить", 450, 8); btnApply.Click += (s, e) => LoadData();
            var btnAll = B("Показать все", 543, 8); btnAll.Click += (s, e) => { cbCrimeType.SelectedIndex = 0; LoadData(); };
            pnlTop.Controls.Add(cbCrimeType); pnlTop.Controls.Add(btnApply); pnlTop.Controls.Add(btnAll);
            Controls.Add(pnlTop);

            dgv = MakeDgv();
            dgv.Location = new Point(10, 105); dgv.Size = new Size(1265, 420);
            Controls.Add(dgv);

            lblCount = new Label { Location = new Point(10, 530), AutoSize = true, Font = new Font("Arial", 9) };
            Controls.Add(lblCount);

            var pnlBtn = new Panel { Location = new Point(10, 550), Size = new Size(1265, 36) };
            var btnRep = AB("Отчёт", 0);
            btnRep.Click += (s, e) => {
                var f = new Form { Text = "Отчёт: Фильтр по виду преступления", Size = new Size(1300, 600), StartPosition = FormStartPosition.CenterScreen };
                f.Controls.Add(new Label { Text = "Отчёт — Фильтр по виду преступления", Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter });
                var g = FormEmployeesReport.MakeReportDgv(); g.Location = new Point(10, 60); g.Size = new Size(1265, 470); g.DataSource = dgv.DataSource; f.Controls.Add(g);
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
            dt.Columns.Add("КодВидаПреступления", typeof(int)); dt.Columns.Add("Наименование");
            dt.Rows.Add(0, "— Все виды —");
            foreach (DataRow r in DBHelper.GetCrimeTypes().Rows)
                dt.Rows.Add(r["КодВидаПреступления"], r["Наименование"]);
            cbCrimeType.DisplayMember = "Наименование"; cbCrimeType.ValueMember = "КодВидаПреступления"; cbCrimeType.DataSource = dt;
        }

        private void LoadData()
        {
            int? id = (int)cbCrimeType.SelectedValue > 0 ? (int?)((int)cbCrimeType.SelectedValue) : null;
            var dt = DBHelper.GetCriminalsQuery(id, null);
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
