using System;
using System.Drawing;
using System.Windows.Forms;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormHRDeptReport : Form
    {
        public FormHRDeptReport()
        {
            Text = "Отчёт: Отдел кадров";
            Size = new Size(1200, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(Header("Отчёт — Отдел кадров"));
            var dgv = FormEmployeesReport.MakeReportDgv();
            dgv.Location = new Point(10, 60); dgv.Size = new Size(1165, 510);
            dgv.DataSource = DBHelper.GetHRDepartment();
            Controls.Add(dgv);
            var pnl = new Panel { Location = new Point(10, 580), Size = new Size(1165, 36) };
            var btnHist = AB("Гистограмма", 0); btnHist.Click += (s, e) => new FormHistogram().Show();
            var btnClose = AB("Закрыть", 120); btnClose.Click += (s, e) => Close();
            pnl.Controls.Add(btnHist); pnl.Controls.Add(btnClose); Controls.Add(pnl);
        }
        private Label Header(string t) => new Label { Text = t, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 40, 100), Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleCenter };
        private Button AB(string t, int x) => new Button { Text = t, Location = new Point(x, 0), Size = new Size(108, 30), BackColor = Color.FromArgb(20, 60, 130), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    }
}
