using System.Globalization;
using Project.V3.Lib.Analytics;
using Project.V3.Lib.Models;

namespace Project.V3.Forms;

/// <summary>Сводная статистика университета.</summary>
public sealed class StatisticsForm_AP : Form
{
    private readonly UniversityData _data;
    private readonly UniversityStatistics _statistics;
    private readonly ToolTip toolTipStatistics_AP = new();

    private Label labelStatisticsTeacherValue_AP = null!;
    private Label labelStatisticsSubjectValue_AP = null!;
    private Label labelStatisticsDepartmentValue_AP = null!;
    private Label labelStatisticsRoomValue_AP = null!;
    private Label labelStatisticsHoursCountValue_AP = null!;
    private Label labelStatisticsHoursSumValue_AP = null!;
    private Label labelStatisticsHoursAverageValue_AP = null!;
    private Label labelStatisticsHoursMinValue_AP = null!;
    private Label labelStatisticsHoursMaxValue_AP = null!;
    private Label labelStatisticsCapacityCountValue_AP = null!;
    private Label labelStatisticsCapacitySumValue_AP = null!;
    private Label labelStatisticsCapacityAverageValue_AP = null!;
    private Label labelStatisticsCapacityMinValue_AP = null!;
    private Label labelStatisticsCapacityMaxValue_AP = null!;
    private Label labelStatisticsNoDepartmentValue_AP = null!;
    private Label labelStatisticsNoHeadValue_AP = null!;
    private Label labelStatisticsAverageStaffValue_AP = null!;
    private Label labelStatisticsGenerated_AP = null!;
    private Button buttonStatisticsOpenChart_AP = null!;
    private Button buttonStatisticsClose_AP = null!;

    public StatisticsForm_AP(UniversityData data)
    {
        _data = (data ?? throw new ArgumentNullException(nameof(data))).Clone();
        _statistics = UniversityStatistics.Calculate(_data);
        InitializeComponent();
        FillValues();
    }

    private void InitializeComponent()
    {
        var header = CreateHeader();

        var root = new TableLayoutPanel
        {
            Name = "tableLayoutStatisticsRoot_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = ThemePalette_AP.WindowBackground,
            Padding = new Padding(18, 16, 18, 12)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

        var kpiRow = new TableLayoutPanel
        {
            Name = "tableLayoutStatisticsKpi_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = Padding.Empty
        };
        for (var index = 0; index < 4; index++)
        {
            kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }

        labelStatisticsTeacherValue_AP = CreateKpiCard(kpiRow, 0, "cardStatisticsTeachers_AP",
            "Преподаватели", "labelStatisticsTeacherValue_AP");
        labelStatisticsSubjectValue_AP = CreateKpiCard(kpiRow, 1, "cardStatisticsSubjects_AP",
            "Дисциплины", "labelStatisticsSubjectValue_AP");
        labelStatisticsDepartmentValue_AP = CreateKpiCard(kpiRow, 2, "cardStatisticsDepartments_AP",
            "Кафедры", "labelStatisticsDepartmentValue_AP");
        labelStatisticsRoomValue_AP = CreateKpiCard(kpiRow, 3, "cardStatisticsRooms_AP",
            "Аудитории", "labelStatisticsRoomValue_AP");

        var detailRow = new TableLayoutPanel
        {
            Name = "tableLayoutStatisticsDetails_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0, 12, 0, 0)
        };
        detailRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        detailRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        detailRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

        var hoursCard = CreateDetailCard("cardStatisticsHours_AP", "Часы дисциплин", out var hoursContent);
        var hoursGrid = CreateMetricGrid("tableLayoutStatisticsHours_AP", hoursContent, 5);
        labelStatisticsHoursCountValue_AP = AddMetricRow(hoursGrid, 0, "Количество дисциплин", "labelStatisticsHoursCountCaption_AP",
            "labelStatisticsHoursCountValue_AP");
        labelStatisticsHoursSumValue_AP = AddMetricRow(hoursGrid, 1, "Сумма часов", "labelStatisticsHoursSumCaption_AP",
            "labelStatisticsHoursSumValue_AP");
        labelStatisticsHoursAverageValue_AP = AddMetricRow(hoursGrid, 2, "Среднее значение", "labelStatisticsHoursAverageCaption_AP",
            "labelStatisticsHoursAverageValue_AP");
        labelStatisticsHoursMinValue_AP = AddMetricRow(hoursGrid, 3, "Минимум", "labelStatisticsHoursMinCaption_AP",
            "labelStatisticsHoursMinValue_AP");
        labelStatisticsHoursMaxValue_AP = AddMetricRow(hoursGrid, 4, "Максимум", "labelStatisticsHoursMaxCaption_AP",
            "labelStatisticsHoursMaxValue_AP");
        AddFootnote(hoursContent, "labelStatisticsHoursFootnote_AP", "Учитываются все дисциплины учебного плана.");
        detailRow.Controls.Add(hoursCard, 0, 0);

        var capacityCard = CreateDetailCard("cardStatisticsCapacity_AP", "Вместимость аудиторий", out var capacityContent);
        var capacityGrid = CreateMetricGrid("tableLayoutStatisticsCapacity_AP", capacityContent, 5);
        labelStatisticsCapacityCountValue_AP = AddMetricRow(capacityGrid, 0, "Количество аудиторий", "labelStatisticsCapacityCountCaption_AP",
            "labelStatisticsCapacityCountValue_AP");
        labelStatisticsCapacitySumValue_AP = AddMetricRow(capacityGrid, 1, "Суммарная вместимость", "labelStatisticsCapacitySumCaption_AP",
            "labelStatisticsCapacitySumValue_AP");
        labelStatisticsCapacityAverageValue_AP = AddMetricRow(capacityGrid, 2, "Средняя вместимость", "labelStatisticsCapacityAverageCaption_AP",
            "labelStatisticsCapacityAverageValue_AP");
        labelStatisticsCapacityMinValue_AP = AddMetricRow(capacityGrid, 3, "Минимум", "labelStatisticsCapacityMinCaption_AP",
            "labelStatisticsCapacityMinValue_AP");
        labelStatisticsCapacityMaxValue_AP = AddMetricRow(capacityGrid, 4, "Максимум", "labelStatisticsCapacityMaxCaption_AP",
            "labelStatisticsCapacityMaxValue_AP");
        AddFootnote(capacityContent, "labelStatisticsCapacityFootnote_AP", "Мест в аудиториях, указанных в справочнике.");
        detailRow.Controls.Add(capacityCard, 1, 0);

        var extraCard = CreateDetailCard("cardStatisticsIntegrity_AP", "Качество данных", out var extraContent);
        var extraGrid = CreateMetricGrid("tableLayoutStatisticsIntegrity_AP", extraContent, 3);
        labelStatisticsNoDepartmentValue_AP = AddMetricRow(extraGrid, 0, "Без кафедры", "labelStatisticsNoDepartmentCaption_AP",
            "labelStatisticsNoDepartmentValue_AP");
        labelStatisticsNoHeadValue_AP = AddMetricRow(extraGrid, 1, "Кафедр без заведующего", "labelStatisticsNoHeadCaption_AP",
            "labelStatisticsNoHeadValue_AP");
        labelStatisticsAverageStaffValue_AP = AddMetricRow(extraGrid, 2, "Преподавателей на кафедру", "labelStatisticsAverageStaffCaption_AP",
            "labelStatisticsAverageStaffValue_AP");
        AddFootnote(extraContent, "labelStatisticsIntegrityFootnote_AP",
            "Показатели помогают заметить неполные или несвязанные записи.");
        detailRow.Controls.Add(extraCard, 2, 0);

        var footer = new TableLayoutPanel
        {
            Name = "tableLayoutStatisticsFooter_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 8, 0, 0)
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        labelStatisticsGenerated_AP = new Label
        {
            Name = "labelStatisticsGenerated_AP",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = ThemePalette_AP.TextMuted,
            Font = ThemePalette_AP.CreateFont(8.5F)
        };

        var buttonFlow = new FlowLayoutPanel
        {
            Name = "flowLayoutStatisticsButtons_AP",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        buttonStatisticsOpenChart_AP = new Button
        {
            Name = "buttonStatisticsOpenChart_AP",
            Text = "Построить диаграмму",
            Width = 165,
            Height = 34,
            Margin = new Padding(0, 0, 8, 0)
        };
        ThemePalette_AP.StylePrimaryButton(buttonStatisticsOpenChart_AP);
        buttonStatisticsClose_AP = new Button
        {
            Name = "buttonStatisticsClose_AP",
            Text = "Закрыть",
            Width = 100,
            Height = 34,
            DialogResult = DialogResult.OK
        };
        ThemePalette_AP.StyleSecondaryButton(buttonStatisticsClose_AP);
        buttonStatisticsOpenChart_AP.Click += buttonStatisticsOpenChart_AP_Click;
        toolTipStatistics_AP.SetToolTip(buttonStatisticsOpenChart_AP,
            "Открыть гистограмму по текущему набору данных.");
        toolTipStatistics_AP.SetToolTip(buttonStatisticsClose_AP, "Закрыть окно статистики.");
        buttonFlow.Controls.Add(buttonStatisticsOpenChart_AP);
        buttonFlow.Controls.Add(buttonStatisticsClose_AP);
        footer.Controls.Add(labelStatisticsGenerated_AP, 0, 0);
        footer.Controls.Add(buttonFlow, 1, 0);

        root.Controls.Add(kpiRow, 0, 0);
        root.Controls.Add(detailRow, 0, 1);
        root.Controls.Add(footer, 0, 2);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = ThemePalette_AP.WindowBackground;
        ClientSize = new Size(1000, 660);
        Controls.Add(root);
        Controls.Add(header);
        Font = ThemePalette_AP.CreateFont(9F);
        MinimumSize = new Size(900, 580);
        Name = "StatisticsForm_AP";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Статистика — " + AppInfo_AP.UniversityDisplayName;
        AcceptButton = buttonStatisticsOpenChart_AP;
        CancelButton = buttonStatisticsClose_AP;
    }

    private static Panel CreateHeader()
    {
        var header = new Panel
        {
            Name = "panelStatisticsHeader_AP",
            Dock = DockStyle.Top,
            Height = 82,
            BackColor = ThemePalette_AP.Navy
        };
        var title = new Label
        {
            Name = "labelStatisticsTitle_AP",
            Text = "Статистика " + AppInfo_AP.UniversityShortName + " (" + AppInfo_AP.EnglishName + ")",
            ForeColor = Color.White,
            Font = ThemePalette_AP.CreateFont(18F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 13)
        };
        var subtitle = new Label
        {
            Name = "labelStatisticsSubtitle_AP",
            Text = "Ключевые показатели по текущему набору данных",
            ForeColor = Color.FromArgb(194, 214, 238),
            Font = ThemePalette_AP.CreateFont(9F),
            AutoSize = true,
            Location = new Point(26, 48)
        };
        var accent = new Panel
        {
            Name = "panelStatisticsHeaderAccent_AP",
            Dock = DockStyle.Bottom,
            Height = 3,
            BackColor = ThemePalette_AP.Accent
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        header.Controls.Add(accent);
        return header;
    }

    private static Label CreateKpiCard(TableLayoutPanel row, int column, string cardName, string caption, string valueName)
    {
        var card = new CardPanel_AP
        {
            Name = cardName,
            Dock = DockStyle.Fill,
            Margin = new Padding(column == 0 ? 0 : 6, 0, column == 3 ? 0 : 6, 0),
            Padding = new Padding(16, 12, 16, 12)
        };
        var layout = new TableLayoutPanel
        {
            Name = cardName.Replace("_AP", string.Empty, StringComparison.Ordinal) + "Layout_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.White,
            Margin = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));

        var value = new Label
        {
            Name = valueName,
            Dock = DockStyle.Fill,
            Text = "0",
            Font = ThemePalette_AP.CreateFont(25F, FontStyle.Bold),
            ForeColor = ThemePalette_AP.AccentDark,
            TextAlign = ContentAlignment.BottomLeft,
            Margin = Padding.Empty
        };
        var captionLabel = new Label
        {
            Name = cardName.Replace("_AP", string.Empty, StringComparison.Ordinal) + "Caption_AP",
            Dock = DockStyle.Fill,
            Text = caption,
            Font = ThemePalette_AP.CreateFont(9F),
            ForeColor = ThemePalette_AP.TextSecondary,
            TextAlign = ContentAlignment.TopLeft,
            Margin = Padding.Empty
        };
        layout.Controls.Add(value, 0, 0);
        layout.Controls.Add(captionLabel, 0, 1);
        card.Controls.Add(layout);
        row.Controls.Add(card, column, 0);
        return value;
    }

    private static CardPanel_AP CreateDetailCard(string name, string title, out TableLayoutPanel contentLayout)
    {
        var card = new CardPanel_AP
        {
            Name = name,
            Dock = DockStyle.Fill,
            Margin = new Padding(name.Contains("Hours", StringComparison.Ordinal) ? 0 : 6, 0,
                name.Contains("Integrity", StringComparison.Ordinal) ? 0 : 6, 0),
            Padding = new Padding(16, 14, 16, 12)
        };

        contentLayout = new TableLayoutPanel
        {
            Name = name.Replace("_AP", string.Empty, StringComparison.Ordinal) + "Layout_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

        var titleLabel = new Label
        {
            Name = name.Replace("_AP", string.Empty, StringComparison.Ordinal) + "Title_AP",
            Text = title,
            Dock = DockStyle.Fill,
            Font = ThemePalette_AP.CreateFont(11F, FontStyle.Bold),
            ForeColor = ThemePalette_AP.TextPrimary,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty
        };
        contentLayout.Controls.Add(titleLabel, 0, 0);
        card.Controls.Add(contentLayout);
        return card;
    }

    private static TableLayoutPanel CreateMetricGrid(string name, TableLayoutPanel parent, int rowCount)
    {
        var layout = new TableLayoutPanel
        {
            Name = name,
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = rowCount,
            BackColor = Color.White,
            Margin = Padding.Empty,
            Padding = new Padding(0, 8, 0, 0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        for (var row = 0; row < rowCount; row++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rowCount));
        }

        parent.Controls.Add(layout, 0, 1);
        return layout;
    }

    private static Label AddMetricRow(
        TableLayoutPanel layout,
        int rowIndex,
        string caption,
        string captionName,
        string valueName)
    {
        var captionLabel = new Label
        {
            Name = captionName,
            Text = caption,
            Dock = DockStyle.Fill,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = ThemePalette_AP.TextSecondary,
            Font = ThemePalette_AP.CreateFont(8.75F),
            Margin = Padding.Empty
        };
        var value = new Label
        {
            Name = valueName,
            Text = "0",
            Dock = DockStyle.Fill,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = ThemePalette_AP.TextPrimary,
            Font = ThemePalette_AP.CreateFont(9.25F, FontStyle.Bold),
            Margin = new Padding(8, 0, 0, 0)
        };
        layout.Controls.Add(captionLabel, 0, rowIndex);
        layout.Controls.Add(value, 1, rowIndex);
        return value;
    }

    private static void AddFootnote(TableLayoutPanel parent, string name, string text)
    {
        var footnote = new Label
        {
            Name = name,
            Text = text,
            Dock = DockStyle.Fill,
            ForeColor = ThemePalette_AP.TextMuted,
            Font = ThemePalette_AP.CreateFont(8F),
            Padding = new Padding(0, 6, 0, 0),
            TextAlign = ContentAlignment.TopLeft,
            Margin = Padding.Empty
        };
        parent.Controls.Add(footnote, 0, 2);
    }

    private void FillValues()
    {
        labelStatisticsTeacherValue_AP.Text = _statistics.TeacherCount.ToString("N0", CultureInfo.CurrentCulture);
        labelStatisticsSubjectValue_AP.Text = _statistics.SubjectCount.ToString("N0", CultureInfo.CurrentCulture);
        labelStatisticsDepartmentValue_AP.Text = _statistics.DepartmentCount.ToString("N0", CultureInfo.CurrentCulture);
        labelStatisticsRoomValue_AP.Text = _statistics.RoomCount.ToString("N0", CultureInfo.CurrentCulture);

        FillNumeric(
            _statistics.SubjectHours,
            labelStatisticsHoursCountValue_AP,
            labelStatisticsHoursSumValue_AP,
            labelStatisticsHoursAverageValue_AP,
            labelStatisticsHoursMinValue_AP,
            labelStatisticsHoursMaxValue_AP);

        FillNumeric(
            _statistics.RoomCapacity,
            labelStatisticsCapacityCountValue_AP,
            labelStatisticsCapacitySumValue_AP,
            labelStatisticsCapacityAverageValue_AP,
            labelStatisticsCapacityMinValue_AP,
            labelStatisticsCapacityMaxValue_AP);

        labelStatisticsNoDepartmentValue_AP.Text = _statistics.TeacherWithoutDepartmentCount.ToString("N0", CultureInfo.CurrentCulture);
        labelStatisticsNoHeadValue_AP.Text = _statistics.DepartmentsWithoutHeadCount.ToString("N0", CultureInfo.CurrentCulture);
        var average = _statistics.DepartmentCount == 0
            ? 0
            : (double)_statistics.TeacherCount / _statistics.DepartmentCount;
        labelStatisticsAverageStaffValue_AP.Text = average.ToString("N1", CultureInfo.CurrentCulture);
        labelStatisticsGenerated_AP.Text =
            $"Снимок данных: {DateTime.Now:dd.MM.yyyy HH:mm} · источник: {(_data.Teachers.Count > 0 ? "текущий набор" : "нет данных")}";
    }

    private static void FillNumeric(
        NumericStatistics statistics,
        Label count,
        Label sum,
        Label average,
        Label min,
        Label max)
    {
        count.Text = statistics.Count.ToString("N0", CultureInfo.CurrentCulture);
        sum.Text = statistics.Sum.ToString("N0", CultureInfo.CurrentCulture);
        average.Text = statistics.Average.ToString("N1", CultureInfo.CurrentCulture);
        min.Text = statistics.Min.ToString("N0", CultureInfo.CurrentCulture);
        max.Text = statistics.Max.ToString("N0", CultureInfo.CurrentCulture);
    }

    private void buttonStatisticsOpenChart_AP_Click(object? sender, EventArgs e)
    {
        using var form = new ChartForm_AP(_data);
        form.ShowDialog(this);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            toolTipStatistics_AP.Dispose();
        }

        base.Dispose(disposing);
    }
}
