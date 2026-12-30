using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Repetition {
  public class MainForm : Form {
    private readonly TabControl tabControl;

    // Задание 1
    private readonly TextBox txtCubeEdge;
    private readonly TextBox txtSphereRadius;
    private readonly TextBox txtResult;
    private readonly Button btnCalculate;

    // Задание 2
    private readonly TextBox txtGroup;
    private readonly TextBox txtGrade;
    private readonly TextBox txtStudentsResult;
    private readonly Button btnGenerate;
    private readonly Button btnFind;

    private string studentsFilePath;

    public MainForm() {
      Text = "Практические задания";
      AutoScaleMode = AutoScaleMode.Font;
      Font = SystemFonts.MessageBoxFont;
      StartPosition = FormStartPosition.CenterScreen;
      MinimumSize = new Size(640, 480);

      studentsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "students.json");

      // Основной контейнер с вкладками. Форма используется как дочерняя внутри главного окна.
      tabControl = new TabControl {
        Dock = DockStyle.Fill,
        Padding = new Point(10, 4)
      };

      // Задание 1: адаптивная раскладка не обрезает подписи и поле результатов.
      TabPage cubeTab = new TabPage("Задание 1") {
        Padding = new Padding(12)
      };

      TableLayoutPanel cubeLayout = new TableLayoutPanel {
        Dock = DockStyle.Fill,
        ColumnCount = 2,
        RowCount = 4,
        Padding = new Padding(8),
        Margin = Padding.Empty
      };
      cubeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
      cubeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
      cubeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
      cubeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
      cubeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
      cubeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

      Label lblA = new Label {
        Text = "Ребро куба (a):",
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(3)
      };

      txtCubeEdge = new TextBox {
        Dock = DockStyle.Left,
        Width = 240,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(3, 6, 3, 6)
      };

      Label lblR = new Label {
        Text = "Радиус шара (R):",
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(3)
      };

      txtSphereRadius = new TextBox {
        Dock = DockStyle.Left,
        Width = 240,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(3, 6, 3, 6)
      };

      btnCalculate = new Button {
        Text = "Вычислить",
        Size = new Size(180, 32),
        Anchor = AnchorStyles.Left,
        Margin = new Padding(3, 4, 3, 4)
      };
      btnCalculate.Click += BtnCalculate_Click;

      txtResult = new TextBox {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        WordWrap = true,
        Margin = new Padding(3, 6, 3, 3)
      };

      cubeLayout.Controls.Add(lblA, 0, 0);
      cubeLayout.Controls.Add(txtCubeEdge, 1, 0);
      cubeLayout.Controls.Add(lblR, 0, 1);
      cubeLayout.Controls.Add(txtSphereRadius, 1, 1);
      cubeLayout.Controls.Add(btnCalculate, 1, 2);
      cubeLayout.Controls.Add(txtResult, 0, 3);
      cubeLayout.SetColumnSpan(txtResult, 2);
      cubeTab.Controls.Add(cubeLayout);

      // Задание 2: отдельная область результатов занимает всё оставшееся место.
      TabPage studentsTab = new TabPage("Задание 2") {
        Padding = new Padding(12)
      };

      TableLayoutPanel studentsLayout = new TableLayoutPanel {
        Dock = DockStyle.Fill,
        ColumnCount = 4,
        RowCount = 5,
        Padding = new Padding(8),
        Margin = Padding.Empty
      };
      studentsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
      studentsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
      studentsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
      studentsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
      studentsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
      studentsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
      studentsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
      studentsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
      studentsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

      Label lblInfo = new Label {
        Text = "Работа с данными студентов (students.json)",
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(3)
      };

      btnGenerate = new Button {
        Text = "Сгенерировать данные",
        Size = new Size(220, 32),
        Anchor = AnchorStyles.Left,
        Margin = new Padding(3, 4, 3, 4)
      };
      btnGenerate.Click += BtnGenerate_Click;

      Label lblGroup = new Label {
        Text = "Группа:",
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(3)
      };

      txtGroup = new TextBox {
        Dock = DockStyle.Left,
        Width = 220,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(3, 6, 3, 6)
      };

      Label lblGrade = new Label {
        Text = "Оценка:",
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(3)
      };

      txtGrade = new TextBox {
        Dock = DockStyle.Left,
        Width = 220,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(3, 6, 3, 6)
      };

      btnFind = new Button {
        Text = "Найти студентов",
        Size = new Size(190, 62),
        Anchor = AnchorStyles.Left | AnchorStyles.Top,
        Margin = new Padding(3, 3, 3, 3)
      };
      btnFind.Click += BtnFind_Click;

      txtStudentsResult = new TextBox {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Both,
        WordWrap = false,
        Margin = new Padding(3, 6, 3, 3)
      };

      studentsLayout.Controls.Add(lblInfo, 0, 0);
      studentsLayout.SetColumnSpan(lblInfo, 4);
      studentsLayout.Controls.Add(btnGenerate, 0, 1);
      studentsLayout.SetColumnSpan(btnGenerate, 2);
      studentsLayout.Controls.Add(lblGroup, 0, 2);
      studentsLayout.Controls.Add(txtGroup, 1, 2);
      studentsLayout.Controls.Add(lblGrade, 0, 3);
      studentsLayout.Controls.Add(txtGrade, 1, 3);
      studentsLayout.Controls.Add(btnFind, 2, 2);
      studentsLayout.SetRowSpan(btnFind, 2);
      studentsLayout.Controls.Add(txtStudentsResult, 0, 4);
      studentsLayout.SetColumnSpan(txtStudentsResult, 4);
      studentsTab.Controls.Add(studentsLayout);

      // Добавление вкладок.
      tabControl.TabPages.Add(cubeTab);
      tabControl.TabPages.Add(studentsTab);
      Controls.Add(tabControl);
    }

    // Задание 1
    private void BtnCalculate_Click(object sender, EventArgs e) {
      if (!double.TryParse(txtCubeEdge.Text, out double cubeEdge) || cubeEdge <= 0) {
        _ = MessageBox.Show("Введите корректное положительное число для ребра куба а");
        return;
      }

      if (!double.TryParse(txtSphereRadius.Text, out double sphereRadius) || sphereRadius <= 0) {
        _ = MessageBox.Show("Введите корректное положительное число для радиуса шара R");
        return;
      }

      if (sphereRadius > cubeEdge / 2.0) {
        _ = MessageBox.Show("Ошибка: Радиус шара R не может быть больше половины ребра куба (R <= a/2)");
        return;
      }

      double cubeVolume = Math.Pow(cubeEdge, 3);
      double sphereVolume = 4.0 / 3.0 * Math.PI * Math.Pow(sphereRadius, 3);
      double wasteVolume = cubeVolume - sphereVolume;
      double wastePercentage = wasteVolume / cubeVolume * 100;

      txtResult.Text = $"Объем куба (V куба): {cubeVolume:F3}\r\n" +
                       $"Объем шара (V шара): {sphereVolume:F3}\r\n" +
                       $"Отходы материала: {wastePercentage:F2}%";
    }

    // Задание 2
    private void BtnGenerate_Click(object sender, EventArgs e) {
      try {
        List<Student> students = GenerateStudents();
        string json = JsonConvert.SerializeObject(students, Formatting.Indented);

        try {
          File.WriteAllText(studentsFilePath, json);
        }
        catch (UnauthorizedAccessException) {
          // Если каталог приложения доступен только для чтения, сохраняем файл
          // в пользовательском каталоге. Поиск использует тот же актуальный путь.
          string userDataDirectory = GetUserDataDirectory();
          Directory.CreateDirectory(userDataDirectory);
          studentsFilePath = Path.Combine(userDataDirectory, "students.json");
          File.WriteAllText(studentsFilePath, json);
        }

        txtStudentsResult.Text = $"Данные успешно сгенерированы\r\n" +
                                 $"Количество студентов: {students.Count}\r\n\r\n" +
                                 $"Файл сохранен:\r\n{studentsFilePath}";
      }
      catch (Exception ex) {
        _ = MessageBox.Show(this, $"Ошибка при сохранении файла:\r\n{ex.Message}");
      }
    }

    private void BtnFind_Click(object sender, EventArgs e) {
      if (!File.Exists(studentsFilePath)) {
        string userDataFile = Path.Combine(GetUserDataDirectory(), "students.json");
        if (File.Exists(userDataFile)) {
          studentsFilePath = userDataFile;
        }
      }

      if (!File.Exists(studentsFilePath)) {
        _ = MessageBox.Show("Файл students.json не найден\r\n" +
                            "Сначала нажмите «Сгенерировать данные»");
        return;
      }

      if (string.IsNullOrWhiteSpace(txtGroup.Text)) {
        _ = MessageBox.Show("Введите группу.");
        return;
      }

      if (!int.TryParse(txtGrade.Text, out int grade) || grade < 2 || grade > 5) {
        _ = MessageBox.Show("Оценка должна быть целым числом от 2 до 5");
        return;
      }

      try {
        string json = File.ReadAllText(studentsFilePath);
        List<Student> students = JsonConvert.DeserializeObject<List<Student>>(json);

        if (students == null) {
          _ = MessageBox.Show("Не удалось прочитать данные из файла");
          return;
        }

        string group = txtGroup.Text.Trim();
        List<Student> matchingStudents = students.Where(
          student => string.Equals(
            student.Group, group, StringComparison.OrdinalIgnoreCase)
            && student.Grade == grade)
          .ToList();

        txtStudentsResult.Clear();

        if (matchingStudents.Count == 0) {
          txtStudentsResult.Text = "Студенты с указанной группой и оценкой не найдены";
          return;
        }

        foreach (Student student in matchingStudents) {
          txtStudentsResult.AppendText($"{student.LastName} {student.FirstName} — " +
                                       $"группа: {student.Group}, оценка: {student.Grade}\r\n");
        }

        txtStudentsResult.AppendText($"\r\nНайдено студентов: {matchingStudents.Count}");
      }
      catch (Exception ex) {
        _ = MessageBox.Show($"Ошибка при чтении файла:\r\n{ex.Message}");
      }
    }

    private static string GetUserDataDirectory() {
      return Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CSharpWinFormsUnified");
    }

    // Генерация исходных данных
    private static List<Student> GenerateStudents() {
      string[] lastNames =
      {
        "Иванов",
        "Петров",
        "Сидоров",
        "Смирнов",
        "Кузнецов",
        "Попов",
        "Васильев",
        "Соколов",
        "Морозов",
        "Новиков",
        "Фёдоров",
        "Волков"
      };

      string[] firstNames =
      {
        "Жора",
        "Алексей",
        "Санёк",
        "Максим",
        "Артём",
        "Никитка",
        "Андрей",
        "Егор",
        "Никита",
        "Роман",
        "Стэпан",
        "Даня"
      };

      string[] groups =
      {
        "ПИ-21",
        "ПИ-22",
        "ПИ-23",
        "ПИ-24"
      };

      Random random = new Random();
      List<Student> students = new List<Student>();

      for (int studentIndex = 0; studentIndex < 20; ++studentIndex) {
        students.Add(new Student {
          LastName = lastNames[random.Next(lastNames.Length)],
          FirstName = firstNames[random.Next(firstNames.Length)],
          Group = groups[random.Next(groups.Length)],
          Grade = random.Next(2, 6)
        });
      }

      return students;
    }
  }

  // Модель данных студента
  internal class Student {
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public string Group { get; set; }
    public int Grade { get; set; }
  }
}