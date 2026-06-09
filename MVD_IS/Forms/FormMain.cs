using System;
using System.Drawing;
using System.Windows.Forms;

namespace MVD_IS.Forms
{
    public class FormMain : Form
    {
        public FormMain()
        {
            Text = "ИС МВД — Главная кнопочная форма";
            Size = new Size(860, 680);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(860, 680);
            BackColor = Color.FromArgb(235, 240, 248);

            var lblTitle = new Label
            {
                Text = "ИНФОРМАЦИОННАЯ СИСТЕМА МВД",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 40, 100),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(20, 40, 100)
            };
            lblTitle.ForeColor = Color.White;

            var tabs = new TabControl
            {
                Location = new Point(20, 70),
                Size = new Size(810, 490),
                Font = new Font("Arial", 10)
            };

            var tabForms = new TabPage("  Формы  ") { BackColor = Color.FromArgb(240, 244, 252) };
            var tabReports = new TabPage("  Отчёты  ") { BackColor = Color.FromArgb(240, 244, 252) };

            tabs.Controls.Add(tabForms);
            tabs.Controls.Add(tabReports);

            AddFormsTab(tabForms);
            AddReportsTab(tabReports);

            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(200, 215, 235)
            };

            var btnExit = MakeBottomBtn("Выход", 20);
            btnExit.Click += (s, e) => { if (Confirm("Выйти из программы?")) Application.Exit(); };

            var btnAbout = MakeBottomBtn("О программе", 140);
            btnAbout.Click += (s, e) => new FormAbout().ShowDialog();

            var btnHistogram = MakeBottomBtn("Гистограмма зарплат", 260);
            btnHistogram.Width = 180;
            btnHistogram.Click += (s, e) => new FormHistogram().Show();

            pnlBottom.Controls.Add(btnExit);
            pnlBottom.Controls.Add(btnAbout);
            pnlBottom.Controls.Add(btnHistogram);

            Controls.Add(lblTitle);
            Controls.Add(tabs);
            Controls.Add(pnlBottom);
        }

        private void AddFormsTab(TabPage tab)
        {
            var lbl1 = SectionLabel("Таблицы — ленточные формы", 10, 10);
            tab.Controls.Add(lbl1);

            string[][] ribbonForms = {
                new[]{"Сотрудники", "FormEmployeesRibbon"},
                new[]{"Должности", "FormPositionsRibbon"},
                new[]{"Звания", "FormRanksRibbon"},
                new[]{"Виды преступлений", "FormCrimeTypesRibbon"},
                new[]{"Пострадавшие", "FormVictimsRibbon"},
                new[]{"Преступники", "FormCriminalsRibbon"},
            };

            for (int i = 0; i < ribbonForms.Length; i++)
            {
                var name = ribbonForms[i][0];
                var typeName = ribbonForms[i][1];
                var btn = MakeFormBtn(name, (i % 3) * 258 + 12, (i / 3) * 50 + 35);
                btn.Tag = typeName;
                btn.Click += OpenForm;
                tab.Controls.Add(btn);
            }

            var lbl2 = SectionLabel("Таблицы — табличные формы", 10, 148);
            tab.Controls.Add(lbl2);

            string[][] tableForms = {
                new[]{"Сотрудники (таблица)", "FormEmployeesTable"},
                new[]{"Должности (таблица)", "FormPositionsTable"},
                new[]{"Звания (таблица)", "FormRanksTable"},
                new[]{"Виды преступлений (таблица)", "FormCrimeTypesTable"},
                new[]{"Пострадавшие (таблица)", "FormVictimsTable"},
                new[]{"Преступники (таблица)", "FormCriminalsTable"},
            };

            for (int i = 0; i < tableForms.Length; i++)
            {
                var name = tableForms[i][0];
                var typeName = tableForms[i][1];
                var btn = MakeFormBtn(name, (i % 3) * 258 + 12, (i / 3) * 50 + 175);
                btn.Tag = typeName;
                btn.Click += OpenForm;
                tab.Controls.Add(btn);
            }

            var lbl3 = SectionLabel("Запросы", 10, 290);
            tab.Controls.Add(lbl3);

            var btnHR = MakeFormBtn("Отдел кадров", 12, 315);
            btnHR.Tag = "FormHRDept"; btnHR.Click += OpenForm;
            tab.Controls.Add(btnHR);

            var btnCQ = MakeFormBtn("Преступники (запрос)", 270, 315);
            btnCQ.Tag = "FormCriminalsQuery"; btnCQ.Click += OpenForm;
            tab.Controls.Add(btnCQ);

            var lbl4 = SectionLabel("Фильтры", 10, 375);
            tab.Controls.Add(lbl4);

            string[][] filters = {
                new[]{"Фильтр по должности", "FormFilterByPosition"},
                new[]{"Фильтр по званию", "FormFilterByRank"},
                new[]{"Фильтр по виду преступления", "FormFilterByCrimeType"},
                new[]{"Фильтр по состоянию", "FormFilterByStatus"},
            };
            for (int i = 0; i < filters.Length; i++)
            {
                var btn = MakeFormBtn(filters[i][0], (i % 2) * 258 + 12, (i / 2) * 50 + 400);
                btn.Tag = filters[i][1]; btn.Click += OpenForm;
                tab.Controls.Add(btn);
            }
        }

        private void AddReportsTab(TabPage tab)
        {
            var lbl1 = SectionLabel("Отчёты по таблицам", 10, 10);
            tab.Controls.Add(lbl1);

            string[][] reports = {
                new[]{"Отчёт: Сотрудники", "FormEmployeesReport"},
                new[]{"Отчёт: Должности", "FormPositionsReport"},
                new[]{"Отчёт: Звания", "FormRanksReport"},
                new[]{"Отчёт: Виды преступлений", "FormCrimeTypesReport"},
                new[]{"Отчёт: Пострадавшие", "FormVictimsReport"},
                new[]{"Отчёт: Преступники", "FormCriminalsReport"},
            };
            for (int i = 0; i < reports.Length; i++)
            {
                var btn = MakeFormBtn(reports[i][0], (i % 3) * 258 + 12, (i / 3) * 50 + 35);
                btn.Tag = reports[i][1]; btn.Click += OpenForm;
                tab.Controls.Add(btn);
            }

            var lbl2 = SectionLabel("Отчёты по запросам", 10, 155);
            tab.Controls.Add(lbl2);

            var btnHRR = MakeFormBtn("Отчёт: Отдел кадров", 12, 180);
            btnHRR.Tag = "FormHRDeptReport"; btnHRR.Click += OpenForm;
            tab.Controls.Add(btnHRR);

            var btnCQR = MakeFormBtn("Отчёт: Преступники (полный)", 270, 180);
            btnCQR.Tag = "FormCriminalsQueryReport"; btnCQR.Click += OpenForm;
            tab.Controls.Add(btnCQR);

            var lbl3 = SectionLabel("Отчёты по фильтрам", 10, 245);
            tab.Controls.Add(lbl3);

            string[][] filterReports = {
                new[]{"Фильтр по должности", "FormFilterByPosition"},
                new[]{"Фильтр по званию", "FormFilterByRank"},
                new[]{"Фильтр по виду преступления", "FormFilterByCrimeType"},
                new[]{"Фильтр по состоянию", "FormFilterByStatus"},
            };
            for (int i = 0; i < filterReports.Length; i++)
            {
                var btn = MakeFormBtn(filterReports[i][0], (i % 2) * 258 + 12, (i / 2) * 50 + 270);
                btn.Tag = filterReports[i][1]; btn.Click += OpenForm;
                tab.Controls.Add(btn);
            }
        }

        private void OpenForm(object sender, EventArgs e)
        {
            var typeName = ((Button)sender).Tag?.ToString();
            if (typeName == null) return;
            var type = Type.GetType("MVD_IS.Forms." + typeName);
            if (type == null) return;
            var form = (Form)Activator.CreateInstance(type);
            form.Show();
        }

        private Button MakeFormBtn(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(245, 38),
                Font = new Font("Arial", 9),
                BackColor = Color.FromArgb(20, 60, 130),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private Button MakeBottomBtn(string text, int x)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, 12),
                Size = new Size(110, 36),
                Font = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(20, 60, 130),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private Label SectionLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 40, 100)
            };
        }

        private bool Confirm(string msg) =>
            MessageBox.Show(msg, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
