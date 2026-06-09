using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormCriminalsTable : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;
        private ComboBox cbFilterStatus;
        private Label lblCount;

        public FormCriminalsTable()
        {
            Text = "Преступники — табличная форма";
            Size = new Size(1200, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(Header("Преступники"));

            var pnlTop = new Panel { Location = new Point(10, 55), Size = new Size(1165, 40) };
            pnlTop.Controls.Add(L("Поиск:", 5, 10));
            txtSearch = new TextBox { Location = new Point(65, 7), Size = new Size(180, 23) };
            var btnSearch = B("Найти", 252, 5); btnSearch.Click += (s, e) => DoSearch();
            var btnReset = B("Сбросить", 345, 5); btnReset.Click += (s, e) => { txtSearch.Clear(); cbFilterStatus.SelectedIndex = 0; LoadData(); };

            pnlTop.Controls.Add(L("Фильтр по состоянию:", 455, 10));
            cbFilterStatus = new ComboBox { Location = new Point(620, 7), Size = new Size(160, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cbFilterStatus.Items.AddRange(new object[] { "Все", "Задержан", "Под следствием", "Осуждён", "Оправдан", "В розыске" });
            cbFilterStatus.SelectedIndex = 0;
            var btnFilter = B("Применить", 788, 5); btnFilter.Click += (s, e) => DoFilter();

            pnlTop.Controls.Add(txtSearch); pnlTop.Controls.Add(btnSearch); pnlTop.Controls.Add(btnReset);
            pnlTop.Controls.Add(cbFilterStatus); pnlTop.Controls.Add(btnFilter);
            Controls.Add(pnlTop);

            dgv = MakeDgv();
            dgv.Location = new Point(10, 100);
            dgv.Size = new Size(1165, 430);
            Controls.Add(dgv);

            lblCount = new Label { Location = new Point(10, 535), AutoSize = true, Font = new Font("Arial", 9) };
            Controls.Add(lblCount);

            var pnlBtn = new Panel { Location = new Point(10, 555), Size = new Size(1165, 36) };
            var btnAdd = AB("Добавить", 0); btnAdd.Click += (s, e) => new FormCriminalsRibbon().Show();
            var btnDel = AB("Удалить", 95); btnDel.Click += (s, e) => DeleteSelected();
            var btnRep = AB("Отчёт", 190); btnRep.Click += (s, e) => new FormCriminalsReport().Show();
            var btnClose = AB("Закрыть", 285); btnClose.Click += (s, e) => Close();
            foreach (var b in new[] { btnAdd, btnDel, btnRep, btnClose }) pnlBtn.Controls.Add(b);
            Controls.Add(pnlBtn);
            LoadData();
        }

        private void LoadData()
        {
            var dt = DBHelper.Query(@"
                SELECT п.НомерДела, п.ФИО, п.ДатаРождения, п.Пол, п.Адрес,
                    в.Наименование AS ВидПреступления, пс.ФИО AS Пострадавший,
                    п.Состояние, с.ФИО AS Сотрудник
                FROM Преступники п
                INNER JOIN ВидыПреступлений в ON п.КодВидаПреступления = в.КодВидаПреступления
                INNER JOIN Пострадавшие пс ON п.КодПострадавшего = пс.КодПострадавшего
                INNER JOIN Сотрудники с ON п.КодСотрудника = с.КодСотрудника
                ORDER BY п.НомерДела");
            dgv.DataSource = dt;
            lblCount.Text = $"Всего: {dt.Rows.Count}";
        }

        private void DoSearch()
        {
            var q = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(q)) { LoadData(); return; }
            var dt = DBHelper.Query($@"
                SELECT п.НомерДела, п.ФИО, п.ДатаРождения, п.Пол, п.Адрес,
                    в.Наименование AS ВидПреступления, пс.ФИО AS Пострадавший,
                    п.Состояние, с.ФИО AS Сотрудник
                FROM Преступники п
                INNER JOIN ВидыПреступлений в ON п.КодВидаПреступления = в.КодВидаПреступления
                INNER JOIN Пострадавшие пс ON п.КодПострадавшего = пс.КодПострадавшего
                INNER JOIN Сотрудники с ON п.КодСотрудника = с.КодСотрудника
                WHERE п.ФИО LIKE N'%{q}%' OR п.Адрес LIKE N'%{q}%'
                ORDER BY п.НомерДела");
            dgv.DataSource = dt;
            lblCount.Text = $"Найдено: {dt.Rows.Count}";
        }

        private void DoFilter()
        {
            var st = cbFilterStatus.SelectedItem.ToString();
            if (st == "Все") { LoadData(); return; }
            var dt = DBHelper.Query($@"
                SELECT п.НомерДела, п.ФИО, п.ДатаРождения, п.Пол, п.Адрес,
                    в.Наименование AS ВидПреступления, пс.ФИО AS Пострадавший,
                    п.Состояние, с.ФИО AS Сотрудник
                FROM Преступники п
                INNER JOIN ВидыПреступлений в ON п.КодВидаПреступления = в.КодВидаПреступления
                INNER JOIN Пострадавшие пс ON п.КодПострадавшего = пс.КодПострадавшего
                INNER JOIN Сотрудники с ON п.КодСотрудника = с.КодСотрудника
                WHERE п.Состояние = N'{st}'
                ORDER BY п.НомерДела");
            dgv.DataSource = dt;
            lblCount.Text = $"Отфильтровано: {dt.Rows.Count}";
        }

        private void DeleteSelected()
        {
            if (dgv.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Удалить?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["НомерДела"].Value);
            DBHelper.Execute("DELETE FROM Преступники WHERE НомерДела=@id", new System.Data.SqlClient.SqlParameter("@id", id));
            LoadData();
        }

        private static DataGridView MakeDgv() { var g = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, Font = new Font("Arial", 9) }; g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 40, 100); g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold); g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 245); g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 140, 200); return g; }
        private Label L(string t, int x, int y) => new Label { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9) };
        private Button B(string t, int x, int y) => new Button { Text = t, Location = new Point(x, y), Size = new Size(85, 26), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(88, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
        private Label Header(string t) => new Label { Text = t, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
    }
}
