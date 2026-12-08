using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using Project.V3.Controls;
using Project.V3.Lib.Analytics;
using Project.V3.Lib.Models;

namespace Project.V3.Forms;

/// <summary>Окно диаграммы с переключателем разреза и таблицей значений.</summary>
public sealed class ChartForm_AP : Form
{
    private readonly UniversityData _data;
    private readonly ToolTip toolTipChart_AP = new();

    private ComboBox comboBoxChartType_AP = null!;
    private Label labelChartDescription_AP = null!;
    private HistogramControl_AP histogramChart_AP = null!;
    private DataGridView dataGridViewChartValues_AP = null!;
    private Label labelChartFooter_AP = null!;
    private Button buttonChartSaveImage_AP = null!;
    private Button buttonChartClose_AP = null!;

    public ChartForm_AP(UniversityData data)
    {
        _data = (data ?? throw new ArgumentNullException(nameof(data))).Clone();
        InitializeComponent();
        RefreshChart();
    }

    private void InitializeComponent()
    {
        var header = CreateHeader();

        var root = new TableLayoutPanel
        {
            Name = "tableLayoutChartRoot_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = ThemePalette_AP.WindowBackground,
            Padding = new Padding(18, 14, 18, 10)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));

        var filterCard = new CardPanel_AP
        {
            Name = "cardChartFilters_AP",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 10),
            Padding = new Padding(2)
        };
        var filterFlow = new FlowLayoutPanel
        {
            Name = "flowLayoutChartFilters_AP",
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.White,
            Padding = new Padding(12, 10, 10, 8)
        };
        var typeCaption = new Label
        {
            Name = "labelChartTypeCaption_AP",
            Text = "Разрез данных",
            AutoSize = true,
            Font = ThemePalette_AP.CreateFont(8.75F, FontStyle.Bold),
            ForeColor = ThemePalette_AP.TextSecondary,
            Margin = new Padding(0, 9, 8, 0)
        };
        comboBoxChartType_AP = new ComboBox
        {
            Name = "comboBoxChartType_AP",
            Width = 330,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Standard,
            IntegralHeight = false,
            Font = ThemePalette_AP.CreateFont(9F),
            Margin = new Padding(0, 3, 18, 0)
        };
        comboBoxChartType_AP.Items.AddRange(new object[]
        {
            new ChartOption_AP(ChartMetric.TeachersByDepartment, "Преподаватели по кафедрам", "чел."),
            new ChartOption_AP(ChartMetric.SubjectHours, "Учебные часы по дисциплинам", "ч"),
            new ChartOption_AP(ChartMetric.TeachersByPosition, "Преподаватели по должностям", "чел."),
            new ChartOption_AP(ChartMetric.RoomCapacity, "Вместимость аудиторий", "мест")
        });
        comboBoxChartType_AP.SelectedIndex = 0;
        comboBoxChartType_AP.SelectedIndexChanged += comboBoxChartType_AP_SelectedIndexChanged;
        toolTipChart_AP.SetToolTip(comboBoxChartType_AP, "Выберите разрез данных для гистограммы и таблицы значений.");
        labelChartDescription_AP = new Label
        {
            Name = "labelChartDescription_AP",
            Text = "Горизонтальные полосы: чем длиннее полоса, тем больше значение.",
            AutoSize = true,
            Font = ThemePalette_AP.CreateFont(8.5F),
            ForeColor = ThemePalette_AP.TextMuted,
            Margin = new Padding(0, 9, 0, 0)
        };
        filterFlow.Controls.Add(typeCaption);
        filterFlow.Controls.Add(comboBoxChartType_AP);
        filterFlow.Controls.Add(labelChartDescription_AP);
        filterCard.Controls.Add(filterFlow);

        var split = new SplitContainer
        {
            Name = "splitContainerChart_AP",
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            FixedPanel = FixedPanel.Panel2,
            SplitterWidth = 8,
            BackColor = ThemePalette_AP.WindowBackground,
            Margin = Padding.Empty
        };

        var chartCard = new CardPanel_AP
        {
            Name = "cardChartPlot_AP",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(1),
            Margin = Padding.Empty
        };
        histogramChart_AP = new HistogramControl_AP
        {
            Name = "histogramChart_AP",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            AccessibleName = "Гистограмма показателей " + AppInfo_AP.UniversityShortName
        };
        toolTipChart_AP.SetToolTip(histogramChart_AP,
            "Наведите курсор на строку, чтобы увидеть точное значение. Значения также доступны в таблице справа.");
        chartCard.Controls.Add(histogramChart_AP);
        split.Panel1.Controls.Add(chartCard);
        split.Panel2.Padding = new Padding(10, 0, 0, 0);

        var tableCard = new CardPanel_AP
        {
            Name = "cardChartTable_AP",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(1),
            Margin = Padding.Empty
        };
        var tableTitle = new Label
        {
            Name = "labelChartTableTitle_AP",
            Text = "Таблица значений",
            Dock = DockStyle.Top,
            Height = 38,
            Font = ThemePalette_AP.CreateFont(10F, FontStyle.Bold),
            ForeColor = ThemePalette_AP.TextPrimary,
            Padding = new Padding(12, 0, 8, 0),
            TextAlign = ContentAlignment.MiddleLeft
        };
        dataGridViewChartValues_AP = new DataGridView
        {
            Name = "dataGridViewChartValues_AP",
            Dock = DockStyle.Fill,
            AccessibleName = "Таблица значений диаграммы"
        };
        ThemePalette_AP.StyleGrid(dataGridViewChartValues_AP);
        dataGridViewChartValues_AP.RowTemplate.Height = 29;
        dataGridViewChartValues_AP.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colChartCategory_AP",
            HeaderText = "Категория",
            DataPropertyName = nameof(ChartTableRow_AP.Category),
            MinimumWidth = 120,
            FillWeight = 78,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
        dataGridViewChartValues_AP.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colChartValue_AP",
            HeaderText = "Значение",
            DataPropertyName = nameof(ChartTableRow_AP.Value),
            MinimumWidth = 78,
            FillWeight = 22,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        tableCard.Controls.Add(dataGridViewChartValues_AP);
        tableCard.Controls.Add(tableTitle);
        split.Panel2.Controls.Add(tableCard);

        var footer = new TableLayoutPanel
        {
            Name = "tableLayoutChartFooter_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 8, 0, 0)
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        labelChartFooter_AP = new Label
        {
            Name = "labelChartFooter_AP",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = ThemePalette_AP.TextMuted,
            Font = ThemePalette_AP.CreateFont(8.5F)
        };
        var buttonFlow = new FlowLayoutPanel
        {
            Name = "flowLayoutChartButtons_AP",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty
        };
        buttonChartSaveImage_AP = new Button
        {
            Name = "buttonChartSaveImage_AP",
            Text = "Сохранить PNG",
            Width = 135,
            Height = 34,
            Margin = new Padding(0, 0, 8, 0)
        };
        ThemePalette_AP.StyleSecondaryButton(buttonChartSaveImage_AP);
        buttonChartSaveImage_AP.Click += buttonChartSaveImage_AP_Click;
        toolTipChart_AP.SetToolTip(buttonChartSaveImage_AP, "Сохранить текущую диаграмму в файл PNG.");
        buttonChartClose_AP = new Button
        {
            Name = "buttonChartClose_AP",
            Text = "Закрыть",
            Width = 100,
            Height = 34,
            DialogResult = DialogResult.OK
        };
        ThemePalette_AP.StylePrimaryButton(buttonChartClose_AP);
        toolTipChart_AP.SetToolTip(buttonChartClose_AP, "Закрыть окно диаграммы.");
        buttonFlow.Controls.Add(buttonChartSaveImage_AP);
        buttonFlow.Controls.Add(buttonChartClose_AP);
        footer.Controls.Add(labelChartFooter_AP, 0, 0);
        footer.Controls.Add(buttonFlow, 1, 0);

        root.Controls.Add(filterCard, 0, 0);
        root.Controls.Add(split, 0, 1);
        root.Controls.Add(footer, 0, 2);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = ThemePalette_AP.WindowBackground;
        ClientSize = new Size(1080, 640);
        Controls.Add(root);
        Controls.Add(header);
        Font = ThemePalette_AP.CreateFont(9F);
        MinimumSize = new Size(940, 560);
        Name = "ChartForm_AP";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Диаграмма — " + AppInfo_AP.UniversityDisplayName;
        CancelButton = buttonChartClose_AP;
        Shown += (_, _) => AdjustChartSplit();
    }

    private void AdjustChartSplit()
    {
        var split = Controls.Find("splitContainerChart_AP", searchAllChildren: true)
            .OfType<SplitContainer>()
            .FirstOrDefault();
        if (split is null || split.Width <= 0)
        {
            return;
        }

        const int minimumPlotWidth = 520;
        const int minimumTableWidth = 280;
        var available = split.Width - split.SplitterWidth;
        if (available < minimumPlotWidth + minimumTableWidth + 12)
        {
            return;
        }

        var distance = Math.Clamp(available - 340, minimumPlotWidth, available - minimumTableWidth);
        try
        {
            split.Panel1MinSize = 0;
            split.Panel2MinSize = 0;
            split.SplitterDistance = distance;
            split.Panel1MinSize = minimumPlotWidth;
            split.Panel2MinSize = minimumTableWidth;
        }
        catch (InvalidOperationException)
        {
            // Окно ещё не получило итоговый размер.
        }
    }

    private static Panel CreateHeader()
    {
        var header = new Panel
        {
            Name = "panelChartHeader_AP",
            Dock = DockStyle.Top,
            Height = 78,
            BackColor = ThemePalette_AP.Navy
        };
        var title = new Label
        {
            Name = "labelChartTitle_AP",
            Text = "Диаграмма показателей · " + AppInfo_AP.UniversityShortName,
            ForeColor = Color.White,
            Font = ThemePalette_AP.CreateFont(18F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 12)
        };
        var subtitle = new Label
        {
            Name = "labelChartSubtitle_AP",
            Text = "Сравнение категорий по величине · " + AppInfo_AP.EnglishName,
            ForeColor = Color.FromArgb(194, 214, 238),
            Font = ThemePalette_AP.CreateFont(9F),
            AutoSize = true,
            Location = new Point(26, 46)
        };
        var accent = new Panel
        {
            Name = "panelChartHeaderAccent_AP",
            Dock = DockStyle.Bottom,
            Height = 3,
            BackColor = ThemePalette_AP.Accent
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        header.Controls.Add(accent);
        return header;
    }

    private void RefreshChart()
    {
        if (comboBoxChartType_AP.SelectedItem is not ChartOption_AP option)
        {
            return;
        }

        var series = UniversityAnalytics.BuildChartSeries(_data, option.Metric);
        histogramChart_AP.SetData(series, GetChartTitle(option.Metric), option.Suffix);
        dataGridViewChartValues_AP.DataSource = series
            .Select(point => new ChartTableRow_AP(
                point.Label,
                FormatValue(point.Value) + " " + option.Suffix))
            .ToList();

        var total = series.Sum(point => point.Value);
        labelChartFooter_AP.Text =
            $"Категорий: {series.Count} · сумма: {FormatValue(total)} {option.Suffix} · данные текущего набора";
        labelChartDescription_AP.Text = option.Metric switch
        {
            ChartMetric.TeachersByDepartment => "Количество преподавателей на каждой кафедре.",
            ChartMetric.SubjectHours => "Учебная нагрузка в часах по каждой дисциплине.",
            ChartMetric.TeachersByPosition => "Распределение преподавателей по должностям.",
            _ => "Вместимость каждой аудитории в местах."
        };
    }

    private static string GetChartTitle(ChartMetric metric) => metric switch
    {
        ChartMetric.TeachersByDepartment => "Преподаватели по кафедрам",
        ChartMetric.SubjectHours => "Учебные часы по дисциплинам",
        ChartMetric.TeachersByPosition => "Преподаватели по должностям",
        _ => "Вместимость аудиторий"
    };

    private static string FormatValue(double value) =>
        Math.Abs(value - Math.Round(value)) < 0.0001
            ? Math.Round(value).ToString("N0", CultureInfo.CurrentCulture)
            : value.ToString("N1", CultureInfo.CurrentCulture);

    private void comboBoxChartType_AP_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RefreshChart();
    }

    private void buttonChartSaveImage_AP_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Сохранить диаграмму",
            Filter = "PNG-изображение (*.png)|*.png",
            DefaultExt = "png",
            AddExtension = true,
            FileName = "university-chart.png"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var bitmap = new Bitmap(histogramChart_AP.Width, histogramChart_AP.Height);
            histogramChart_AP.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
            bitmap.Save(dialog.FileName, ImageFormat.Png);
            labelChartFooter_AP.Text = "Диаграмма сохранена: " + Path.GetFileName(dialog.FileName);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ExternalException)
        {
            MessageBox.Show(
                this,
                "Не удалось сохранить изображение:\n\n" + exception.Message,
                "Сохранение диаграммы",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            toolTipChart_AP.Dispose();
        }

        base.Dispose(disposing);
    }

    private sealed record ChartOption_AP(ChartMetric Metric, string Text, string Suffix)
    {
        public override string ToString() => Text;
    }

    private sealed record ChartTableRow_AP(string Category, string Value);
}
