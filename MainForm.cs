using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace UnifiedWinForms
{
    public sealed class MainForm : Form
    {
        private readonly TabControl programTabs;
        private readonly List<Form> embeddedForms;

        public MainForm()
        {
            Text = "Сборник программ — C# Mono WinForms";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1440, 900);
            MinimumSize = new Size(1160, 830);
            Font = SystemFonts.MessageBoxFont;
            BackColor = Color.White;

            embeddedForms = new List<Form>();
            programTabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(14, 6),
                HotTrack = true
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20, 10, 20, 8)
            };

            Label title = new Label
            {
                Text = "Сборник вычислительных программ",
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = Color.FromArgb(38, 48, 64),
                Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 15F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = "Девять самостоятельных WinForms-инструментов в одном приложении",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(105, 111, 117),
                Font = SystemFonts.MessageBoxFont,
                TextAlign = ContentAlignment.MiddleLeft
            };

            header.Controls.Add(subtitle);
            header.Controls.Add(title);

            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(programTabs, 0, 1);
            Controls.Add(layout);

            AddProgramTab("Локальный минимум", "Поиск локального минимума методом золотого сечения",
                delegate { return new LocalMinimumGoldenSection.MainForm(); });
            AddProgramTab("Интегралы", "Вычисление определённого интеграла методами прямоугольников, трапеций и Симпсона",
                delegate { return new DefiniteIntegralCalculator.MainForm(); });
            AddProgramTab("Сортировки", "Визуализация алгоритмов сортировки",
                delegate { return new Sorter.MainForm(); });
            AddProgramTab("Дихотомия", "Поиск корней методом половинного деления",
                delegate { return new Dihotomia.MainForm(); });
            AddProgramTab("Золотое сечение и корни", "Поиск экстремумов и корней функции",
                delegate { return new FunctionAnalyzerMono.MainForm(); });
            AddProgramTab("МНК", "Аппроксимация данных методом наименьших квадратов",
                delegate { return new LeastSquaresWinForms.MainForm(); });
            AddProgramTab("Повторение", "Расчёт объёмов и работа с данными студентов",
                delegate { return new Repetition.MainForm(); });
            AddProgramTab("СЛАУ", "Решение систем A · X + B = 0 методами Гаусса, Жордана — Гаусса и Крамера",
                delegate { return new LinearSystemsWinFormsMono.MainForm(); });
            AddProgramTab("Покоординатный спуск", "Поиск минимума функции двух переменных с визуализацией пути итераций",
                delegate { return new CoordinateDescentWinFormsMono.MainForm(); });

            // Apply one consistent light theme to the host window and every embedded application.
            UiTheme.Apply(this);
        }

        private void AddProgramTab(string caption, string description, Func<Form> createForm)
        {
            TabPage page = new TabPage(caption);
            page.ToolTipText = description;

            Form child = createForm();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.ShowInTaskbar = false;
            child.Dock = DockStyle.Fill;
            child.Margin = Padding.Empty;

            page.Controls.Add(child);
            programTabs.TabPages.Add(page);
            embeddedForms.Add(child);
            child.Show();
        }
    }
}
