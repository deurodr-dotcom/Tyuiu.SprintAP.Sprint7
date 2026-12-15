using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Project.V3.Controls;

namespace Project.V3.Forms;

partial class MainForm_AP
{
    private IContainer components = null!;

    private ToolTip toolTipMain_AP = null!;

    private MenuStrip menuStripMain_AP = null!;
    private ToolStripMenuItem menuItemFile_AP = null!;
    private ToolStripMenuItem menuItemFileLoad_AP = null!;
    private ToolStripMenuItem menuItemFileSave_AP = null!;
    private ToolStripMenuItem menuItemFileSaveAs_AP = null!;
    private ToolStripSeparator menuItemFileSeparator_AP = null!;
    private ToolStripMenuItem menuItemFileExit_AP = null!;
    private ToolStripMenuItem menuItemData_AP = null!;
    private ToolStripMenuItem menuItemAddRecord_AP = null!;
    private ToolStripMenuItem menuItemSaveRecord_AP = null!;
    private ToolStripMenuItem menuItemDeleteRecord_AP = null!;
    private ToolStripMenuItem menuItemClearForm_AP = null!;
    private ToolStripSeparator menuItemDataSeparator_AP = null!;
    private ToolStripMenuItem menuItemRefresh_AP = null!;
    private ToolStripMenuItem menuItemReports_AP = null!;
    private ToolStripMenuItem menuItemStatistics_AP = null!;
    private ToolStripMenuItem menuItemChart_AP = null!;
    private ToolStripMenuItem menuItemHelp_AP = null!;
    private ToolStripMenuItem menuItemUserGuide_AP = null!;
    private ToolStripMenuItem menuItemAbout_AP = null!;

    private ToolStrip toolStripMain_AP = null!;
    private ToolStripButton toolStripButtonLoad_AP = null!;
    private ToolStripButton toolStripButtonSave_AP = null!;
    private ToolStripSeparator toolStripSeparatorFile_AP = null!;
    private ToolStripButton toolStripButtonAdd_AP = null!;
    private ToolStripButton toolStripButtonSaveRecord_AP = null!;
    private ToolStripButton toolStripButtonDelete_AP = null!;
    private ToolStripSeparator toolStripSeparatorEdit_AP = null!;
    private ToolStripButton toolStripButtonRefresh_AP = null!;
    private ToolStripSeparator toolStripSeparatorReports_AP = null!;
    private ToolStripButton toolStripButtonStatistics_AP = null!;
    private ToolStripButton toolStripButtonChart_AP = null!;
    private ToolStripButton toolStripButtonGuide_AP = null!;

    private Panel panelHeader_AP = null!;
    private TableLayoutPanel tableLayoutHeaderRoot_AP = null!;
    private TableLayoutPanel tableLayoutHeaderContent_AP = null!;
    private TableLayoutPanel tableLayoutHeaderText_AP = null!;
    private Label labelHeaderTitle_AP = null!;
    private Label labelHeaderSubtitle_AP = null!;
    private Label labelDataPath_AP = null!;
    private Panel panelHeaderAccent_AP = null!;

    private TabControl tabControlSections_AP = null!;
    private TabPage tabPageTeachers_AP = null!;
    private TabPage tabPageSubjects_AP = null!;
    private TabPage tabPageDepartments_AP = null!;
    private TabPage tabPageRooms_AP = null!;

    private StatusStrip statusStripMain_AP = null!;
    private ToolStripStatusLabel toolStripStatusLabelMessage_AP = null!;
    private ToolStripStatusLabel toolStripStatusLabelSort_AP = null!;
    private ToolStripStatusLabel toolStripStatusLabelCount_AP = null!;

    private TableLayoutPanel tableLayoutTeachersPage_AP = null!;
    private CardPanel_AP cardFiltersTeachers_AP = null!;
    private FlowLayoutPanel flowLayoutTeacherFilters_AP = null!;
    private Label labelTeacherSearchCaption_AP = null!;
    private TextBox textBoxTeacherSearch_AP = null!;
    private Label labelTeacherFilterDepartmentCaption_AP = null!;
    private ComboBox comboBoxTeacherFilterDepartment_AP = null!;
    private Label labelTeacherFilterPositionCaption_AP = null!;
    private ComboBox comboBoxTeacherFilterPosition_AP = null!;
    private Button buttonTeacherResetFilters_AP = null!;
    private SplitContainer splitContainerTeachers_AP = null!;
    private CardPanel_AP panelTeacherGridCard_AP = null!;
    private DataGridView dataGridViewTeachers_AP = null!;
    private CardPanel_AP panelTeacherEditor_AP = null!;
    private TableLayoutPanel tableLayoutTeacherEditor_AP = null!;
    private Label labelTeacherEditorTitle_AP = null!;
    private Label labelTeacherEditorSubtitle_AP = null!;
    private Label labelTeacherNumberCaption_AP = null!;
    private TextBox textBoxTeacherNumber_AP = null!;
    private Label labelTeacherFullNameCaption_AP = null!;
    private TextBox textBoxTeacherFullName_AP = null!;
    private Label labelTeacherAddressCaption_AP = null!;
    private TextBox textBoxTeacherAddress_AP = null!;
    private Label labelTeacherPositionCaption_AP = null!;
    private ComboBox comboBoxTeacherPosition_AP = null!;
    private Label labelTeacherDepartmentCaption_AP = null!;
    private ComboBox comboBoxTeacherDepartment_AP = null!;
    private Label labelTeacherSubjectCaption_AP = null!;
    private ComboBox comboBoxTeacherSubject_AP = null!;
    private Label labelTeacherRoomCaption_AP = null!;
    private ComboBox comboBoxTeacherRoom_AP = null!;
    private Label labelTeacherDetails_AP = null!;
    private FlowLayoutPanel flowLayoutTeacherActions_AP = null!;
    private Button buttonTeacherNew_AP = null!;
    private Button buttonTeacherSave_AP = null!;
    private Button buttonTeacherDelete_AP = null!;
    private Button buttonTeacherClear_AP = null!;
    private Label labelTeacherEditorHint_AP = null!;

    private TableLayoutPanel tableLayoutSubjectsPage_AP = null!;
    private CardPanel_AP cardFiltersSubjects_AP = null!;
    private FlowLayoutPanel flowLayoutSubjectFilters_AP = null!;
    private Label labelSubjectSearchCaption_AP = null!;
    private TextBox textBoxSubjectSearch_AP = null!;
    private Label labelSubjectFilterControlCaption_AP = null!;
    private ComboBox comboBoxSubjectFilterControl_AP = null!;
    private Button buttonSubjectResetFilters_AP = null!;
    private SplitContainer splitContainerSubjects_AP = null!;
    private CardPanel_AP panelSubjectGridCard_AP = null!;
    private DataGridView dataGridViewSubjects_AP = null!;
    private CardPanel_AP panelSubjectEditor_AP = null!;
    private TableLayoutPanel tableLayoutSubjectEditor_AP = null!;
    private Label labelSubjectEditorTitle_AP = null!;
    private Label labelSubjectEditorSubtitle_AP = null!;
    private Label labelSubjectCodeCaption_AP = null!;
    private TextBox textBoxSubjectCode_AP = null!;
    private Label labelSubjectTitleCaption_AP = null!;
    private TextBox textBoxSubjectTitle_AP = null!;
    private Label labelSubjectHoursCaption_AP = null!;
    private NumericUpDown numericUpDownSubjectHours_AP = null!;
    private Label labelSubjectControlCaption_AP = null!;
    private ComboBox comboBoxSubjectControl_AP = null!;
    private Label labelSubjectSectionCaption_AP = null!;
    private TextBox textBoxSubjectSection_AP = null!;
    private Label labelSubjectTeacherCount_AP = null!;
    private FlowLayoutPanel flowLayoutSubjectActions_AP = null!;
    private Button buttonSubjectNew_AP = null!;
    private Button buttonSubjectSave_AP = null!;
    private Button buttonSubjectDelete_AP = null!;
    private Button buttonSubjectClear_AP = null!;
    private Label labelSubjectEditorHint_AP = null!;

    private TableLayoutPanel tableLayoutDepartmentsPage_AP = null!;
    private CardPanel_AP cardFiltersDepartments_AP = null!;
    private FlowLayoutPanel flowLayoutDepartmentFilters_AP = null!;
    private Label labelDepartmentSearchCaption_AP = null!;
    private TextBox textBoxDepartmentSearch_AP = null!;
    private Button buttonDepartmentResetFilters_AP = null!;
    private SplitContainer splitContainerDepartments_AP = null!;
    private CardPanel_AP panelDepartmentGridCard_AP = null!;
    private DataGridView dataGridViewDepartments_AP = null!;
    private CardPanel_AP panelDepartmentEditor_AP = null!;
    private TableLayoutPanel tableLayoutDepartmentEditor_AP = null!;
    private Label labelDepartmentEditorTitle_AP = null!;
    private Label labelDepartmentEditorSubtitle_AP = null!;
    private Label labelDepartmentCodeCaption_AP = null!;
    private TextBox textBoxDepartmentCode_AP = null!;
    private Label labelDepartmentNameCaption_AP = null!;
    private TextBox textBoxDepartmentName_AP = null!;
    private Label labelDepartmentHeadCaption_AP = null!;
    private ComboBox comboBoxDepartmentHead_AP = null!;
    private Label labelDepartmentTeacherCount_AP = null!;
    private FlowLayoutPanel flowLayoutDepartmentActions_AP = null!;
    private Button buttonDepartmentNew_AP = null!;
    private Button buttonDepartmentSave_AP = null!;
    private Button buttonDepartmentDelete_AP = null!;
    private Button buttonDepartmentClear_AP = null!;
    private Label labelDepartmentEditorHint_AP = null!;

    private TableLayoutPanel tableLayoutRoomsPage_AP = null!;
    private CardPanel_AP cardFiltersRooms_AP = null!;
    private FlowLayoutPanel flowLayoutRoomFilters_AP = null!;
    private Label labelRoomSearchCaption_AP = null!;
    private TextBox textBoxRoomSearch_AP = null!;
    private Button buttonRoomResetFilters_AP = null!;
    private SplitContainer splitContainerRooms_AP = null!;
    private CardPanel_AP panelRoomGridCard_AP = null!;
    private DataGridView dataGridViewRooms_AP = null!;
    private CardPanel_AP panelRoomEditor_AP = null!;
    private TableLayoutPanel tableLayoutRoomEditor_AP = null!;
    private Label labelRoomEditorTitle_AP = null!;
    private Label labelRoomEditorSubtitle_AP = null!;
    private Label labelRoomNumberCaption_AP = null!;
    private TextBox textBoxRoomNumber_AP = null!;
    private Label labelRoomBuildingCaption_AP = null!;
    private TextBox textBoxRoomBuilding_AP = null!;
    private Label labelRoomCapacityCaption_AP = null!;
    private NumericUpDown numericUpDownRoomCapacity_AP = null!;
    private Label labelRoomTeacherCount_AP = null!;
    private FlowLayoutPanel flowLayoutRoomActions_AP = null!;
    private Button buttonRoomNew_AP = null!;
    private Button buttonRoomSave_AP = null!;
    private Button buttonRoomDelete_AP = null!;
    private Button buttonRoomClear_AP = null!;
    private Label labelRoomEditorHint_AP = null!;

    private void InitializeComponent()
    {
        components = new Container();
        toolTipMain_AP = new ToolTip(components)
        {
            AutoPopDelay = 7000,
            InitialDelay = 350,
            ReshowDelay = 100,
            ShowAlways = true
        };

        BuildMenu();
        BuildToolStrip();
        BuildHeader();
        BuildTabControl();
        BuildTeacherTab();
        BuildSubjectTab();
        BuildDepartmentTab();
        BuildRoomTab();
        BuildStatusStrip();

        var root = new TableLayoutPanel
        {
            Name = "tableLayoutMainRoot_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.Controls.Add(menuStripMain_AP, 0, 0);
        root.Controls.Add(toolStripMain_AP, 0, 1);
        root.Controls.Add(panelHeader_AP, 0, 2);
        root.Controls.Add(tabControlSections_AP, 0, 3);
        root.Controls.Add(statusStripMain_AP, 0, 4);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = ThemePalette_AP.WindowBackground;
        ClientSize = new Size(1360, 840);
        Controls.Add(root);
        Font = ThemePalette_AP.CreateFont(9F);
        KeyPreview = true;
        MinimumSize = new Size(1000, 660);
        Name = "MainForm_AP";
        StartPosition = FormStartPosition.CenterScreen;
        Text = AppInfo_AP.WindowTitle;
        WindowState = FormWindowState.Maximized;

        FormClosing += MainForm_AP_FormClosing;
    }

    private void BuildMenu()
    {
        menuStripMain_AP = new MenuStrip
        {
            Name = "menuStripMain_AP",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Font = ThemePalette_AP.CreateFont(9.5F),
            Padding = new Padding(10, 3, 0, 3),
            Renderer = new ToolStripProfessionalRenderer(new OfficeColorTable_AP())
        };

        menuItemFile_AP = new ToolStripMenuItem("&Файл");
        menuItemFileLoad_AP = new ToolStripMenuItem("&Загрузить из папки…")
        {
            ShortcutKeys = Keys.Control | Keys.O,
            ShowShortcutKeys = true
        };
        menuItemFileSave_AP = new ToolStripMenuItem("&Сохранить")
        {
            ShortcutKeys = Keys.Control | Keys.S,
            ShowShortcutKeys = true
        };
        menuItemFileSaveAs_AP = new ToolStripMenuItem("Сохранить &как…")
        {
            ShortcutKeys = Keys.Control | Keys.Shift | Keys.S,
            ShowShortcutKeys = true
        };
        menuItemFileSeparator_AP = new ToolStripSeparator();
        menuItemFileExit_AP = new ToolStripMenuItem("В&ыход");
        menuItemFile_AP.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuItemFileLoad_AP,
            menuItemFileSave_AP,
            menuItemFileSaveAs_AP,
            menuItemFileSeparator_AP,
            menuItemFileExit_AP
        });

        menuItemData_AP = new ToolStripMenuItem("&Данные");
        menuItemAddRecord_AP = new ToolStripMenuItem("&Добавить запись")
        {
            ShortcutKeys = Keys.Control | Keys.N,
            ShowShortcutKeys = true
        };
        menuItemSaveRecord_AP = new ToolStripMenuItem("&Сохранить запись")
        {
            ShortcutKeys = Keys.Control | Keys.Enter,
            ShowShortcutKeys = true
        };
        menuItemDeleteRecord_AP = new ToolStripMenuItem("&Удалить запись");
        menuItemClearForm_AP = new ToolStripMenuItem("&Очистить форму");
        menuItemDataSeparator_AP = new ToolStripSeparator();
        menuItemRefresh_AP = new ToolStripMenuItem("Обновить &представления")
        {
            ShortcutKeys = Keys.F5,
            ShowShortcutKeys = true
        };
        menuItemData_AP.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuItemAddRecord_AP,
            menuItemSaveRecord_AP,
            menuItemDeleteRecord_AP,
            menuItemClearForm_AP,
            menuItemDataSeparator_AP,
            menuItemRefresh_AP
        });

        menuItemReports_AP = new ToolStripMenuItem("&Отчёты");
        menuItemStatistics_AP = new ToolStripMenuItem("&Статистика…")
        {
            ShortcutKeys = Keys.Control | Keys.D1,
            ShowShortcutKeys = true
        };
        menuItemChart_AP = new ToolStripMenuItem("&Диаграмма…")
        {
            ShortcutKeys = Keys.Control | Keys.D2,
            ShowShortcutKeys = true
        };
        menuItemReports_AP.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuItemStatistics_AP,
            menuItemChart_AP
        });

        menuItemHelp_AP = new ToolStripMenuItem("Спр&авка");
        menuItemUserGuide_AP = new ToolStripMenuItem("&Руководство пользователя")
        {
            ShortcutKeys = Keys.F1,
            ShowShortcutKeys = true
        };
        menuItemAbout_AP = new ToolStripMenuItem("&О программе");
        menuItemHelp_AP.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuItemUserGuide_AP,
            menuItemAbout_AP
        });

        menuStripMain_AP.Items.AddRange(new ToolStripItem[]
        {
            menuItemFile_AP,
            menuItemData_AP,
            menuItemReports_AP,
            menuItemHelp_AP
        });

        menuItemFileLoad_AP.Click += menuItemFileLoad_AP_Click;
        menuItemFileSave_AP.Click += menuItemFileSave_AP_Click;
        menuItemFileSaveAs_AP.Click += menuItemFileSaveAs_AP_Click;
        menuItemFileExit_AP.Click += menuItemFileExit_AP_Click;
        menuItemAddRecord_AP.Click += menuItemAddRecord_AP_Click;
        menuItemSaveRecord_AP.Click += menuItemSaveRecord_AP_Click;
        menuItemDeleteRecord_AP.Click += menuItemDeleteRecord_AP_Click;
        menuItemClearForm_AP.Click += menuItemClearForm_AP_Click;
        menuItemRefresh_AP.Click += menuItemRefresh_AP_Click;
        menuItemStatistics_AP.Click += menuItemStatistics_AP_Click;
        menuItemChart_AP.Click += menuItemChart_AP_Click;
        menuItemUserGuide_AP.Click += menuItemUserGuide_AP_Click;
        menuItemAbout_AP.Click += menuItemAbout_AP_Click;

        menuItemFile_AP.Name = nameof(menuItemFile_AP);
        menuItemFileLoad_AP.Name = nameof(menuItemFileLoad_AP);
        menuItemFileSave_AP.Name = nameof(menuItemFileSave_AP);
        menuItemFileSaveAs_AP.Name = nameof(menuItemFileSaveAs_AP);
        menuItemFileSeparator_AP.Name = nameof(menuItemFileSeparator_AP);
        menuItemFileExit_AP.Name = nameof(menuItemFileExit_AP);
        menuItemData_AP.Name = nameof(menuItemData_AP);
        menuItemAddRecord_AP.Name = nameof(menuItemAddRecord_AP);
        menuItemSaveRecord_AP.Name = nameof(menuItemSaveRecord_AP);
        menuItemDeleteRecord_AP.Name = nameof(menuItemDeleteRecord_AP);
        menuItemClearForm_AP.Name = nameof(menuItemClearForm_AP);
        menuItemDataSeparator_AP.Name = nameof(menuItemDataSeparator_AP);
        menuItemRefresh_AP.Name = nameof(menuItemRefresh_AP);
        menuItemReports_AP.Name = nameof(menuItemReports_AP);
        menuItemStatistics_AP.Name = nameof(menuItemStatistics_AP);
        menuItemChart_AP.Name = nameof(menuItemChart_AP);
        menuItemHelp_AP.Name = nameof(menuItemHelp_AP);
        menuItemUserGuide_AP.Name = nameof(menuItemUserGuide_AP);
        menuItemAbout_AP.Name = nameof(menuItemAbout_AP);
    }

    private void BuildToolStrip()
    {
        toolStripMain_AP = new ToolStrip
        {
            Name = "toolStripMain_AP",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            GripStyle = ToolStripGripStyle.Hidden,
            CanOverflow = false,
            Padding = new Padding(10, 4, 10, 4),
            Font = ThemePalette_AP.CreateFont(9F),
            Renderer = new ToolStripProfessionalRenderer(new OfficeColorTable_AP())
        };

        toolStripButtonLoad_AP = CreateToolStripButton("toolStripButtonLoad_AP", "Загрузить",
            "Загрузить данные из выбранной папки (Ctrl+O)");
        toolStripButtonSave_AP = CreateToolStripButton("toolStripButtonSave_AP", "Сохранить",
            "Сохранить изменения во все CSV-файлы (Ctrl+S)");
        toolStripSeparatorFile_AP = new ToolStripSeparator { Name = "toolStripSeparatorFile_AP" };
        toolStripButtonAdd_AP = CreateToolStripButton("toolStripButtonAdd_AP", "Добавить",
            "Создать новую запись в текущем разделе (Ctrl+N)");
        toolStripButtonSaveRecord_AP = CreateToolStripButton("toolStripButtonSaveRecord_AP", "Сохранить запись",
            "Сохранить запись из формы в память приложения (Ctrl+Enter)");
        toolStripButtonSaveRecord_AP.Font = ThemePalette_AP.CreateFont(9F, FontStyle.Bold);
        toolStripButtonDelete_AP = CreateToolStripButton("toolStripButtonDelete_AP", "Удалить",
            "Удалить выбранную запись после подтверждения");
        toolStripSeparatorEdit_AP = new ToolStripSeparator { Name = "toolStripSeparatorEdit_AP" };
        toolStripButtonRefresh_AP = CreateToolStripButton("toolStripButtonRefresh_AP", "Обновить",
            "Обновить таблицы и справочники (F5)");
        toolStripSeparatorReports_AP = new ToolStripSeparator { Name = "toolStripSeparatorReports_AP" };
        toolStripButtonStatistics_AP = CreateToolStripButton("toolStripButtonStatistics_AP", "Статистика",
            "Открыть сводную статистику ТИУ (Ctrl+1)");
        toolStripButtonChart_AP = CreateToolStripButton("toolStripButtonChart_AP", "Диаграмма",
            "Открыть гистограмму распределения данных (Ctrl+2)");
        toolStripButtonGuide_AP = CreateToolStripButton("toolStripButtonGuide_AP", "Справка",
            "Открыть краткое руководство пользователя (F1)");

        toolStripMain_AP.Items.AddRange(new ToolStripItem[]
        {
            toolStripButtonLoad_AP,
            toolStripButtonSave_AP,
            toolStripSeparatorFile_AP,
            toolStripButtonAdd_AP,
            toolStripButtonSaveRecord_AP,
            toolStripButtonDelete_AP,
            toolStripSeparatorEdit_AP,
            toolStripButtonRefresh_AP,
            toolStripSeparatorReports_AP,
            toolStripButtonStatistics_AP,
            toolStripButtonChart_AP,
            toolStripButtonGuide_AP
        });

        toolStripButtonLoad_AP.Click += menuItemFileLoad_AP_Click;
        toolStripButtonSave_AP.Click += menuItemFileSave_AP_Click;
        toolStripButtonAdd_AP.Click += menuItemAddRecord_AP_Click;
        toolStripButtonSaveRecord_AP.Click += menuItemSaveRecord_AP_Click;
        toolStripButtonDelete_AP.Click += menuItemDeleteRecord_AP_Click;
        toolStripButtonRefresh_AP.Click += menuItemRefresh_AP_Click;
        toolStripButtonStatistics_AP.Click += menuItemStatistics_AP_Click;
        toolStripButtonChart_AP.Click += menuItemChart_AP_Click;
        toolStripButtonGuide_AP.Click += menuItemUserGuide_AP_Click;
    }

    private static ToolStripButton CreateToolStripButton(string name, string text, string toolTip) => new()
    {
        Name = name,
        Text = text,
        DisplayStyle = ToolStripItemDisplayStyle.Text,
        ToolTipText = toolTip,
        AutoToolTip = false,
        Padding = new Padding(8, 2, 8, 2),
        Margin = new Padding(2, 0, 2, 0),
        AccessibleDescription = toolTip
    };

    private void BuildHeader()
    {
        panelHeader_AP = new Panel
        {
            Name = "panelHeader_AP",
            Dock = DockStyle.Fill,
            BackColor = ThemePalette_AP.Navy,
            Margin = Padding.Empty
        };

        tableLayoutHeaderRoot_AP = new TableLayoutPanel
        {
            Name = "tableLayoutHeaderRoot_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        tableLayoutHeaderRoot_AP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableLayoutHeaderRoot_AP.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableLayoutHeaderRoot_AP.RowStyles.Add(new RowStyle(SizeType.Absolute, 3F));

        tableLayoutHeaderContent_AP = new TableLayoutPanel
        {
            Name = "tableLayoutHeaderContent_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = new Padding(24, 9, 24, 7)
        };
        tableLayoutHeaderContent_AP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        tableLayoutHeaderContent_AP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        tableLayoutHeaderContent_AP.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        tableLayoutHeaderText_AP = new TableLayoutPanel
        {
            Name = "tableLayoutHeaderText_AP",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        tableLayoutHeaderText_AP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableLayoutHeaderText_AP.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        tableLayoutHeaderText_AP.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));

        labelHeaderTitle_AP = new Label
        {
            Name = "labelHeaderTitle_AP",
            Dock = DockStyle.Fill,
            Text = AppInfo_AP.ProductName,
            ForeColor = Color.White,
            Font = ThemePalette_AP.CreateFont(17F, FontStyle.Bold),
            TextAlign = ContentAlignment.BottomLeft,
            Margin = Padding.Empty,
            AutoEllipsis = true
        };
        labelHeaderSubtitle_AP = new Label
        {
            Name = "labelHeaderSubtitle_AP",
            Dock = DockStyle.Fill,
            Text = AppInfo_AP.UniversityShortName + " · преподаватели · дисциплины · кафедры · аудитории",
            ForeColor = Color.FromArgb(194, 214, 238),
            Font = ThemePalette_AP.CreateFont(9F),
            TextAlign = ContentAlignment.TopLeft,
            Margin = Padding.Empty,
            AutoEllipsis = true
        };
        tableLayoutHeaderText_AP.Controls.Add(labelHeaderTitle_AP, 0, 0);
        tableLayoutHeaderText_AP.Controls.Add(labelHeaderSubtitle_AP, 0, 1);

        labelDataPath_AP = new Label
        {
            Name = "labelDataPath_AP",
            Dock = DockStyle.Fill,
            Text = "Данные: —",
            ForeColor = Color.FromArgb(194, 214, 238),
            Font = ThemePalette_AP.CreateFont(8.5F),
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true,
            Margin = new Padding(12, 0, 0, 0)
        };
        toolTipMain_AP.SetToolTip(labelDataPath_AP, "Папка, из которой загружены и в которую сохраняются CSV-файлы.");

        tableLayoutHeaderContent_AP.Controls.Add(tableLayoutHeaderText_AP, 0, 0);
        tableLayoutHeaderContent_AP.Controls.Add(labelDataPath_AP, 1, 0);

        panelHeaderAccent_AP = new Panel
        {
            Name = "panelHeaderAccent_AP",
            Dock = DockStyle.Fill,
            BackColor = ThemePalette_AP.Accent,
            Margin = Padding.Empty
        };

        tableLayoutHeaderRoot_AP.Controls.Add(tableLayoutHeaderContent_AP, 0, 0);
        tableLayoutHeaderRoot_AP.Controls.Add(panelHeaderAccent_AP, 0, 1);
        panelHeader_AP.Controls.Add(tableLayoutHeaderRoot_AP);
    }

    private void BuildTabControl()
    {
        tabControlSections_AP = new TabControl
        {
            Name = "tabControlSections_AP",
            Dock = DockStyle.Fill,
            DrawMode = TabDrawMode.OwnerDrawFixed,
            ItemSize = new Size(165, 36),
            SizeMode = TabSizeMode.Fixed,
            Padding = new Point(18, 6),
            Font = ThemePalette_AP.CreateFont(9.5F),
            Margin = new Padding(12, 10, 12, 0),
            AccessibleName = "Разделы данных"
        };
        tabControlSections_AP.DrawItem += tabControlSections_AP_DrawItem;
        tabControlSections_AP.SelectedIndexChanged += tabControlSections_AP_SelectedIndexChanged;

        tabPageTeachers_AP = CreateTabPage("tabPageTeachers_AP", "Преподаватели");
        tabPageSubjects_AP = CreateTabPage("tabPageSubjects_AP", "Дисциплины");
        tabPageDepartments_AP = CreateTabPage("tabPageDepartments_AP", "Кафедры");
        tabPageRooms_AP = CreateTabPage("tabPageRooms_AP", "Аудитории");

        tabControlSections_AP.TabPages.AddRange(new[]
        {
            tabPageTeachers_AP,
            tabPageSubjects_AP,
            tabPageDepartments_AP,
            tabPageRooms_AP
        });
    }

    private static TabPage CreateTabPage(string name, string text) => new()
    {
        Name = name,
        Text = text,
        BackColor = ThemePalette_AP.WindowBackground,
        Padding = new Padding(0),
        UseVisualStyleBackColor = false
    };

    private void BuildTeacherTab()
    {
        tableLayoutTeachersPage_AP = CreatePageLayout("tableLayoutTeachersPage_AP");
        cardFiltersTeachers_AP = CreateFilterCard("cardFiltersTeachers_AP");
        flowLayoutTeacherFilters_AP = CreateFilterFlow("flowLayoutTeacherFilters_AP");

        labelTeacherSearchCaption_AP = CreateFilterCaption("labelTeacherSearchCaption_AP", "Поиск");
        textBoxTeacherSearch_AP = CreateFilterTextBox("textBoxTeacherSearch_AP", 230);
        textBoxTeacherSearch_AP.PlaceholderText = "ФИО, адрес или должность…";
        toolTipMain_AP.SetToolTip(textBoxTeacherSearch_AP, "Начните вводить текст — таблица отфильтруется автоматически.");

        labelTeacherFilterDepartmentCaption_AP = CreateFilterCaption("labelTeacherFilterDepartmentCaption_AP", "Кафедра");
        comboBoxTeacherFilterDepartment_AP = CreateFilterCombo("comboBoxTeacherFilterDepartment_AP", 210);
        toolTipMain_AP.SetToolTip(comboBoxTeacherFilterDepartment_AP, "Ограничить список преподавателей одной кафедрой.");

        labelTeacherFilterPositionCaption_AP = CreateFilterCaption("labelTeacherFilterPositionCaption_AP", "Должность");
        comboBoxTeacherFilterPosition_AP = CreateFilterCombo("comboBoxTeacherFilterPosition_AP", 178);
        toolTipMain_AP.SetToolTip(comboBoxTeacherFilterPosition_AP, "Ограничить список одной должностью.");

        buttonTeacherResetFilters_AP = CreateSmallButton("buttonTeacherResetFilters_AP", "Сбросить");
        toolTipMain_AP.SetToolTip(buttonTeacherResetFilters_AP, "Очистить поиск и все фильтры раздела.");
        buttonTeacherResetFilters_AP.Click += buttonTeacherResetFilters_AP_Click;

        AddFilterControl(flowLayoutTeacherFilters_AP, labelTeacherSearchCaption_AP);
        AddFilterControl(flowLayoutTeacherFilters_AP, textBoxTeacherSearch_AP);
        AddFilterControl(flowLayoutTeacherFilters_AP, labelTeacherFilterDepartmentCaption_AP);
        AddFilterControl(flowLayoutTeacherFilters_AP, comboBoxTeacherFilterDepartment_AP);
        AddFilterControl(flowLayoutTeacherFilters_AP, labelTeacherFilterPositionCaption_AP);
        AddFilterControl(flowLayoutTeacherFilters_AP, comboBoxTeacherFilterPosition_AP);
        AddFilterControl(flowLayoutTeacherFilters_AP, buttonTeacherResetFilters_AP);

        textBoxTeacherSearch_AP.TextChanged += FilterControl_Changed;
        comboBoxTeacherFilterDepartment_AP.SelectedIndexChanged += FilterControl_Changed;
        comboBoxTeacherFilterPosition_AP.SelectedIndexChanged += FilterControl_Changed;

        cardFiltersTeachers_AP.Controls.Add(flowLayoutTeacherFilters_AP);

        splitContainerTeachers_AP = CreateSplitContainer("splitContainerTeachers_AP");
        panelTeacherGridCard_AP = CreateGridCard("panelTeacherGridCard_AP");
        dataGridViewTeachers_AP = CreateGrid(
            "dataGridViewTeachers_AP",
            "Преподаватели: таблица записей",
            new ColumnSpec_AP("colTeacherNumber_AP", "№", nameof(Project.V3.Lib.Models.TeacherView.Number), 44, 4f, DataGridViewContentAlignment.MiddleCenter),
            new ColumnSpec_AP("colTeacherFullName_AP", "ФИО", nameof(Project.V3.Lib.Models.TeacherView.FullName), 150, 22f),
            new ColumnSpec_AP("colTeacherPosition_AP", "Должность", nameof(Project.V3.Lib.Models.TeacherView.Position), 100, 12f),
            new ColumnSpec_AP("colTeacherDepartment_AP", "Кафедра", nameof(Project.V3.Lib.Models.TeacherView.DepartmentName), 118, 14f),
            new ColumnSpec_AP("colTeacherSubject_AP", "Дисциплина", nameof(Project.V3.Lib.Models.TeacherView.SubjectTitle), 135, 16f),
            new ColumnSpec_AP("colTeacherHours_AP", "Часы", nameof(Project.V3.Lib.Models.TeacherView.SubjectHours), 45, 5f, DataGridViewContentAlignment.MiddleCenter),
            new ColumnSpec_AP("colTeacherRoom_AP", "Ауд.", nameof(Project.V3.Lib.Models.TeacherView.RoomNumber), 45, 5f, DataGridViewContentAlignment.MiddleCenter),
            new ColumnSpec_AP("colTeacherAddress_AP", "Адрес", nameof(Project.V3.Lib.Models.TeacherView.Address), 135, 18f));

        dataGridViewTeachers_AP.ColumnHeaderMouseClick += dataGridViewTeachers_AP_ColumnHeaderMouseClick;
        dataGridViewTeachers_AP.SelectionChanged += dataGridViewTeachers_AP_SelectionChanged;
        toolTipMain_AP.SetToolTip(dataGridViewTeachers_AP,
            "Выберите преподавателя для редактирования. Щёлкните заголовок столбца для сортировки.");

        panelTeacherGridCard_AP.Controls.Add(dataGridViewTeachers_AP);
        splitContainerTeachers_AP.Panel1.Controls.Add(panelTeacherGridCard_AP);
        splitContainerTeachers_AP.Panel1.Padding = new Padding(0, 0, 0, 0);
        splitContainerTeachers_AP.Panel2.Padding = new Padding(10, 0, 0, 0);

        panelTeacherEditor_AP = CreateEditorCard("panelTeacherEditor_AP");
        BuildTeacherEditor(panelTeacherEditor_AP);
        splitContainerTeachers_AP.Panel2.Controls.Add(panelTeacherEditor_AP);

        tableLayoutTeachersPage_AP.Controls.Add(cardFiltersTeachers_AP, 0, 0);
        tableLayoutTeachersPage_AP.Controls.Add(splitContainerTeachers_AP, 0, 1);
        tabPageTeachers_AP.Controls.Add(tableLayoutTeachersPage_AP);
    }

    private void BuildTeacherEditor(CardPanel_AP card)
    {
        tableLayoutTeacherEditor_AP = CreateEditorLayout("tableLayoutTeacherEditor_AP");
        labelTeacherEditorTitle_AP = CreateEditorTitle("labelTeacherEditorTitle_AP", "Карточка преподавателя");
        labelTeacherEditorSubtitle_AP = CreateEditorSubtitle("labelTeacherEditorSubtitle_AP",
            "Поля доступны для редактирования. Изменения сохраняются кнопкой ниже.");

        var row = 0;
        AddEditorRow(tableLayoutTeacherEditor_AP, labelTeacherEditorTitle_AP, ref row);
        AddEditorRow(tableLayoutTeacherEditor_AP, labelTeacherEditorSubtitle_AP, ref row);

        labelTeacherNumberCaption_AP = CreateFieldCaption("labelTeacherNumberCaption_AP", "Номер");
        textBoxTeacherNumber_AP = CreateFieldTextBox("textBoxTeacherNumber_AP");
        textBoxTeacherNumber_AP.ReadOnly = true;
        textBoxTeacherNumber_AP.BackColor = Color.FromArgb(244, 247, 251);
        toolTipMain_AP.SetToolTip(textBoxTeacherNumber_AP, "Номер назначается автоматически и не изменяется вручную.");
        AddEditorField(tableLayoutTeacherEditor_AP, labelTeacherNumberCaption_AP, textBoxTeacherNumber_AP, ref row);

        labelTeacherFullNameCaption_AP = CreateFieldCaption("labelTeacherFullNameCaption_AP", "ФИО преподавателя");
        textBoxTeacherFullName_AP = CreateFieldTextBox("textBoxTeacherFullName_AP");
        textBoxTeacherFullName_AP.MaxLength = 150;
        AddEditorField(tableLayoutTeacherEditor_AP, labelTeacherFullNameCaption_AP, textBoxTeacherFullName_AP, ref row);

        labelTeacherAddressCaption_AP = CreateFieldCaption("labelTeacherAddressCaption_AP", "Адрес");
        textBoxTeacherAddress_AP = CreateFieldTextBox("textBoxTeacherAddress_AP", multiline: true);
        textBoxTeacherAddress_AP.MaxLength = 250;
        AddEditorField(tableLayoutTeacherEditor_AP, labelTeacherAddressCaption_AP, textBoxTeacherAddress_AP, ref row);

        labelTeacherPositionCaption_AP = CreateFieldCaption("labelTeacherPositionCaption_AP", "Должность");
        comboBoxTeacherPosition_AP = CreateEditorCombo("comboBoxTeacherPosition_AP", editable: true);
        AddEditorField(tableLayoutTeacherEditor_AP, labelTeacherPositionCaption_AP, comboBoxTeacherPosition_AP, ref row);

        labelTeacherDepartmentCaption_AP = CreateFieldCaption("labelTeacherDepartmentCaption_AP", "Кафедра");
        comboBoxTeacherDepartment_AP = CreateEditorCombo("comboBoxTeacherDepartment_AP");
        AddEditorField(tableLayoutTeacherEditor_AP, labelTeacherDepartmentCaption_AP, comboBoxTeacherDepartment_AP, ref row);

        labelTeacherSubjectCaption_AP = CreateFieldCaption("labelTeacherSubjectCaption_AP", "Дисциплина");
        comboBoxTeacherSubject_AP = CreateEditorCombo("comboBoxTeacherSubject_AP");
        comboBoxTeacherSubject_AP.SelectedIndexChanged += comboBoxTeacherSubject_AP_SelectedIndexChanged;
        AddEditorField(tableLayoutTeacherEditor_AP, labelTeacherSubjectCaption_AP, comboBoxTeacherSubject_AP, ref row);

        labelTeacherRoomCaption_AP = CreateFieldCaption("labelTeacherRoomCaption_AP", "Аудитория");
        comboBoxTeacherRoom_AP = CreateEditorCombo("comboBoxTeacherRoom_AP");
        AddEditorField(tableLayoutTeacherEditor_AP, labelTeacherRoomCaption_AP, comboBoxTeacherRoom_AP, ref row);

        labelTeacherDetails_AP = new Label
        {
            Name = "labelTeacherDetails_AP",
            Text = "Выберите дисциплину, чтобы увидеть часы и тип контроля.",
            Dock = DockStyle.Fill,
            Height = 38,
            AutoSize = false,
            BackColor = ThemePalette_AP.AccentSoft,
            ForeColor = ThemePalette_AP.AccentDark,
            Font = ThemePalette_AP.CreateFont(8.5F),
            Padding = new Padding(10, 5, 10, 5),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 2, 0, 4)
        };
        AddEditorRow(tableLayoutTeacherEditor_AP, labelTeacherDetails_AP, ref row);

        flowLayoutTeacherActions_AP = CreateActionFlow("flowLayoutTeacherActions_AP");
        buttonTeacherNew_AP = CreateActionButton("buttonTeacherNew_AP", "Новая", 76, ButtonKind_AP.Secondary);
        buttonTeacherSave_AP = CreateActionButton("buttonTeacherSave_AP", "Сохранить", 100, ButtonKind_AP.Primary);
        buttonTeacherDelete_AP = CreateActionButton("buttonTeacherDelete_AP", "Удалить", 90, ButtonKind_AP.Danger);
        buttonTeacherClear_AP = CreateActionButton("buttonTeacherClear_AP", "Очистить", 92, ButtonKind_AP.Secondary);
        toolTipMain_AP.SetToolTip(buttonTeacherNew_AP, "Подготовить пустую карточку нового преподавателя (Ctrl+N).");
        toolTipMain_AP.SetToolTip(buttonTeacherSave_AP, "Проверить данные и сохранить преподавателя (Ctrl+Enter).");
        toolTipMain_AP.SetToolTip(buttonTeacherDelete_AP, "Удалить выбранного преподавателя.");
        toolTipMain_AP.SetToolTip(buttonTeacherClear_AP, "Очистить карточку и начать создание новой записи.");
        buttonTeacherNew_AP.Click += buttonTeacherNew_AP_Click;
        buttonTeacherSave_AP.Click += buttonTeacherSave_AP_Click;
        buttonTeacherDelete_AP.Click += buttonTeacherDelete_AP_Click;
        buttonTeacherClear_AP.Click += buttonTeacherClear_AP_Click;
        flowLayoutTeacherActions_AP.Controls.AddRange(new Control[]
        {
            buttonTeacherNew_AP, buttonTeacherSave_AP, buttonTeacherDelete_AP, buttonTeacherClear_AP
        });
        AddEditorRow(tableLayoutTeacherEditor_AP, flowLayoutTeacherActions_AP, ref row);

        labelTeacherEditorHint_AP = new Label
        {
            Name = "labelTeacherEditorHint_AP",
            Text = "Совет: щёлкните по заголовку столбца, чтобы изменить сортировку.\r\nИзменения записываются в CSV только после команды «Сохранить» (Ctrl+S).",
            Dock = DockStyle.Fill,
            AutoSize = false,
            Height = 48,
            ForeColor = ThemePalette_AP.TextMuted,
            Font = ThemePalette_AP.CreateFont(8.25F),
            Margin = new Padding(0, 8, 0, 0)
        };
        AddEditorRow(tableLayoutTeacherEditor_AP, labelTeacherEditorHint_AP, ref row);

        card.Controls.Add(tableLayoutTeacherEditor_AP);
    }

    private void BuildSubjectTab()
    {
        tableLayoutSubjectsPage_AP = CreatePageLayout("tableLayoutSubjectsPage_AP");
        cardFiltersSubjects_AP = CreateFilterCard("cardFiltersSubjects_AP");
        flowLayoutSubjectFilters_AP = CreateFilterFlow("flowLayoutSubjectFilters_AP");

        labelSubjectSearchCaption_AP = CreateFilterCaption("labelSubjectSearchCaption_AP", "Поиск");
        textBoxSubjectSearch_AP = CreateFilterTextBox("textBoxSubjectSearch_AP", 260);
        textBoxSubjectSearch_AP.PlaceholderText = "Код, название или раздел дисциплины…";
        toolTipMain_AP.SetToolTip(textBoxSubjectSearch_AP, "Поиск по коду, названию, разделу и типу контроля.");

        labelSubjectFilterControlCaption_AP = CreateFilterCaption("labelSubjectFilterControlCaption_AP", "Контроль");
        comboBoxSubjectFilterControl_AP = CreateFilterCombo("comboBoxSubjectFilterControl_AP", 210);
        toolTipMain_AP.SetToolTip(comboBoxSubjectFilterControl_AP, "Фильтр по типу контроля дисциплины.");

        buttonSubjectResetFilters_AP = CreateSmallButton("buttonSubjectResetFilters_AP", "Сбросить");
        toolTipMain_AP.SetToolTip(buttonSubjectResetFilters_AP, "Очистить поиск и фильтр дисциплин.");
        buttonSubjectResetFilters_AP.Click += buttonSubjectResetFilters_AP_Click;

        AddFilterControl(flowLayoutSubjectFilters_AP, labelSubjectSearchCaption_AP);
        AddFilterControl(flowLayoutSubjectFilters_AP, textBoxSubjectSearch_AP);
        AddFilterControl(flowLayoutSubjectFilters_AP, labelSubjectFilterControlCaption_AP);
        AddFilterControl(flowLayoutSubjectFilters_AP, comboBoxSubjectFilterControl_AP);
        AddFilterControl(flowLayoutSubjectFilters_AP, buttonSubjectResetFilters_AP);

        textBoxSubjectSearch_AP.TextChanged += FilterControl_Changed;
        comboBoxSubjectFilterControl_AP.SelectedIndexChanged += FilterControl_Changed;

        cardFiltersSubjects_AP.Controls.Add(flowLayoutSubjectFilters_AP);

        splitContainerSubjects_AP = CreateSplitContainer("splitContainerSubjects_AP");
        panelSubjectGridCard_AP = CreateGridCard("panelSubjectGridCard_AP");
        dataGridViewSubjects_AP = CreateGrid(
            "dataGridViewSubjects_AP",
            "Дисциплины: таблица записей",
            new ColumnSpec_AP("colSubjectCode_AP", "Код", nameof(Project.V3.Lib.Models.SubjectView.Code), 90, 10f),
            new ColumnSpec_AP("colSubjectTitle_AP", "Название", nameof(Project.V3.Lib.Models.SubjectView.Title), 210, 38f),
            new ColumnSpec_AP("colSubjectHours_AP", "Часы", nameof(Project.V3.Lib.Models.SubjectView.Hours), 60, 7f, DataGridViewContentAlignment.MiddleCenter),
            new ColumnSpec_AP("colSubjectControl_AP", "Тип контроля", nameof(Project.V3.Lib.Models.SubjectView.ControlType), 165, 18f),
            new ColumnSpec_AP("colSubjectSection_AP", "Раздел", nameof(Project.V3.Lib.Models.SubjectView.Section), 180, 20f),
            new ColumnSpec_AP("colSubjectTeacherCount_AP", "Преподаватели", nameof(Project.V3.Lib.Models.SubjectView.TeacherCount), 105, 7f, DataGridViewContentAlignment.MiddleCenter));
        dataGridViewSubjects_AP.ColumnHeaderMouseClick += dataGridViewSubjects_AP_ColumnHeaderMouseClick;
        dataGridViewSubjects_AP.SelectionChanged += dataGridViewSubjects_AP_SelectionChanged;
        toolTipMain_AP.SetToolTip(dataGridViewSubjects_AP,
            "Выберите дисциплину для редактирования. Щёлкните заголовок столбца для сортировки.");
        panelSubjectGridCard_AP.Controls.Add(dataGridViewSubjects_AP);
        splitContainerSubjects_AP.Panel1.Controls.Add(panelSubjectGridCard_AP);
        splitContainerSubjects_AP.Panel2.Padding = new Padding(10, 0, 0, 0);

        panelSubjectEditor_AP = CreateEditorCard("panelSubjectEditor_AP");
        BuildSubjectEditor(panelSubjectEditor_AP);
        splitContainerSubjects_AP.Panel2.Controls.Add(panelSubjectEditor_AP);

        tableLayoutSubjectsPage_AP.Controls.Add(cardFiltersSubjects_AP, 0, 0);
        tableLayoutSubjectsPage_AP.Controls.Add(splitContainerSubjects_AP, 0, 1);
        tabPageSubjects_AP.Controls.Add(tableLayoutSubjectsPage_AP);
    }

    private void BuildSubjectEditor(CardPanel_AP card)
    {
        tableLayoutSubjectEditor_AP = CreateEditorLayout("tableLayoutSubjectEditor_AP");
        labelSubjectEditorTitle_AP = CreateEditorTitle("labelSubjectEditorTitle_AP", "Карточка дисциплины");
        labelSubjectEditorSubtitle_AP = CreateEditorSubtitle("labelSubjectEditorSubtitle_AP",
            "Код должен быть уникальным. Часы влияют на статистику и диаграммы.");
        var row = 0;
        AddEditorRow(tableLayoutSubjectEditor_AP, labelSubjectEditorTitle_AP, ref row);
        AddEditorRow(tableLayoutSubjectEditor_AP, labelSubjectEditorSubtitle_AP, ref row);

        labelSubjectCodeCaption_AP = CreateFieldCaption("labelSubjectCodeCaption_AP", "Код дисциплины");
        textBoxSubjectCode_AP = CreateFieldTextBox("textBoxSubjectCode_AP");
        textBoxSubjectCode_AP.MaxLength = 20;
        AddEditorField(tableLayoutSubjectEditor_AP, labelSubjectCodeCaption_AP, textBoxSubjectCode_AP, ref row);

        labelSubjectTitleCaption_AP = CreateFieldCaption("labelSubjectTitleCaption_AP", "Название");
        textBoxSubjectTitle_AP = CreateFieldTextBox("textBoxSubjectTitle_AP");
        textBoxSubjectTitle_AP.MaxLength = 200;
        AddEditorField(tableLayoutSubjectEditor_AP, labelSubjectTitleCaption_AP, textBoxSubjectTitle_AP, ref row);

        labelSubjectHoursCaption_AP = CreateFieldCaption("labelSubjectHoursCaption_AP", "Количество часов");
        numericUpDownSubjectHours_AP = CreateNumberInput("numericUpDownSubjectHours_AP", 1, 1000, 72);
        AddEditorField(tableLayoutSubjectEditor_AP, labelSubjectHoursCaption_AP, numericUpDownSubjectHours_AP, ref row);

        labelSubjectControlCaption_AP = CreateFieldCaption("labelSubjectControlCaption_AP", "Тип контроля");
        comboBoxSubjectControl_AP = CreateEditorCombo("comboBoxSubjectControl_AP");
        AddEditorField(tableLayoutSubjectEditor_AP, labelSubjectControlCaption_AP, comboBoxSubjectControl_AP, ref row);

        labelSubjectSectionCaption_AP = CreateFieldCaption("labelSubjectSectionCaption_AP", "Раздел");
        textBoxSubjectSection_AP = CreateFieldTextBox("textBoxSubjectSection_AP");
        textBoxSubjectSection_AP.MaxLength = 120;
        AddEditorField(tableLayoutSubjectEditor_AP, labelSubjectSectionCaption_AP, textBoxSubjectSection_AP, ref row);

        labelSubjectTeacherCount_AP = new Label
        {
            Name = "labelSubjectTeacherCount_AP",
            Text = "Преподавателей: 0",
            Dock = DockStyle.Fill,
            Height = 40,
            AutoSize = false,
            BackColor = ThemePalette_AP.AccentSoft,
            ForeColor = ThemePalette_AP.AccentDark,
            Font = ThemePalette_AP.CreateFont(8.5F),
            Padding = new Padding(10, 5, 10, 5),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 2, 0, 4)
        };
        AddEditorRow(tableLayoutSubjectEditor_AP, labelSubjectTeacherCount_AP, ref row);

        flowLayoutSubjectActions_AP = CreateActionFlow("flowLayoutSubjectActions_AP");
        buttonSubjectNew_AP = CreateActionButton("buttonSubjectNew_AP", "Новая", 76, ButtonKind_AP.Secondary);
        buttonSubjectSave_AP = CreateActionButton("buttonSubjectSave_AP", "Сохранить", 100, ButtonKind_AP.Primary);
        buttonSubjectDelete_AP = CreateActionButton("buttonSubjectDelete_AP", "Удалить", 90, ButtonKind_AP.Danger);
        buttonSubjectClear_AP = CreateActionButton("buttonSubjectClear_AP", "Очистить", 92, ButtonKind_AP.Secondary);
        toolTipMain_AP.SetToolTip(buttonSubjectNew_AP, "Подготовить пустую карточку новой дисциплины.");
        toolTipMain_AP.SetToolTip(buttonSubjectSave_AP, "Проверить данные и сохранить дисциплину.");
        toolTipMain_AP.SetToolTip(buttonSubjectDelete_AP, "Удалить выбранную дисциплину, если она не назначена преподавателям.");
        toolTipMain_AP.SetToolTip(buttonSubjectClear_AP, "Очистить карточку и начать создание новой записи.");
        buttonSubjectNew_AP.Click += buttonSubjectNew_AP_Click;
        buttonSubjectSave_AP.Click += buttonSubjectSave_AP_Click;
        buttonSubjectDelete_AP.Click += buttonSubjectDelete_AP_Click;
        buttonSubjectClear_AP.Click += buttonSubjectClear_AP_Click;
        flowLayoutSubjectActions_AP.Controls.AddRange(new Control[]
        {
            buttonSubjectNew_AP, buttonSubjectSave_AP, buttonSubjectDelete_AP, buttonSubjectClear_AP
        });
        AddEditorRow(tableLayoutSubjectEditor_AP, flowLayoutSubjectActions_AP, ref row);

        labelSubjectEditorHint_AP = new Label
        {
            Name = "labelSubjectEditorHint_AP",
            Text = "При изменении кода ссылки преподавателей обновляются автоматически.\r\nУдаление возможно только для дисциплины без назначений.",
            Dock = DockStyle.Fill,
            AutoSize = false,
            Height = 48,
            ForeColor = ThemePalette_AP.TextMuted,
            Font = ThemePalette_AP.CreateFont(8.25F),
            Margin = new Padding(0, 8, 0, 0)
        };
        AddEditorRow(tableLayoutSubjectEditor_AP, labelSubjectEditorHint_AP, ref row);
        card.Controls.Add(tableLayoutSubjectEditor_AP);
    }

    private void BuildDepartmentTab()
    {
        tableLayoutDepartmentsPage_AP = CreatePageLayout("tableLayoutDepartmentsPage_AP");
        cardFiltersDepartments_AP = CreateFilterCard("cardFiltersDepartments_AP");
        flowLayoutDepartmentFilters_AP = CreateFilterFlow("flowLayoutDepartmentFilters_AP");

        labelDepartmentSearchCaption_AP = CreateFilterCaption("labelDepartmentSearchCaption_AP", "Поиск");
        textBoxDepartmentSearch_AP = CreateFilterTextBox("textBoxDepartmentSearch_AP", 300);
        textBoxDepartmentSearch_AP.PlaceholderText = "Код, название кафедры или ФИО заведующего…";
        toolTipMain_AP.SetToolTip(textBoxDepartmentSearch_AP, "Поиск по коду, названию кафедры и ФИО заведующего.");

        buttonDepartmentResetFilters_AP = CreateSmallButton("buttonDepartmentResetFilters_AP", "Сбросить");
        toolTipMain_AP.SetToolTip(buttonDepartmentResetFilters_AP, "Очистить поиск по кафедрам.");
        buttonDepartmentResetFilters_AP.Click += buttonDepartmentResetFilters_AP_Click;

        AddFilterControl(flowLayoutDepartmentFilters_AP, labelDepartmentSearchCaption_AP);
        AddFilterControl(flowLayoutDepartmentFilters_AP, textBoxDepartmentSearch_AP);
        AddFilterControl(flowLayoutDepartmentFilters_AP, buttonDepartmentResetFilters_AP);
        textBoxDepartmentSearch_AP.TextChanged += FilterControl_Changed;
        cardFiltersDepartments_AP.Controls.Add(flowLayoutDepartmentFilters_AP);

        splitContainerDepartments_AP = CreateSplitContainer("splitContainerDepartments_AP");
        panelDepartmentGridCard_AP = CreateGridCard("panelDepartmentGridCard_AP");
        dataGridViewDepartments_AP = CreateGrid(
            "dataGridViewDepartments_AP",
            "Кафедры: таблица записей",
            new ColumnSpec_AP("colDepartmentCode_AP", "Код", nameof(Project.V3.Lib.Models.DepartmentView.Code), 90, 12f),
            new ColumnSpec_AP("colDepartmentName_AP", "Название кафедры", nameof(Project.V3.Lib.Models.DepartmentView.Name), 240, 44f),
            new ColumnSpec_AP("colDepartmentHead_AP", "Заведующий", nameof(Project.V3.Lib.Models.DepartmentView.HeadTeacherName), 200, 30f),
            new ColumnSpec_AP("colDepartmentTeacherCount_AP", "Преподаватели", nameof(Project.V3.Lib.Models.DepartmentView.TeacherCount), 110, 14f, DataGridViewContentAlignment.MiddleCenter));
        dataGridViewDepartments_AP.ColumnHeaderMouseClick += dataGridViewDepartments_AP_ColumnHeaderMouseClick;
        dataGridViewDepartments_AP.SelectionChanged += dataGridViewDepartments_AP_SelectionChanged;
        toolTipMain_AP.SetToolTip(dataGridViewDepartments_AP,
            "Выберите кафедру для редактирования. Щёлкните заголовок столбца для сортировки.");
        panelDepartmentGridCard_AP.Controls.Add(dataGridViewDepartments_AP);
        splitContainerDepartments_AP.Panel1.Controls.Add(panelDepartmentGridCard_AP);
        splitContainerDepartments_AP.Panel2.Padding = new Padding(10, 0, 0, 0);

        panelDepartmentEditor_AP = CreateEditorCard("panelDepartmentEditor_AP");
        BuildDepartmentEditor(panelDepartmentEditor_AP);
        splitContainerDepartments_AP.Panel2.Controls.Add(panelDepartmentEditor_AP);

        tableLayoutDepartmentsPage_AP.Controls.Add(cardFiltersDepartments_AP, 0, 0);
        tableLayoutDepartmentsPage_AP.Controls.Add(splitContainerDepartments_AP, 0, 1);
        tabPageDepartments_AP.Controls.Add(tableLayoutDepartmentsPage_AP);
    }

    private void BuildDepartmentEditor(CardPanel_AP card)
    {
        tableLayoutDepartmentEditor_AP = CreateEditorLayout("tableLayoutDepartmentEditor_AP");
        labelDepartmentEditorTitle_AP = CreateEditorTitle("labelDepartmentEditorTitle_AP", "Карточка кафедры");
        labelDepartmentEditorSubtitle_AP = CreateEditorSubtitle("labelDepartmentEditorSubtitle_AP",
            "Заведующий выбирается из списка преподавателей. Код кафедры уникален.");
        var row = 0;
        AddEditorRow(tableLayoutDepartmentEditor_AP, labelDepartmentEditorTitle_AP, ref row);
        AddEditorRow(tableLayoutDepartmentEditor_AP, labelDepartmentEditorSubtitle_AP, ref row);

        labelDepartmentCodeCaption_AP = CreateFieldCaption("labelDepartmentCodeCaption_AP", "Код кафедры");
        textBoxDepartmentCode_AP = CreateFieldTextBox("textBoxDepartmentCode_AP");
        textBoxDepartmentCode_AP.MaxLength = 20;
        AddEditorField(tableLayoutDepartmentEditor_AP, labelDepartmentCodeCaption_AP, textBoxDepartmentCode_AP, ref row);

        labelDepartmentNameCaption_AP = CreateFieldCaption("labelDepartmentNameCaption_AP", "Название кафедры");
        textBoxDepartmentName_AP = CreateFieldTextBox("textBoxDepartmentName_AP");
        textBoxDepartmentName_AP.MaxLength = 200;
        AddEditorField(tableLayoutDepartmentEditor_AP, labelDepartmentNameCaption_AP, textBoxDepartmentName_AP, ref row);

        labelDepartmentHeadCaption_AP = CreateFieldCaption("labelDepartmentHeadCaption_AP", "Заведующий кафедрой");
        comboBoxDepartmentHead_AP = CreateEditorCombo("comboBoxDepartmentHead_AP");
        AddEditorField(tableLayoutDepartmentEditor_AP, labelDepartmentHeadCaption_AP, comboBoxDepartmentHead_AP, ref row);

        labelDepartmentTeacherCount_AP = new Label
        {
            Name = "labelDepartmentTeacherCount_AP",
            Text = "Преподавателей: 0",
            Dock = DockStyle.Fill,
            Height = 40,
            AutoSize = false,
            BackColor = ThemePalette_AP.AccentSoft,
            ForeColor = ThemePalette_AP.AccentDark,
            Font = ThemePalette_AP.CreateFont(8.5F),
            Padding = new Padding(10, 5, 10, 5),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 2, 0, 4)
        };
        AddEditorRow(tableLayoutDepartmentEditor_AP, labelDepartmentTeacherCount_AP, ref row);

        flowLayoutDepartmentActions_AP = CreateActionFlow("flowLayoutDepartmentActions_AP");
        buttonDepartmentNew_AP = CreateActionButton("buttonDepartmentNew_AP", "Новая", 76, ButtonKind_AP.Secondary);
        buttonDepartmentSave_AP = CreateActionButton("buttonDepartmentSave_AP", "Сохранить", 100, ButtonKind_AP.Primary);
        buttonDepartmentDelete_AP = CreateActionButton("buttonDepartmentDelete_AP", "Удалить", 90, ButtonKind_AP.Danger);
        buttonDepartmentClear_AP = CreateActionButton("buttonDepartmentClear_AP", "Очистить", 92, ButtonKind_AP.Secondary);
        toolTipMain_AP.SetToolTip(buttonDepartmentNew_AP, "Подготовить пустую карточку новой кафедры.");
        toolTipMain_AP.SetToolTip(buttonDepartmentSave_AP, "Проверить данные и сохранить кафедру.");
        toolTipMain_AP.SetToolTip(buttonDepartmentDelete_AP, "Удалить кафедру, если на ней нет преподавателей.");
        toolTipMain_AP.SetToolTip(buttonDepartmentClear_AP, "Очистить карточку и начать создание новой записи.");
        buttonDepartmentNew_AP.Click += buttonDepartmentNew_AP_Click;
        buttonDepartmentSave_AP.Click += buttonDepartmentSave_AP_Click;
        buttonDepartmentDelete_AP.Click += buttonDepartmentDelete_AP_Click;
        buttonDepartmentClear_AP.Click += buttonDepartmentClear_AP_Click;
        flowLayoutDepartmentActions_AP.Controls.AddRange(new Control[]
        {
            buttonDepartmentNew_AP, buttonDepartmentSave_AP, buttonDepartmentDelete_AP, buttonDepartmentClear_AP
        });
        AddEditorRow(tableLayoutDepartmentEditor_AP, flowLayoutDepartmentActions_AP, ref row);

        labelDepartmentEditorHint_AP = new Label
        {
            Name = "labelDepartmentEditorHint_AP",
            Text = "При изменении кода кафедры ссылки преподавателей обновляются автоматически.\r\nУдаление возможно только для кафедры без преподавателей.",
            Dock = DockStyle.Fill,
            AutoSize = false,
            Height = 48,
            ForeColor = ThemePalette_AP.TextMuted,
            Font = ThemePalette_AP.CreateFont(8.25F),
            Margin = new Padding(0, 8, 0, 0)
        };
        AddEditorRow(tableLayoutDepartmentEditor_AP, labelDepartmentEditorHint_AP, ref row);
        card.Controls.Add(tableLayoutDepartmentEditor_AP);
    }

    private void BuildRoomTab()
    {
        tableLayoutRoomsPage_AP = CreatePageLayout("tableLayoutRoomsPage_AP");
        cardFiltersRooms_AP = CreateFilterCard("cardFiltersRooms_AP");
        flowLayoutRoomFilters_AP = CreateFilterFlow("flowLayoutRoomFilters_AP");

        labelRoomSearchCaption_AP = CreateFilterCaption("labelRoomSearchCaption_AP", "Поиск");
        textBoxRoomSearch_AP = CreateFilterTextBox("textBoxRoomSearch_AP", 300);
        textBoxRoomSearch_AP.PlaceholderText = "Номер аудитории или корпус…";
        toolTipMain_AP.SetToolTip(textBoxRoomSearch_AP, "Поиск по номеру аудитории и корпусу.");

        buttonRoomResetFilters_AP = CreateSmallButton("buttonRoomResetFilters_AP", "Сбросить");
        toolTipMain_AP.SetToolTip(buttonRoomResetFilters_AP, "Очистить поиск по аудиториям.");
        buttonRoomResetFilters_AP.Click += buttonRoomResetFilters_AP_Click;

        AddFilterControl(flowLayoutRoomFilters_AP, labelRoomSearchCaption_AP);
        AddFilterControl(flowLayoutRoomFilters_AP, textBoxRoomSearch_AP);
        AddFilterControl(flowLayoutRoomFilters_AP, buttonRoomResetFilters_AP);
        textBoxRoomSearch_AP.TextChanged += FilterControl_Changed;
        cardFiltersRooms_AP.Controls.Add(flowLayoutRoomFilters_AP);

        splitContainerRooms_AP = CreateSplitContainer("splitContainerRooms_AP");
        panelRoomGridCard_AP = CreateGridCard("panelRoomGridCard_AP");
        dataGridViewRooms_AP = CreateGrid(
            "dataGridViewRooms_AP",
            "Аудитории: таблица записей",
            new ColumnSpec_AP("colRoomNumber_AP", "Номер", nameof(Project.V3.Lib.Models.RoomView.Number), 100, 14f),
            new ColumnSpec_AP("colRoomBuilding_AP", "Корпус", nameof(Project.V3.Lib.Models.RoomView.Building), 240, 44f),
            new ColumnSpec_AP("colRoomCapacity_AP", "Вместимость", nameof(Project.V3.Lib.Models.RoomView.Capacity), 120, 20f, DataGridViewContentAlignment.MiddleCenter),
            new ColumnSpec_AP("colRoomTeacherCount_AP", "Преподаватели", nameof(Project.V3.Lib.Models.RoomView.TeacherCount), 120, 22f, DataGridViewContentAlignment.MiddleCenter));
        dataGridViewRooms_AP.ColumnHeaderMouseClick += dataGridViewRooms_AP_ColumnHeaderMouseClick;
        dataGridViewRooms_AP.SelectionChanged += dataGridViewRooms_AP_SelectionChanged;
        toolTipMain_AP.SetToolTip(dataGridViewRooms_AP,
            "Выберите аудиторию для редактирования. Щёлкните заголовок столбца для сортировки.");
        panelRoomGridCard_AP.Controls.Add(dataGridViewRooms_AP);
        splitContainerRooms_AP.Panel1.Controls.Add(panelRoomGridCard_AP);
        splitContainerRooms_AP.Panel2.Padding = new Padding(10, 0, 0, 0);

        panelRoomEditor_AP = CreateEditorCard("panelRoomEditor_AP");
        BuildRoomEditor(panelRoomEditor_AP);
        splitContainerRooms_AP.Panel2.Controls.Add(panelRoomEditor_AP);

        tableLayoutRoomsPage_AP.Controls.Add(cardFiltersRooms_AP, 0, 0);
        tableLayoutRoomsPage_AP.Controls.Add(splitContainerRooms_AP, 0, 1);
        tabPageRooms_AP.Controls.Add(tableLayoutRoomsPage_AP);
    }

    private void BuildRoomEditor(CardPanel_AP card)
    {
        tableLayoutRoomEditor_AP = CreateEditorLayout("tableLayoutRoomEditor_AP");
        labelRoomEditorTitle_AP = CreateEditorTitle("labelRoomEditorTitle_AP", "Карточка аудитории");
        labelRoomEditorSubtitle_AP = CreateEditorSubtitle("labelRoomEditorSubtitle_AP",
            "Номер аудитории уникален. Вместимость используется в статистике.");
        var row = 0;
        AddEditorRow(tableLayoutRoomEditor_AP, labelRoomEditorTitle_AP, ref row);
        AddEditorRow(tableLayoutRoomEditor_AP, labelRoomEditorSubtitle_AP, ref row);

        labelRoomNumberCaption_AP = CreateFieldCaption("labelRoomNumberCaption_AP", "Номер аудитории");
        textBoxRoomNumber_AP = CreateFieldTextBox("textBoxRoomNumber_AP");
        textBoxRoomNumber_AP.MaxLength = 20;
        AddEditorField(tableLayoutRoomEditor_AP, labelRoomNumberCaption_AP, textBoxRoomNumber_AP, ref row);

        labelRoomBuildingCaption_AP = CreateFieldCaption("labelRoomBuildingCaption_AP", "Корпус");
        textBoxRoomBuilding_AP = CreateFieldTextBox("textBoxRoomBuilding_AP");
        textBoxRoomBuilding_AP.MaxLength = 150;
        AddEditorField(tableLayoutRoomEditor_AP, labelRoomBuildingCaption_AP, textBoxRoomBuilding_AP, ref row);

        labelRoomCapacityCaption_AP = CreateFieldCaption("labelRoomCapacityCaption_AP", "Вместимость, чел.");
        numericUpDownRoomCapacity_AP = CreateNumberInput("numericUpDownRoomCapacity_AP", 1, 10000, 25);
        AddEditorField(tableLayoutRoomEditor_AP, labelRoomCapacityCaption_AP, numericUpDownRoomCapacity_AP, ref row);

        labelRoomTeacherCount_AP = new Label
        {
            Name = "labelRoomTeacherCount_AP",
            Text = "Преподавателей: 0",
            Dock = DockStyle.Fill,
            Height = 40,
            AutoSize = false,
            BackColor = ThemePalette_AP.AccentSoft,
            ForeColor = ThemePalette_AP.AccentDark,
            Font = ThemePalette_AP.CreateFont(8.5F),
            Padding = new Padding(10, 5, 10, 5),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 2, 0, 4)
        };
        AddEditorRow(tableLayoutRoomEditor_AP, labelRoomTeacherCount_AP, ref row);

        flowLayoutRoomActions_AP = CreateActionFlow("flowLayoutRoomActions_AP");
        buttonRoomNew_AP = CreateActionButton("buttonRoomNew_AP", "Новая", 76, ButtonKind_AP.Secondary);
        buttonRoomSave_AP = CreateActionButton("buttonRoomSave_AP", "Сохранить", 100, ButtonKind_AP.Primary);
        buttonRoomDelete_AP = CreateActionButton("buttonRoomDelete_AP", "Удалить", 90, ButtonKind_AP.Danger);
        buttonRoomClear_AP = CreateActionButton("buttonRoomClear_AP", "Очистить", 92, ButtonKind_AP.Secondary);
        toolTipMain_AP.SetToolTip(buttonRoomNew_AP, "Подготовить пустую карточку новой аудитории.");
        toolTipMain_AP.SetToolTip(buttonRoomSave_AP, "Проверить данные и сохранить аудиторию.");
        toolTipMain_AP.SetToolTip(buttonRoomDelete_AP, "Удалить аудиторию, если в ней не проводятся занятия.");
        toolTipMain_AP.SetToolTip(buttonRoomClear_AP, "Очистить карточку и начать создание новой записи.");
        buttonRoomNew_AP.Click += buttonRoomNew_AP_Click;
        buttonRoomSave_AP.Click += buttonRoomSave_AP_Click;
        buttonRoomDelete_AP.Click += buttonRoomDelete_AP_Click;
        buttonRoomClear_AP.Click += buttonRoomClear_AP_Click;
        flowLayoutRoomActions_AP.Controls.AddRange(new Control[]
        {
            buttonRoomNew_AP, buttonRoomSave_AP, buttonRoomDelete_AP, buttonRoomClear_AP
        });
        AddEditorRow(tableLayoutRoomEditor_AP, flowLayoutRoomActions_AP, ref row);

        labelRoomEditorHint_AP = new Label
        {
            Name = "labelRoomEditorHint_AP",
            Text = "При изменении номера аудитории ссылки преподавателей обновляются автоматически.\r\nУдаление возможно только для аудитории без занятий.",
            Dock = DockStyle.Fill,
            AutoSize = false,
            Height = 48,
            ForeColor = ThemePalette_AP.TextMuted,
            Font = ThemePalette_AP.CreateFont(8.25F),
            Margin = new Padding(0, 8, 0, 0)
        };
        AddEditorRow(tableLayoutRoomEditor_AP, labelRoomEditorHint_AP, ref row);
        card.Controls.Add(tableLayoutRoomEditor_AP);
    }

    private void BuildStatusStrip()
    {
        statusStripMain_AP = new StatusStrip
        {
            Name = "statusStripMain_AP",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            SizingGrip = false,
            Padding = new Padding(10, 2, 10, 2),
            Font = ThemePalette_AP.CreateFont(8.75F)
        };
        toolStripStatusLabelMessage_AP = new ToolStripStatusLabel
        {
            Name = "toolStripStatusLabelMessage_AP",
            Text = "Готово",
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft
        };
        toolStripStatusLabelSort_AP = new ToolStripStatusLabel
        {
            Name = "toolStripStatusLabelSort_AP",
            Text = "Сортировка: —",
            ForeColor = ThemePalette_AP.TextSecondary,
            BorderSides = ToolStripStatusLabelBorderSides.Left,
            BorderStyle = Border3DStyle.Etched,
            Padding = new Padding(10, 0, 10, 0)
        };
        toolStripStatusLabelCount_AP = new ToolStripStatusLabel
        {
            Name = "toolStripStatusLabelCount_AP",
            Text = "Записей: 0",
            ForeColor = ThemePalette_AP.TextSecondary,
            BorderSides = ToolStripStatusLabelBorderSides.Left,
            BorderStyle = Border3DStyle.Etched,
            Padding = new Padding(10, 0, 0, 0)
        };
        statusStripMain_AP.Items.AddRange(new ToolStripItem[]
        {
            toolStripStatusLabelMessage_AP,
            toolStripStatusLabelSort_AP,
            toolStripStatusLabelCount_AP
        });
    }

    private static TableLayoutPanel CreatePageLayout(string name)
    {
        var layout = new TableLayoutPanel
        {
            Name = name,
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = ThemePalette_AP.WindowBackground,
            Padding = new Padding(12, 8, 12, 12),
            Margin = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        return layout;
    }

    private static CardPanel_AP CreateFilterCard(string name) => new()
    {
        Name = name,
        Dock = DockStyle.Fill,
        BackColor = Color.White,
        Margin = new Padding(0, 0, 0, 8),
        Padding = new Padding(2)
    };

    private static FlowLayoutPanel CreateFilterFlow(string name) => new()
    {
        Name = name,
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.LeftToRight,
        WrapContents = false,
        AutoScroll = true,
        BackColor = Color.White,
        Padding = new Padding(10, 8, 8, 6),
        Margin = Padding.Empty
    };

    private static Label CreateFilterCaption(string name, string text) => new()
    {
        Name = name,
        Text = text,
        AutoSize = true,
        Font = ThemePalette_AP.CreateFont(8.75F, FontStyle.Bold),
        ForeColor = ThemePalette_AP.TextSecondary,
        Margin = new Padding(0, 9, 6, 0)
    };

    private static TextBox CreateFilterTextBox(string name, int width) => new()
    {
        Name = name,
        Width = width,
        Font = ThemePalette_AP.CreateFont(9F),
        BorderStyle = BorderStyle.FixedSingle,
        Margin = new Padding(0, 3, 18, 0),
        AccessibleName = "Поле поиска"
    };

    private static ComboBox CreateFilterCombo(string name, int width) => new()
    {
        Name = name,
        Width = width,
        DropDownStyle = ComboBoxStyle.DropDownList,
        FlatStyle = FlatStyle.Standard,
        IntegralHeight = false,
        Font = ThemePalette_AP.CreateFont(9F),
        Margin = new Padding(0, 3, 18, 0)
    };

    private static Button CreateSmallButton(string name, string text) => new()
    {
        Name = name,
        Text = text,
        Width = 92,
        Height = 28,
        Margin = new Padding(0, 3, 0, 0),
        Font = ThemePalette_AP.CreateFont(8.75F),
        UseVisualStyleBackColor = false,
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.White,
        ForeColor = ThemePalette_AP.TextPrimary,
        FlatAppearance = { BorderSize = 1, BorderColor = ThemePalette_AP.Border }
    };

    private static void AddFilterControl(FlowLayoutPanel flow, Control control) => flow.Controls.Add(control);

    private static SplitContainer CreateSplitContainer(string name) => new()
    {
        Name = name,
        Dock = DockStyle.Fill,
        Orientation = Orientation.Vertical,
        FixedPanel = FixedPanel.Panel2,
        SplitterWidth = 8,
        BackColor = ThemePalette_AP.WindowBackground,
        Margin = Padding.Empty
    };

    private static CardPanel_AP CreateGridCard(string name) => new()
    {
        Name = name,
        Dock = DockStyle.Fill,
        BackColor = Color.White,
        Padding = new Padding(1),
        Margin = Padding.Empty
    };

    private sealed record ColumnSpec_AP(
        string Name,
        string Header,
        string Property,
        int MinimumWidth,
        float FillWeight,
        DataGridViewContentAlignment Alignment = DataGridViewContentAlignment.MiddleLeft);

    private static DataGridView CreateGrid(string name, string accessibleName, params ColumnSpec_AP[] columns)
    {
        var grid = new DataGridView
        {
            Name = name,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            AccessibleName = accessibleName
        };
        ThemePalette_AP.StyleGrid(grid);

        foreach (var column in columns)
        {
            var gridColumn = new DataGridViewTextBoxColumn
            {
                Name = column.Name,
                HeaderText = column.Header,
                DataPropertyName = column.Property,
                MinimumWidth = column.MinimumWidth,
                FillWeight = column.FillWeight,
                SortMode = DataGridViewColumnSortMode.Programmatic,
                Resizable = DataGridViewTriState.True,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = column.Alignment }
            };
            grid.Columns.Add(gridColumn);
        }

        return grid;
    }

    private static CardPanel_AP CreateEditorCard(string name) => new()
    {
        Name = name,
        Dock = DockStyle.Fill,
        BackColor = Color.White,
        AutoScroll = true,
        Padding = new Padding(1),
        Margin = Padding.Empty
    };

    private static TableLayoutPanel CreateEditorLayout(string name)
    {
        var layout = new TableLayoutPanel
        {
            Name = name,
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 0,
            Padding = new Padding(18, 14, 18, 12),
            Margin = Padding.Empty,
            BackColor = Color.White
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        return layout;
    }

    private static Label CreateEditorTitle(string name, string text) => new()
    {
        Name = name,
        Text = text,
        AutoSize = true,
        Font = ThemePalette_AP.CreateFont(14F, FontStyle.Bold),
        ForeColor = ThemePalette_AP.TextPrimary,
        Margin = new Padding(0, 0, 0, 1)
    };

    private static Label CreateEditorSubtitle(string name, string text) => new()
    {
        Name = name,
        Text = text,
        AutoSize = true,
        MaximumSize = new Size(390, 0),
        Font = ThemePalette_AP.CreateFont(8.5F),
        ForeColor = ThemePalette_AP.TextSecondary,
        Margin = new Padding(0, 0, 0, 8)
    };

    private static Label CreateFieldCaption(string name, string text) => new()
    {
        Name = name,
        Text = text,
        AutoSize = true,
        Font = ThemePalette_AP.CreateFont(8.75F, FontStyle.Bold),
        ForeColor = ThemePalette_AP.TextSecondary,
        Margin = new Padding(0, 4, 0, 3)
    };

    private static TextBox CreateFieldTextBox(string name, bool multiline = false) => new()
    {
        Name = name,
        Dock = DockStyle.Fill,
        Font = ThemePalette_AP.CreateFont(9.5F),
        BorderStyle = BorderStyle.FixedSingle,
        Multiline = multiline,
        Height = multiline ? 46 : 27,
        ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None,
        AcceptsReturn = multiline,
        WordWrap = multiline,
        Margin = new Padding(0, 0, 0, 0)
    };

    private static ComboBox CreateEditorCombo(string name, bool editable = false) => new()
    {
        Name = name,
        Dock = DockStyle.Fill,
        DropDownStyle = editable ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList,
        FlatStyle = FlatStyle.Standard,
        IntegralHeight = false,
        Font = ThemePalette_AP.CreateFont(9.5F),
        Margin = new Padding(0, 0, 0, 0)
    };

    private static NumericUpDown CreateNumberInput(string name, int minimum, int maximum, int value) => new()
    {
        Name = name,
        Dock = DockStyle.Fill,
        Minimum = minimum,
        Maximum = maximum,
        Value = value,
        Font = ThemePalette_AP.CreateFont(9.5F),
        BorderStyle = BorderStyle.FixedSingle,
        ThousandsSeparator = true,
        Margin = new Padding(0, 0, 0, 0)
    };

    private enum ButtonKind_AP
    {
        Primary,
        Secondary,
        Danger
    }

    private static Button CreateActionButton(string name, string text, int width, ButtonKind_AP kind)
    {
        var button = new Button
        {
            Name = name,
            Text = text,
            Width = width,
            Height = 32,
            Font = ThemePalette_AP.CreateFont(8.75F),
            Margin = new Padding(0, 0, 6, 6),
            UseVisualStyleBackColor = false
        };

        switch (kind)
        {
            case ButtonKind_AP.Primary:
                ThemePalette_AP.StylePrimaryButton(button);
                break;
            case ButtonKind_AP.Danger:
                ThemePalette_AP.StyleDangerButton(button);
                break;
            default:
                ThemePalette_AP.StyleSecondaryButton(button);
                break;
        }

        return button;
    }

    private static FlowLayoutPanel CreateActionFlow(string name) => new()
    {
        Name = name,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        FlowDirection = FlowDirection.LeftToRight,
        WrapContents = true,
        Dock = DockStyle.Fill,
        Margin = new Padding(0, 6, 0, 0),
        BackColor = Color.White,
        Padding = Padding.Empty
    };

    private static void AddEditorRow(TableLayoutPanel table, Control control, ref int row)
    {
        table.RowCount = row + 1;
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        control.Dock = DockStyle.Fill;
        table.Controls.Add(control, 0, row);
        row++;
    }

    private static void AddEditorField(
        TableLayoutPanel table,
        Label caption,
        Control input,
        ref int row)
    {
        AddEditorRow(table, caption, ref row);
        caption.Dock = DockStyle.Fill;
        input.Dock = DockStyle.Fill;
        AddEditorRow(table, input, ref row);
    }
}
