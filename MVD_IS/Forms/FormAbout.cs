using System;
using System.Drawing;
using System.Windows.Forms;

namespace MVD_IS.Forms
{
    public class FormAbout : Form
    {
        public FormAbout()
        {
            Text = "О программе";
            Size = new Size(480, 380);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(235, 240, 248);

            var lblHeader = new Label
            {
                Text = "О программе",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 40, 100),
                Dock = DockStyle.Top,
                Height = 45,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var info = new Label
            {
                Text =
                    "Информационная система МВД\r\n\r\n" +
                    "Версия: 1.0\r\n" +
                    "Дата выпуска: 2024\r\n\r\n" +
                    "Назначение:\r\n" +
                    "Автоматизация учёта сотрудников,\r\n" +
                    "преступников и уголовных дел.\r\n\r\n" +
                    "База данных: Microsoft SQL Server (LocalDB)\r\n" +
                    "Платформа: .NET Framework 4.8\r\n\r\n" +
                    "Разработчик: Отдел разработки ИС МВД",
                Font = new Font("Arial", 10),
                Location = new Point(40, 65),
                Size = new Size(390, 240),
                ForeColor = Color.FromArgb(20, 40, 80)
            };

            var btnClose = new Button
            {
                Text = "Закрыть",
                Size = new Size(110, 34),
                Location = new Point(175, 305),
                BackColor = Color.FromArgb(20, 60, 130),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnClose.Click += (s, e) => Close();

            Controls.Add(lblHeader);
            Controls.Add(info);
            Controls.Add(btnClose);
        }
    }
}
