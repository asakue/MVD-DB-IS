using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MVD_IS.Database;

namespace MVD_IS.Forms
{
    public class FormHistogram : Form
    {
        public FormHistogram()
        {
            Text = "Гистограмма зарплат — Отдел кадров";
            Size = new Size(900, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 248);

            var lblHeader = new Label
            {
                Text = "Гистограмма зарплат сотрудников (Отдел кадров)",
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 40, 100),
                Dock = DockStyle.Top,
                Height = 45,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var chart = new Chart
            {
                Location = new Point(15, 60),
                Size = new Size(860, 440),
                BackColor = Color.FromArgb(240, 244, 252)
            };

            var area = new ChartArea("main")
            {
                BackColor = Color.FromArgb(240, 244, 252)
            };
            area.AxisX.LabelStyle.Font = new Font("Arial", 8);
            area.AxisX.LabelStyle.Angle = -30;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(200, 210, 230);
            area.AxisY.LabelStyle.Font = new Font("Arial", 8);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(200, 210, 230);
            area.AxisY.Title = "Зарплата (руб.)";
            area.AxisY.TitleFont = new Font("Arial", 9, FontStyle.Bold);
            chart.ChartAreas.Add(area);

            var series = new Series("Итоговая зарплата")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(30, 80, 160),
                XValueType = ChartValueType.String
            };
            chart.Series.Add(series);

            var dt = DBHelper.GetHRDepartment();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var fio = row["ФИО"].ToString();
                var parts = fio.Split(' ');
                var shortName = parts.Length >= 2 ? parts[0] + " " + parts[1][0] + "." : fio;
                var sal = Convert.ToDouble(row["ИтоговаяЗарплата"]);
                var pt = series.Points.Add(sal);
                pt.AxisLabel = shortName;
                pt.Label = sal.ToString("N0");
            }

            var btnRefresh = new Button
            {
                Text = "Обновить",
                Size = new Size(110, 30),
                Location = new Point(15, 510),
                BackColor = Color.FromArgb(20, 60, 130),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.Click += (s, e) => {
                series.Points.Clear();
                var dt2 = DBHelper.GetHRDepartment();
                foreach (System.Data.DataRow row in dt2.Rows)
                {
                    var fio = row["ФИО"].ToString();
                    var parts = fio.Split(' ');
                    var shortName = parts.Length >= 2 ? parts[0] + " " + parts[1][0] + "." : fio;
                    var sal = Convert.ToDouble(row["ИтоговаяЗарплата"]);
                    var pt = series.Points.Add(sal);
                    pt.AxisLabel = shortName;
                    pt.Label = sal.ToString("N0");
                }
            };

            var btnClose = new Button
            {
                Text = "Закрыть",
                Size = new Size(110, 30),
                Location = new Point(135, 510),
                BackColor = Color.FromArgb(20, 60, 130),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClose.Click += (s, e) => Close();

            Controls.Add(lblHeader);
            Controls.Add(chart);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
        }
    }
}
