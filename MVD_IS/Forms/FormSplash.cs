using System;
using System.Drawing;
using System.Windows.Forms;

namespace MVD_IS.Forms
{
    public class FormSplash : Form
    {
        private Timer _timer;
        private ProgressBar _progress;
        private int _tick;

        public FormSplash()
        {
            Text = "ИС МВД";
            Size = new Size(600, 380);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Color.FromArgb(20, 40, 80);

            var lblTitle = new Label
            {
                Text = "ИНФОРМАЦИОННАЯ СИСТЕМА",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.None,
                Size = new Size(560, 50),
                Location = new Point(20, 80)
            };

            var lblSubTitle = new Label
            {
                Text = "МВД РОССИЙСКОЙ ФЕДЕРАЦИИ",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 160, 255),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(560, 40),
                Location = new Point(20, 135)
            };

            var lblVersion = new Label
            {
                Text = "Версия 1.0  |  Управление учёта и анализа",
                Font = new Font("Arial", 10),
                ForeColor = Color.FromArgb(160, 190, 230),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(560, 30),
                Location = new Point(20, 200)
            };

            var lblLoading = new Label
            {
                Text = "Загрузка...",
                Font = new Font("Arial", 9),
                ForeColor = Color.FromArgb(120, 160, 200),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(560, 25),
                Location = new Point(20, 295)
            };

            _progress = new ProgressBar
            {
                Size = new Size(500, 12),
                Location = new Point(50, 320),
                Minimum = 0,
                Maximum = 30,
                Value = 0,
                Style = ProgressBarStyle.Continuous
            };

            Controls.Add(lblTitle);
            Controls.Add(lblSubTitle);
            Controls.Add(lblVersion);
            Controls.Add(lblLoading);
            Controls.Add(_progress);

            _timer = new Timer { Interval = 100 };
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _tick++;
            _progress.Value = Math.Min(_tick, 30);
            if (_tick >= 30)
            {
                _timer.Stop();
                Hide();
                var main = new FormMain();
                main.Show();
                main.FormClosed += (s, a) => Application.Exit();
            }
        }
    }
}
