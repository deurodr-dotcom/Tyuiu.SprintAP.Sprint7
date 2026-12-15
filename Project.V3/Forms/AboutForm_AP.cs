namespace Project.V3.Forms;

/// <summary>Справка «О программе».</summary>
public sealed class AboutForm_AP : Form
{
    private Label labelAboutProduct_AP = null!;
    private Label labelAboutVersion_AP = null!;
    private Label labelAboutDescription_AP = null!;
    private Label labelAboutDeveloper_AP = null!;
    private Label labelAboutSupervisor_AP = null!;
    private Label labelAboutTech_AP = null!;
    private Label labelAboutData_AP = null!;
    private Label labelAboutInitials_AP = null!;
    private Button buttonCloseAbout_AP = null!;

    public AboutForm_AP()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        var header = new Panel
        {
            Name = "panelAboutHeader_AP",
            Dock = DockStyle.Top,
            Height = 104,
            BackColor = ThemePalette_AP.Navy
        };
        var labelTitle = new Label
        {
            Name = "labelAboutTitle_AP",
            Text = AppInfo_AP.ProductName,
            ForeColor = Color.White,
            Font = ThemePalette_AP.CreateFont(17F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 18)
        };
        var labelSubtitle = new Label
        {
            Name = "labelAboutHeaderSubtitle_AP",
            Text = AppInfo_AP.EnglishName + " · Desktop-приложение для учёта преподавателей, дисциплин, кафедр и аудиторий",
            ForeColor = Color.FromArgb(194, 214, 238),
            Font = ThemePalette_AP.CreateFont(9.5F),
            AutoSize = true,
            Location = new Point(26, 58)
        };
        var accent = new Panel
        {
            Name = "panelAboutHeaderAccent_AP",
            Dock = DockStyle.Bottom,
            Height = 3,
            BackColor = ThemePalette_AP.Accent
        };
        header.Controls.Add(labelTitle);
        header.Controls.Add(labelSubtitle);
        header.Controls.Add(accent);

        var content = new CardPanel_AP
        {
            Name = "cardAboutContent_AP",
            Dock = DockStyle.Fill,
            Margin = new Padding(24, 20, 24, 12),
            Padding = new Padding(22, 18, 22, 16)
        };
        var layout = new TableLayoutPanel
        {
            Name = "tableLayoutAbout_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 9,
            BackColor = Color.White,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (var index = 0; index < 9; index++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        labelAboutProduct_AP = CreateInfoLabel("labelAboutProduct_AP", "Наименование",
            AppInfo_AP.ProductNameWithBrand + "\r\n" + AppInfo_AP.InstituteName + "\r\n" + AppInfo_AP.UniversityAddress);
        labelAboutVersion_AP = CreateInfoLabel("labelAboutVersion_AP", "Версия и вариант",
            "1.0.0 · Вариант 3 · " + AppInfo_AP.EnglishName);
        labelAboutDescription_AP = CreateInfoLabel("labelAboutDescription_AP", "Назначение",
            "Учёт преподавателей, учебных дисциплин, кафедр и аудиторий. Ввод, поиск, фильтрация, сортировка, статистика и диаграммы.");
        labelAboutDeveloper_AP = CreateInfoLabel("labelAboutDeveloper_AP", "Учебный проект",
            "Tyuiu.SprintAP.Sprint7 · проект Project.V3\r\nВыполнил: " + AppInfo_AP.StudentName + " · группа " + AppInfo_AP.StudentGroup);
        labelAboutSupervisor_AP = CreateInfoLabel("labelAboutSupervisor_AP", "Руководитель",
            "Пряхина Елена Николаевна");
        labelAboutTech_AP = CreateInfoLabel("labelAboutTech_AP", "Технологии",
            ".NET 8 · Windows Forms · библиотека классов Project.V3.Lib · unit-тесты MSTest");
        labelAboutData_AP = CreateInfoLabel("labelAboutData_AP", "Хранение данных",
            "Четыре CSV-файла: teachers.csv, subjects.csv, departments.csv, rooms.csv. Кодировка UTF-8, разделитель «;».");
        labelAboutInitials_AP = CreateInfoLabel("labelAboutInitials_AP", "Соглашение именования",
            "Все визуальные объекты имеют ассоциативные имена с суффиксом _AP. Например: buttonTeacherSave_AP, dataGridViewTeachers_AP.");

        layout.Controls.Add(labelAboutProduct_AP, 0, 0);
        layout.Controls.Add(labelAboutVersion_AP, 0, 1);
        layout.Controls.Add(labelAboutDescription_AP, 0, 2);
        layout.Controls.Add(labelAboutDeveloper_AP, 0, 3);
        layout.Controls.Add(labelAboutSupervisor_AP, 0, 4);
        layout.Controls.Add(labelAboutTech_AP, 0, 5);
        layout.Controls.Add(labelAboutData_AP, 0, 6);
        layout.Controls.Add(labelAboutInitials_AP, 0, 7);

        var note = new Label
        {
            Name = "labelAboutFooterNote_AP",
            Text = "Приложение создано в учебных целях. Перед завершением работы сохраните изменения.",
            ForeColor = ThemePalette_AP.TextMuted,
            Font = ThemePalette_AP.CreateFont(8.5F),
            AutoSize = true,
            Margin = new Padding(0, 12, 0, 0)
        };
        layout.Controls.Add(note, 0, 8);
        content.Controls.Add(layout);

        var footer = new Panel
        {
            Name = "panelAboutFooter_AP",
            Dock = DockStyle.Bottom,
            Height = 58,
            BackColor = ThemePalette_AP.WindowBackground,
            Padding = new Padding(24, 10, 24, 12)
        };
        buttonCloseAbout_AP = new Button
        {
            Name = "buttonCloseAbout_AP",
            Text = "Закрыть",
            Width = 110,
            Height = 34,
            Dock = DockStyle.Right,
            DialogResult = DialogResult.OK
        };
        ThemePalette_AP.StylePrimaryButton(buttonCloseAbout_AP);
        footer.Controls.Add(buttonCloseAbout_AP);

        var body = new Panel
        {
            Name = "panelAboutBody_AP",
            Dock = DockStyle.Fill,
            BackColor = ThemePalette_AP.WindowBackground,
            Padding = new Padding(0, 0, 0, 0)
        };
        body.Controls.Add(content);
        body.Controls.Add(footer);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = ThemePalette_AP.WindowBackground;
        ClientSize = new Size(680, 720);
        Controls.Add(body);
        Controls.Add(header);
        Font = ThemePalette_AP.CreateFont(9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AboutForm_AP";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "О программе — " + AppInfo_AP.UniversityDisplayName;
        AcceptButton = buttonCloseAbout_AP;
        CancelButton = buttonCloseAbout_AP;
    }

    private static Label CreateInfoLabel(string name, string caption, string value) => new()
    {
        Name = name,
        Text = caption + "\r\n" + value,
        AutoSize = true,
        MaximumSize = new Size(590, 0),
        Font = ThemePalette_AP.CreateFont(9F),
        ForeColor = ThemePalette_AP.TextPrimary,
        Margin = new Padding(0, 0, 0, 10)
    };
}
