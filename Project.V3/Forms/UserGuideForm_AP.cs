namespace Project.V3.Forms;

/// <summary>Краткое руководство пользователя.</summary>
public sealed class UserGuideForm_AP : Form
{
    private RichTextBox richTextBoxGuide_AP = null!;
    private Button buttonCloseGuide_AP = null!;
    private Label labelGuideFooter_AP = null!;

    public UserGuideForm_AP()
    {
        InitializeComponent();
        BuildGuide();
        richTextBoxGuide_AP.SelectionStart = 0;
        richTextBoxGuide_AP.SelectionLength = 0;
        richTextBoxGuide_AP.ScrollToCaret();
    }

    private void InitializeComponent()
    {
        var header = new Panel
        {
            Name = "panelGuideHeader_AP",
            Dock = DockStyle.Top,
            Height = 96,
        BackColor = ThemePalette_AP.Navy
        };
        var title = new Label
        {
            Name = "labelGuideTitle_AP",
            Text = "Краткое руководство пользователя",
            ForeColor = Color.White,
            Font = ThemePalette_AP.CreateFont(18F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 16)
        };
        var subtitle = new Label
        {
            Name = "labelGuideSubtitle_AP",
            Text = AppInfo_AP.ProductNameWithBrand + ": работа с преподавателями, дисциплинами, кафедрами и аудиториями",
            ForeColor = Color.FromArgb(194, 214, 238),
            Font = ThemePalette_AP.CreateFont(9.5F),
            AutoSize = true,
            Location = new Point(26, 54)
        };
        var accent = new Panel
        {
            Name = "panelGuideHeaderAccent_AP",
            Dock = DockStyle.Bottom,
            Height = 3,
            BackColor = ThemePalette_AP.Accent
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        header.Controls.Add(accent);

        var contentCard = new CardPanel_AP
        {
            Name = "cardGuideContent_AP",
            Dock = DockStyle.Fill,
            Margin = new Padding(24, 18, 24, 10),
            Padding = new Padding(18, 12, 18, 12)
        };

        richTextBoxGuide_AP = new RichTextBox
        {
            Name = "richTextBoxGuide_AP",
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = ThemePalette_AP.TextPrimary,
            Font = ThemePalette_AP.CreateFont(9.5F),
            DetectUrls = false,
            ScrollBars = RichTextBoxScrollBars.Vertical,
            TabStop = true,
            AccessibleName = "Текст руководства пользователя"
        };
        contentCard.Controls.Add(richTextBoxGuide_AP);

        var footer = new Panel
        {
            Name = "panelGuideFooter_AP",
            Dock = DockStyle.Bottom,
            Height = 58,
            BackColor = ThemePalette_AP.WindowBackground,
            Padding = new Padding(24, 10, 24, 12)
        };
        labelGuideFooter_AP = new Label
        {
            Name = "labelGuideFooter_AP",
            Dock = DockStyle.Fill,
            Text = "Совет: используйте меню «Справка» или клавишу F1 в главном окне.",
            ForeColor = ThemePalette_AP.TextMuted,
            Font = ThemePalette_AP.CreateFont(8.5F),
            TextAlign = ContentAlignment.MiddleLeft
        };
        buttonCloseGuide_AP = new Button
        {
            Name = "buttonCloseGuide_AP",
            Text = "Закрыть",
            Width = 110,
            Height = 34,
            Dock = DockStyle.Right,
            DialogResult = DialogResult.OK
        };
        ThemePalette_AP.StylePrimaryButton(buttonCloseGuide_AP);
        footer.Controls.Add(buttonCloseGuide_AP);
        footer.Controls.Add(labelGuideFooter_AP);

        var body = new Panel
        {
            Name = "panelGuideBody_AP",
            Dock = DockStyle.Fill,
            BackColor = ThemePalette_AP.WindowBackground,
            Padding = Padding.Empty
        };
        body.Controls.Add(contentCard);
        body.Controls.Add(footer);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = ThemePalette_AP.WindowBackground;
        ClientSize = new Size(840, 680);
        Controls.Add(body);
        Controls.Add(header);
        Font = ThemePalette_AP.CreateFont(9F);
        MinimumSize = new Size(720, 520);
        Name = "UserGuideForm_AP";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Руководство пользователя — " + AppInfo_AP.UniversityDisplayName;
        AcceptButton = buttonCloseGuide_AP;
        CancelButton = buttonCloseGuide_AP;
    }

    private void BuildGuide()
    {
        AppendHeading("1. Запуск и хранение данных");
        AppendParagraph(
            "При первом запуске приложение загружает демонстрационный набор из папки Data рядом с исполняемым файлом. " +
            "Если файлы отсутствуют, они создаются автоматически. Все изменения хранятся в четырёх CSV-файлах: " +
            "teachers.csv, subjects.csv, departments.csv и rooms.csv.");
        AppendParagraph(
            "После редактирования записей обязательно выполните «Файл → Сохранить» (Ctrl+S). " +
            "Команда «Сохранить как…» позволяет выбрать другую папку. Путь к текущей папке показан в правой части тёмного заголовка.");

        AppendHeading("2. Работа с таблицей и формой");
        AppendBullet("Выберите строку в таблице — её данные появятся в карточке справа.");
        AppendBullet("Кнопка «Новая» или Ctrl+N открывает пустую карточку. Заполните поля и нажмите «Сохранить» (Ctrl+Enter).");
        AppendBullet("Кнопка «Удалить» удаляет выбранную запись после подтверждения. Связанные сущности защищены от случайного удаления.");
        AppendBullet("Поиск и фильтры расположены над таблицей. Сброс фильтров возвращает полный список.");
        AppendBullet("Щёлкните по заголовку столбца, чтобы отсортировать данные. Повторный щелчок меняет направление сортировки. Текущая сортировка отображается в строке состояния.");

        AppendHeading("3. Ограничения и проверка данных");
        AppendBullet("Номер преподавателя назначается автоматически и должен быть уникальным.");
        AppendBullet("ФИО, адрес, должность, кафедра, дисциплина и аудитория обязательны.");
        AppendBullet("Дисциплина: код уникален, часы — от 1 до 1000, тип контроля выбирается из списка.");
        AppendBullet("Кафедра и аудитория удаляются только при отсутствии связанных преподавателей.");
        AppendBullet("При изменении кода дисциплины, кода кафедры или номера аудитории ссылки в записях преподавателей обновляются автоматически.");

        AppendHeading("4. Статистика и диаграммы");
        AppendParagraph(
            "Команда «Отчёты → Статистика» (Ctrl+1) показывает количество преподавателей, дисциплин, кафедр и аудиторий, " +
            "а также сумму, среднее, минимум и максимум по часам и вместимости.");
        AppendParagraph(
            "Команда «Отчёты → Диаграмма» (Ctrl+2) строит горизонтальную гистограмму. Можно выбрать разрез данных, " +
            "навести курсор на строку для точного значения и увидеть таблицу значений справа. Диаграмму можно сохранить в PNG.");

        AppendHeading("5. Горячие клавиши");
        AppendBullet("Ctrl+O — загрузить данные из папки.");
        AppendBullet("Ctrl+S — сохранить изменения в CSV.");
        AppendBullet("Ctrl+Shift+S — сохранить как…");
        AppendBullet("Ctrl+N — добавить запись в текущем разделе.");
        AppendBullet("Ctrl+Enter — сохранить текущую карточку.");
        AppendBullet("F5 — обновить представления.");
        AppendBullet("Ctrl+1 / Ctrl+2 — статистика / диаграмма.");
        AppendBullet("F1 — это руководство.");

        AppendHeading("6. Возможные сообщения");
        AppendParagraph(
            "При ошибке загрузки CSV приложение не перезаписывает файлы автоматически. Прочитайте сообщение, " +
            "проверьте заголовки и обязательные столбцы, затем повторите загрузку или сохраните данные в другую папку. " +
            "Если запись не проходит проверку, приложение показывает конкретное поле или нарушение связи.");
    }

    private void AppendHeading(string text)
    {
        var start = richTextBoxGuide_AP.TextLength;
        richTextBoxGuide_AP.AppendText(text + Environment.NewLine);
        richTextBoxGuide_AP.Select(start, text.Length);
        richTextBoxGuide_AP.SelectionFont = ThemePalette_AP.CreateFont(12F, FontStyle.Bold);
        richTextBoxGuide_AP.SelectionColor = ThemePalette_AP.Navy;
        richTextBoxGuide_AP.AppendText(Environment.NewLine);
    }

    private void AppendParagraph(string text)
    {
        var start = richTextBoxGuide_AP.TextLength;
        richTextBoxGuide_AP.AppendText(text + Environment.NewLine + Environment.NewLine);
        richTextBoxGuide_AP.Select(start, text.Length);
        richTextBoxGuide_AP.SelectionFont = ThemePalette_AP.CreateFont(9.5F);
        richTextBoxGuide_AP.SelectionColor = ThemePalette_AP.TextPrimary;
    }

    private void AppendBullet(string text)
    {
        var start = richTextBoxGuide_AP.TextLength;
        richTextBoxGuide_AP.AppendText("• " + text + Environment.NewLine);
        richTextBoxGuide_AP.Select(start, text.Length + 2);
        richTextBoxGuide_AP.SelectionFont = ThemePalette_AP.CreateFont(9.5F);
        richTextBoxGuide_AP.SelectionColor = ThemePalette_AP.TextPrimary;
        richTextBoxGuide_AP.SelectionIndent = 12;
    }
}
