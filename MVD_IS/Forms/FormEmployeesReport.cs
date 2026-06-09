using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormEmployeesReport : Form
    {
        private DataGridView dgv;
        private PrintDocument _printDoc;

        public FormEmployeesReport()
        {
            Text = "Отчёт: Сотрудники";
            Size = new Size(1100, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(Header("Отчёт — Сотрудники"));

            dgv = MakeReportDgv();
            dgv.Location = new Point(10, 60);
            dgv.Size = new Size(1065, 480);
            Controls.Add(dgv);

            var pnlBtn = new Panel { Location = new Point(10, 550), Size = new Size(1065, 36) };
            var btnPrint = AB("Печать", 0); btnPrint.Click += (s, e) => DoPrint();
            var btnClose = AB("Закрыть", 95); btnClose.Click += (s, e) => Close();
            pnlBtn.Controls.Add(btnPrint); pnlBtn.Controls.Add(btnClose);
            Controls.Add(pnlBtn);

            var dt = DBHelper.Query(@"
                SELECT с.ФИО, с.Возраст, с.Пол, с.Адрес, с.Телефон, с.ПаспортныеДанные,
                    д.НаименованиеДолжности AS Должность, з.Наименование AS Звание
                FROM Сотрудники с
                INNER JOIN Должности д ON с.КодДолжности = д.КодДолжности
                INNER JOIN Звания з ON с.КодЗвания = з.КодЗвания
                ORDER BY с.ФИО");
            dgv.DataSource = dt;
        }

        private void DoPrint()
        {
            _printDoc = new PrintDocument();
            _printDoc.PrintPage += (s, e) => {
                e.Graphics.DrawString("Отчёт: Сотрудники  —  " + DateTime.Now.ToShortDateString(),
                    new Font("Arial", 12, FontStyle.Bold), Brushes.DarkBlue, 40, 30);
            };
            var dlg = new PrintPreviewDialog { Document = _printDoc, Width = 900, Height = 700 };
            dlg.ShowDialog();
        }

        public static DataGridView MakeReportDgv()
        {
            var g = new DataGridView
            {
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false, Font = new Font("Arial", 9), MultiSelect = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 40, 100);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(210, 225, 245);
            g.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(10, 30, 70);
            g.DefaultCellStyle.BackColor = Color.FromArgb(240, 245, 255);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 120, 190);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            return g;
        }
        private Label Header(string t) => new Label { Text = t, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(88, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 8) };
    }
}
