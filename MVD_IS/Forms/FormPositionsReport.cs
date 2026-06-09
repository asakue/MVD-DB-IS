using System;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormPositionsReport : Form
    {
        public FormPositionsReport()
        {
            Text = "Отчёт: Должности";
            Size = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(Header("Отчёт — Должности"));
            var dgv = FormEmployeesReport.MakeReportDgv();
            dgv.Location = new Point(10, 60); dgv.Size = new Size(865, 430);
            dgv.DataSource = DBHelper.Query("SELECT НаименованиеДолжности AS Наименование, Оклад, Обязанности, Требования FROM Должности ORDER BY НаименованиеДолжности");
            Controls.Add(dgv);
            var pnl = new Panel { Location = new Point(10, 500), Size = new Size(865, 36) };
            var b = AB("Закрыть", 0); b.Click += (s, e) => Close(); pnl.Controls.Add(b); Controls.Add(pnl);
        }
        private Label Header(string t) => new Label { Text = t, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(88, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    }
}
