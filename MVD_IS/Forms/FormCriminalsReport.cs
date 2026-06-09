using System;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormCriminalsReport : Form
    {
        public FormCriminalsReport()
        {
            Text = "Отчёт: Преступники";
            Size = new Size(1200, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(Header("Отчёт — Преступники"));
            var dgv = FormEmployeesReport.MakeReportDgv();
            dgv.Location = new Point(10, 60); dgv.Size = new Size(1165, 490);
            dgv.DataSource = DBHelper.Query(@"
                SELECT п.НомерДела, п.ФИО, п.ДатаРождения, п.Пол, п.Адрес,
                    в.Наименование AS ВидПреступления, пс.ФИО AS Пострадавший,
                    п.Состояние, с.ФИО AS Сотрудник
                FROM Преступники п
                INNER JOIN ВидыПреступлений в ON п.КодВидаПреступления = в.КодВидаПреступления
                INNER JOIN Пострадавшие пс ON п.КодПострадавшего = пс.КодПострадавшего
                INNER JOIN Сотрудники с ON п.КодСотрудника = с.КодСотрудника
                ORDER BY п.НомерДела");
            Controls.Add(dgv);
            var pnl = new Panel { Location = new Point(10, 560), Size = new Size(1165, 36) };
            var b = AB("Закрыть", 0); b.Click += (s, e) => Close(); pnl.Controls.Add(b); Controls.Add(pnl);
        }
        private Label Header(string t) => new Label { Text = t, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(88, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    }
}
