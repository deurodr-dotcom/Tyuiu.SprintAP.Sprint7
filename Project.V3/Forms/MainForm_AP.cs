using System.Globalization;
using Project.V3.Lib.Analytics;
using Project.V3.Lib.Models;
using Project.V3.Lib.Services;
using Project.V3.Lib.Storage;

namespace Project.V3.Forms;

public partial class MainForm_AP : Form
{
    private readonly UniversityService _service = new(new UniversityCsvRepository());

    private bool _isDirty;
    private bool _suppressSelection;
    private bool _suppressFilterEvents;
    private bool _suppressLookupEvents;

    private int? _teacherEditNumber;
    private bool _teacherCreating;
    private TeacherSortField _teacherSortField = TeacherSortField.Number;
    private bool _teacherSortAscending = true;

    private string? _subjectEditCode;
    private bool _subjectCreating;
    private SubjectSortField _subjectSortField = SubjectSortField.Code;
    private bool _subjectSortAscending = true;

    private string? _departmentEditCode;
    private bool _departmentCreating;
    private DepartmentSortField _departmentSortField = DepartmentSortField.Code;
    private bool _departmentSortAscending = true;

    private string? _roomEditNumber;
    private bool _roomCreating;
    private RoomSortField _roomSortField = RoomSortField.Number;
    private bool _roomSortAscending = true;

    public MainForm_AP()
    {
        InitializeComponent();
        ToolStripManager.Renderer = new ToolStripProfessionalRenderer(new OfficeColorTable_AP());
        Shown += (_, _) => AdjustInitialSplitLayout();
        LoadInitialData();
    }

    private void LoadInitialData()
    {
        var dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        var loaded = false;

        try
        {
            _service.Load(dataDirectory);
            loaded = true;
            SetStatus("Данные загружены из CSV-файлов.");
        }
        catch (FileNotFoundException)
        {
            _service.LoadDemoData();
            if (ContainsAnyDataFile(dataDirectory))
            {
                MessageBox.Show(
                    this,
                    "В папке Data найден неполный набор CSV-файлов. Загружен демонстрационный набор; " +
                    "существующие файлы не изменялись. Проверьте комплект файлов и повторите загрузку " +
                    "или сохраните данные в другую папку.",
                    "Неполный набор данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                SetDirty(true);
                SetStatus("Часть CSV-файлов отсутствует. Загружен демонстрационный набор.");
            }
            else
            {
                try
                {
                    _service.SaveAs(dataDirectory);
                    SetStatus("Созданы демонстрационные данные и сохранены в папку Data.");
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    MessageBox.Show(
                        this,
                        "Не удалось создать файлы демонстрационных данных:\n\n" + exception.Message +
                        "\n\nДанные доступны в памяти. Используйте «Сохранить как…», чтобы выбрать другую папку.",
                        "Первый запуск",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    SetDirty(true);
                    SetStatus("Демонстрационные данные созданы в памяти. Требуется сохранение.");
                }
            }
        }
        catch (Exception exception) when (exception is DataFileException or UniversityValidationException or IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(
                this,
                "Не удалось прочитать CSV-файлы:\n\n" + exception.Message +
                "\n\nЗагружен демонстрационный набор. Исходные файлы не перезаписываются. " +
                "Используйте «Сохранить как…», чтобы выбрать другую папку.",
                "Ошибка загрузки данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _service.LoadDemoData();
            SetDirty(true);
            SetStatus("Загружен демонстрационный набор из-за ошибки чтения CSV.");
        }

        RebuildLookups();
        ResetAllEditorKeys();
        RefreshAllGrids(selectFirst: true);
        SetDirty(!loaded && _isDirty);
        UpdateDataPath();
        UpdateWindowTitle();
    }

    private static bool ContainsAnyDataFile(string directory) =>
        File.Exists(Path.Combine(directory, UniversityCsvRepository.TeachersFileName)) ||
        File.Exists(Path.Combine(directory, UniversityCsvRepository.SubjectsFileName)) ||
        File.Exists(Path.Combine(directory, UniversityCsvRepository.DepartmentsFileName)) ||
        File.Exists(Path.Combine(directory, UniversityCsvRepository.RoomsFileName));

    private void ResetAllEditorKeys()
    {
        _teacherCreating = false;
        _teacherEditNumber = null;
        _subjectCreating = false;
        _subjectEditCode = null;
        _departmentCreating = false;
        _departmentEditCode = null;
        _roomCreating = false;
        _roomEditNumber = null;
    }

    private void AdjustInitialSplitLayout()
    {
        foreach (var split in new[]
                 {
                     splitContainerTeachers_AP,
                     splitContainerSubjects_AP,
                     splitContainerDepartments_AP,
                     splitContainerRooms_AP
                 })
        {
            if (split.Width <= 0 || split.IsSplitterFixed)
            {
                continue;
            }

            const int desiredEditorWidth = 455;
            const int minimumGridWidth = 520;
            const int minimumEditorWidth = 400;

            var available = split.Width - split.SplitterWidth;
            if (available < minimumGridWidth + minimumEditorWidth + 12)
            {
                continue;
            }

            var distance = Math.Clamp(
                available - desiredEditorWidth,
                minimumGridWidth,
                available - minimumEditorWidth);

            try
            {
                split.Panel1MinSize = 0;
                split.Panel2MinSize = 0;
                split.SplitterDistance = distance;
                split.Panel1MinSize = minimumGridWidth;
                split.Panel2MinSize = minimumEditorWidth;
            }
            catch (InvalidOperationException)
            {
                // Скрытая вкладка может ещё не получить итоговый размер.
            }
        }
    }

    private void RebuildLookups()
    {
        _suppressFilterEvents = true;
        _suppressLookupEvents = true;

        try
        {
            var selectedDepartmentFilter = GetComboString(comboBoxTeacherFilterDepartment_AP);
            var selectedPositionFilter = GetComboString(comboBoxTeacherFilterPosition_AP);
            var selectedControlFilter = GetComboString(comboBoxSubjectFilterControl_AP);

            comboBoxTeacherFilterDepartment_AP.BeginUpdate();
            comboBoxTeacherFilterDepartment_AP.Items.Clear();
            comboBoxTeacherFilterDepartment_AP.Items.Add(new ComboItem_AP(null, "Все кафедры"));
            foreach (var department in _service.Departments.OrderBy(item => item.Name, StringComparer.CurrentCultureIgnoreCase))
            {
                comboBoxTeacherFilterDepartment_AP.Items.Add(
                    new ComboItem_AP(department.Code, $"{department.Code} — {department.Name}"));
            }
            comboBoxTeacherFilterDepartment_AP.EndUpdate();

            comboBoxTeacherFilterPosition_AP.BeginUpdate();
            comboBoxTeacherFilterPosition_AP.Items.Clear();
            comboBoxTeacherFilterPosition_AP.Items.Add(new ComboItem_AP(null, "Все должности"));
            foreach (var position in _service.GetPositions())
            {
                comboBoxTeacherFilterPosition_AP.Items.Add(new ComboItem_AP(position, position));
            }
            comboBoxTeacherFilterPosition_AP.EndUpdate();

            comboBoxSubjectFilterControl_AP.BeginUpdate();
            comboBoxSubjectFilterControl_AP.Items.Clear();
            comboBoxSubjectFilterControl_AP.Items.Add(new ComboItem_AP(null, "Все типы контроля"));
            foreach (var controlType in _service.GetControlTypes())
            {
                comboBoxSubjectFilterControl_AP.Items.Add(new ComboItem_AP(controlType, controlType));
            }
            comboBoxSubjectFilterControl_AP.EndUpdate();

            SelectComboValue(comboBoxTeacherFilterDepartment_AP, selectedDepartmentFilter);
            SelectComboValue(comboBoxTeacherFilterPosition_AP, selectedPositionFilter);
            SelectComboValue(comboBoxSubjectFilterControl_AP, selectedControlFilter);

            var selectedDepartment = GetComboString(comboBoxTeacherDepartment_AP);
            var selectedSubject = GetComboString(comboBoxTeacherSubject_AP);
            var selectedRoom = GetComboString(comboBoxTeacherRoom_AP);
            var selectedPositionText = comboBoxTeacherPosition_AP.Text;
            var selectedControl = GetComboString(comboBoxSubjectControl_AP);
            var selectedHead = GetComboInt(comboBoxDepartmentHead_AP);

            comboBoxTeacherDepartment_AP.BeginUpdate();
            comboBoxTeacherDepartment_AP.Items.Clear();
            comboBoxTeacherDepartment_AP.Items.Add(new ComboItem_AP(null, "— выберите кафедру —"));
            foreach (var department in _service.Departments.OrderBy(item => item.Name, StringComparer.CurrentCultureIgnoreCase))
            {
                comboBoxTeacherDepartment_AP.Items.Add(
                    new ComboItem_AP(department.Code, $"{department.Code} — {department.Name}"));
            }
            comboBoxTeacherDepartment_AP.EndUpdate();

            comboBoxTeacherSubject_AP.BeginUpdate();
            comboBoxTeacherSubject_AP.Items.Clear();
            comboBoxTeacherSubject_AP.Items.Add(new ComboItem_AP(null, "— выберите дисциплину —"));
            foreach (var subject in _service.Subjects.OrderBy(item => item.Title, StringComparer.CurrentCultureIgnoreCase))
            {
                comboBoxTeacherSubject_AP.Items.Add(
                    new ComboItem_AP(subject.Code, $"{subject.Code} — {subject.Title}"));
            }
            comboBoxTeacherSubject_AP.EndUpdate();

            comboBoxTeacherRoom_AP.BeginUpdate();
            comboBoxTeacherRoom_AP.Items.Clear();
            comboBoxTeacherRoom_AP.Items.Add(new ComboItem_AP(null, "— выберите аудиторию —"));
            foreach (var room in _service.Rooms.OrderBy(item => item.Number, StringComparer.CurrentCultureIgnoreCase))
            {
                comboBoxTeacherRoom_AP.Items.Add(
                    new ComboItem_AP(room.Number, $"{room.Number} — {room.Building}"));
            }
            comboBoxTeacherRoom_AP.EndUpdate();

            comboBoxTeacherPosition_AP.BeginUpdate();
            comboBoxTeacherPosition_AP.Items.Clear();
            comboBoxTeacherPosition_AP.Items.AddRange(_service.GetPositions().Cast<object>().ToArray());
            comboBoxTeacherPosition_AP.EndUpdate();
            comboBoxTeacherPosition_AP.Text = selectedPositionText;

            comboBoxSubjectControl_AP.BeginUpdate();
            comboBoxSubjectControl_AP.Items.Clear();
            comboBoxSubjectControl_AP.Items.AddRange(_service.GetControlTypes().Cast<object>().ToArray());
            comboBoxSubjectControl_AP.EndUpdate();

            comboBoxDepartmentHead_AP.BeginUpdate();
            comboBoxDepartmentHead_AP.Items.Clear();
            comboBoxDepartmentHead_AP.Items.Add(new ComboItem_AP(null, "— не назначен —"));
            foreach (var teacher in _service.Teachers.OrderBy(item => item.Number))
            {
                comboBoxDepartmentHead_AP.Items.Add(
                    new ComboItem_AP(teacher.Number, $"{teacher.Number} — {teacher.FullName}"));
            }
            comboBoxDepartmentHead_AP.EndUpdate();

            SelectComboValue(comboBoxTeacherDepartment_AP, selectedDepartment);
            SelectComboValue(comboBoxTeacherSubject_AP, selectedSubject);
            SelectComboValue(comboBoxTeacherRoom_AP, selectedRoom);
            SelectComboValue(comboBoxSubjectControl_AP, selectedControl);
            SelectComboValue(comboBoxDepartmentHead_AP, selectedHead);
        }
        finally
        {
            _suppressLookupEvents = false;
            _suppressFilterEvents = false;
        }
    }

    private void RefreshAllGrids(bool selectFirst)
    {
        RefreshTeacherGrid(selectFirst);
        RefreshSubjectGrid(selectFirst);
        RefreshDepartmentGrid(selectFirst);
        RefreshRoomGrid(selectFirst);
        UpdateStatusCounts();
        UpdateSortStatus();
    }

    private void RefreshTeacherGrid(bool selectFirst)
    {
        var rows = _service.QueryTeachers(
            textBoxTeacherSearch_AP.Text,
            GetComboString(comboBoxTeacherFilterDepartment_AP),
            GetComboString(comboBoxTeacherFilterPosition_AP),
            _teacherSortField,
            _teacherSortAscending).ToList();

        _suppressSelection = true;
        dataGridViewTeachers_AP.DataSource = null;
        dataGridViewTeachers_AP.DataSource = rows;
        dataGridViewTeachers_AP.ClearSelection();

        TeacherView? target = null;
        if (!_teacherCreating && _teacherEditNumber is int number)
        {
            target = rows.FirstOrDefault(view => view.Number == number);
        }

        if (target is null && selectFirst && !_teacherCreating && rows.Count > 0)
        {
            target = rows[0];
        }

        if (target is not null)
        {
            var index = rows.IndexOf(target);
            var row = dataGridViewTeachers_AP.Rows[index];
            dataGridViewTeachers_AP.CurrentCell = row.Cells[0];
            row.Selected = true;
        }

        _suppressSelection = false;
        UpdateSortGlyphs(dataGridViewTeachers_AP, (int)_teacherSortField, _teacherSortAscending);

        if (target is not null)
        {
            LoadTeacherEditor(target);
        }
    }

    private void RefreshSubjectGrid(bool selectFirst)
    {
        var rows = _service.QuerySubjects(
            textBoxSubjectSearch_AP.Text,
            GetComboString(comboBoxSubjectFilterControl_AP),
            _subjectSortField,
            _subjectSortAscending).ToList();

        _suppressSelection = true;
        dataGridViewSubjects_AP.DataSource = null;
        dataGridViewSubjects_AP.DataSource = rows;
        dataGridViewSubjects_AP.ClearSelection();

        SubjectView? target = null;
        if (!_subjectCreating && _subjectEditCode is not null)
        {
            target = rows.FirstOrDefault(view =>
                string.Equals(view.Code, _subjectEditCode, StringComparison.OrdinalIgnoreCase));
        }

        if (target is null && selectFirst && !_subjectCreating && rows.Count > 0)
        {
            target = rows[0];
        }

        if (target is not null)
        {
            var index = rows.IndexOf(target);
            var row = dataGridViewSubjects_AP.Rows[index];
            dataGridViewSubjects_AP.CurrentCell = row.Cells[0];
            row.Selected = true;
        }

        _suppressSelection = false;
        UpdateSortGlyphs(dataGridViewSubjects_AP, (int)_subjectSortField, _subjectSortAscending);

        if (target is not null)
        {
            LoadSubjectEditor(target);
        }
    }

    private void RefreshDepartmentGrid(bool selectFirst)
    {
        var rows = _service.QueryDepartments(
            textBoxDepartmentSearch_AP.Text,
            _departmentSortField,
            _departmentSortAscending).ToList();

        _suppressSelection = true;
        dataGridViewDepartments_AP.DataSource = null;
        dataGridViewDepartments_AP.DataSource = rows;
        dataGridViewDepartments_AP.ClearSelection();

        DepartmentView? target = null;
        if (!_departmentCreating && _departmentEditCode is not null)
        {
            target = rows.FirstOrDefault(view =>
                string.Equals(view.Code, _departmentEditCode, StringComparison.OrdinalIgnoreCase));
        }

        if (target is null && selectFirst && !_departmentCreating && rows.Count > 0)
        {
            target = rows[0];
        }

        if (target is not null)
        {
            var index = rows.IndexOf(target);
            var row = dataGridViewDepartments_AP.Rows[index];
            dataGridViewDepartments_AP.CurrentCell = row.Cells[0];
            row.Selected = true;
        }

        _suppressSelection = false;
        UpdateSortGlyphs(dataGridViewDepartments_AP, (int)_departmentSortField, _departmentSortAscending);

        if (target is not null)
        {
            LoadDepartmentEditor(target);
        }
    }

    private void RefreshRoomGrid(bool selectFirst)
    {
        var rows = _service.QueryRooms(
            textBoxRoomSearch_AP.Text,
            _roomSortField,
            _roomSortAscending).ToList();

        _suppressSelection = true;
        dataGridViewRooms_AP.DataSource = null;
        dataGridViewRooms_AP.DataSource = rows;
        dataGridViewRooms_AP.ClearSelection();

        RoomView? target = null;
        if (!_roomCreating && _roomEditNumber is not null)
        {
            target = rows.FirstOrDefault(view =>
                string.Equals(view.Number, _roomEditNumber, StringComparison.OrdinalIgnoreCase));
        }

        if (target is null && selectFirst && !_roomCreating && rows.Count > 0)
        {
            target = rows[0];
        }

        if (target is not null)
        {
            var index = rows.IndexOf(target);
            var row = dataGridViewRooms_AP.Rows[index];
            dataGridViewRooms_AP.CurrentCell = row.Cells[0];
            row.Selected = true;
        }

        _suppressSelection = false;
        UpdateSortGlyphs(dataGridViewRooms_AP, (int)_roomSortField, _roomSortAscending);

        if (target is not null)
        {
            LoadRoomEditor(target);
        }
    }

    private static void UpdateSortGlyphs(DataGridView grid, int columnIndex, bool ascending)
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.HeaderCell.SortGlyphDirection = SortOrder.None;
        }

        if (columnIndex >= 0 && columnIndex < grid.Columns.Count)
        {
            grid.Columns[columnIndex].HeaderCell.SortGlyphDirection =
                ascending ? SortOrder.Ascending : SortOrder.Descending;
        }
    }

    private void LoadTeacherEditor(TeacherView view)
    {
        _suppressLookupEvents = true;
        try
        {
            _teacherCreating = false;
            _teacherEditNumber = view.Number;
            textBoxTeacherNumber_AP.Text = view.Number.ToString(CultureInfo.CurrentCulture);
            textBoxTeacherFullName_AP.Text = view.FullName;
            textBoxTeacherAddress_AP.Text = view.Address;
            comboBoxTeacherPosition_AP.Text = view.Position;
            SelectComboValue(comboBoxTeacherDepartment_AP, view.DepartmentCode);
            SelectComboValue(comboBoxTeacherSubject_AP, view.SubjectCode);
            SelectComboValue(comboBoxTeacherRoom_AP, view.RoomNumber);
        }
        finally
        {
            _suppressLookupEvents = false;
        }

        UpdateTeacherDetails();
        UpdateStatusCounts();
    }

    private void LoadSubjectEditor(SubjectView view)
    {
        _subjectCreating = false;
        _subjectEditCode = view.Code;
        textBoxSubjectCode_AP.Text = view.Code;
        textBoxSubjectTitle_AP.Text = view.Title;
        numericUpDownSubjectHours_AP.Value = Math.Clamp(view.Hours, 1, 1000);
        SelectComboValue(comboBoxSubjectControl_AP, view.ControlType);
        textBoxSubjectSection_AP.Text = view.Section;
        labelSubjectTeacherCount_AP.Text = $"Преподавателей: {view.TeacherCount}";
    }

    private void LoadDepartmentEditor(DepartmentView view)
    {
        _departmentCreating = false;
        _departmentEditCode = view.Code;
        textBoxDepartmentCode_AP.Text = view.Code;
        textBoxDepartmentName_AP.Text = view.Name;
        SelectComboValue(comboBoxDepartmentHead_AP, view.HeadTeacherNumber);
        labelDepartmentTeacherCount_AP.Text = $"Преподавателей: {view.TeacherCount}";
    }

    private void LoadRoomEditor(RoomView view)
    {
        _roomCreating = false;
        _roomEditNumber = view.Number;
        textBoxRoomNumber_AP.Text = view.Number;
        textBoxRoomBuilding_AP.Text = view.Building;
        numericUpDownRoomCapacity_AP.Value = Math.Clamp(view.Capacity, 1, 10000);
        labelRoomTeacherCount_AP.Text = $"Преподавателей: {view.TeacherCount}";
    }

    private void UpdateTeacherDetails()
    {
        var subjectCode = GetComboString(comboBoxTeacherSubject_AP);
        var subject = _service.Subjects.FirstOrDefault(item =>
            string.Equals(item.Code, subjectCode, StringComparison.OrdinalIgnoreCase));

        labelTeacherDetails_AP.Text = subject is null
            ? "Выберите дисциплину, чтобы увидеть часы и тип контроля."
            : $"{subject.Hours} ч · {subject.ControlType} · Раздел: {subject.Section}";
    }

    private void BeginNewTeacher(bool focus)
    {
        _suppressLookupEvents = true;
        _suppressSelection = true;
        try
        {
            dataGridViewTeachers_AP.ClearSelection();
            _teacherCreating = true;
            _teacherEditNumber = null;
            textBoxTeacherNumber_AP.Text = "авто";
            textBoxTeacherFullName_AP.Clear();
            textBoxTeacherAddress_AP.Clear();
            comboBoxTeacherPosition_AP.Text = string.Empty;
            SelectComboValue(comboBoxTeacherDepartment_AP, null);
            SelectComboValue(comboBoxTeacherSubject_AP, null);
            SelectComboValue(comboBoxTeacherRoom_AP, null);
            labelTeacherDetails_AP.Text = "Выберите дисциплину, чтобы увидеть часы и тип контроля.";
        }
        finally
        {
            _suppressSelection = false;
            _suppressLookupEvents = false;
        }

        SetStatus("Новый преподаватель: заполните поля и нажмите «Сохранить».");
        if (focus)
        {
            textBoxTeacherFullName_AP.Focus();
        }
    }

    private void BeginNewSubject(bool focus)
    {
        _suppressSelection = true;
        try
        {
            dataGridViewSubjects_AP.ClearSelection();
            _subjectCreating = true;
            _subjectEditCode = null;
            textBoxSubjectCode_AP.Clear();
            textBoxSubjectTitle_AP.Clear();
            numericUpDownSubjectHours_AP.Value = 72;
            SelectComboValue(comboBoxSubjectControl_AP, "Экзамен");
            textBoxSubjectSection_AP.Clear();
            labelSubjectTeacherCount_AP.Text = "Преподавателей: 0";
        }
        finally
        {
            _suppressSelection = false;
        }

        SetStatus("Новая дисциплина: заполните поля и нажмите «Сохранить».");
        if (focus)
        {
            textBoxSubjectCode_AP.Focus();
        }
    }

    private void BeginNewDepartment(bool focus)
    {
        _suppressSelection = true;
        try
        {
            dataGridViewDepartments_AP.ClearSelection();
            _departmentCreating = true;
            _departmentEditCode = null;
            textBoxDepartmentCode_AP.Clear();
            textBoxDepartmentName_AP.Clear();
            SelectComboValue(comboBoxDepartmentHead_AP, null);
            labelDepartmentTeacherCount_AP.Text = "Преподавателей: 0";
        }
        finally
        {
            _suppressSelection = false;
        }

        SetStatus("Новая кафедра: заполните поля и нажмите «Сохранить».");
        if (focus)
        {
            textBoxDepartmentCode_AP.Focus();
        }
    }

    private void BeginNewRoom(bool focus)
    {
        _suppressSelection = true;
        try
        {
            dataGridViewRooms_AP.ClearSelection();
            _roomCreating = true;
            _roomEditNumber = null;
            textBoxRoomNumber_AP.Clear();
            textBoxRoomBuilding_AP.Clear();
            numericUpDownRoomCapacity_AP.Value = 25;
            labelRoomTeacherCount_AP.Text = "Преподавателей: 0";
        }
        finally
        {
            _suppressSelection = false;
        }

        SetStatus("Новая аудитория: заполните поля и нажмите «Сохранить».");
        if (focus)
        {
            textBoxRoomNumber_AP.Focus();
        }
    }

    private void SaveTeacher()
    {
        try
        {
            var teacher = new Teacher
            {
                Number = _teacherCreating
                    ? 0
                    : int.TryParse(textBoxTeacherNumber_AP.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var number)
                        ? number
                        : _teacherEditNumber ?? 0,
                FullName = textBoxTeacherFullName_AP.Text,
                Address = textBoxTeacherAddress_AP.Text,
                Position = comboBoxTeacherPosition_AP.Text,
                DepartmentCode = GetComboString(comboBoxTeacherDepartment_AP) ?? string.Empty,
                SubjectCode = GetComboString(comboBoxTeacherSubject_AP) ?? string.Empty,
                RoomNumber = GetComboString(comboBoxTeacherRoom_AP) ?? string.Empty
            };

            if (_teacherCreating)
            {
                var added = _service.AddTeacher(teacher);
                _teacherCreating = false;
                _teacherEditNumber = added.Number;
                MarkDirty();
                RebuildLookups();
                RefreshAllGrids(selectFirst: false);
                SetStatus($"Преподаватель «{added.FullName}» добавлен. Номер: {added.Number}.");
            }
            else if (_teacherEditNumber is int originalNumber)
            {
                var updated = _service.UpdateTeacher(teacher, originalNumber);
                _teacherEditNumber = updated.Number;
                MarkDirty();
                RebuildLookups();
                RefreshAllGrids(selectFirst: false);
                SetStatus($"Данные преподавателя «{updated.FullName}» сохранены.");
            }
            else
            {
                SetStatus("Выберите запись в таблице или создайте новую.");
            }
        }
        catch (UniversityValidationException exception)
        {
            ShowValidationError(exception.Message);
        }
        catch (Exception exception)
        {
            ShowUnexpectedError("Не удалось сохранить преподавателя", exception);
        }
    }

    private void SaveSubject()
    {
        try
        {
            var subject = new Subject
            {
                Code = textBoxSubjectCode_AP.Text,
                Title = textBoxSubjectTitle_AP.Text,
                Hours = (int)numericUpDownSubjectHours_AP.Value,
                ControlType = GetComboString(comboBoxSubjectControl_AP) ?? string.Empty,
                Section = textBoxSubjectSection_AP.Text
            };

            if (_subjectCreating)
            {
                var added = _service.AddSubject(subject);
                _subjectCreating = false;
                _subjectEditCode = added.Code;
                MarkDirty();
                RebuildLookups();
                RefreshAllGrids(selectFirst: false);
                SetStatus($"Дисциплина «{added.Title}» добавлена.");
            }
            else if (_subjectEditCode is not null)
            {
                var updated = _service.UpdateSubject(subject, _subjectEditCode);
                _subjectEditCode = updated.Code;
                MarkDirty();
                RebuildLookups();
                RefreshAllGrids(selectFirst: false);
                SetStatus($"Дисциплина «{updated.Title}» сохранена.");
            }
            else
            {
                SetStatus("Выберите запись в таблице или создайте новую.");
            }
        }
        catch (UniversityValidationException exception)
        {
            ShowValidationError(exception.Message);
        }
        catch (Exception exception)
        {
            ShowUnexpectedError("Не удалось сохранить дисциплину", exception);
        }
    }

    private void SaveDepartment()
    {
        try
        {
            var department = new Department
            {
                Code = textBoxDepartmentCode_AP.Text,
                Name = textBoxDepartmentName_AP.Text,
                HeadTeacherNumber = GetComboInt(comboBoxDepartmentHead_AP)
            };

            if (_departmentCreating)
            {
                var added = _service.AddDepartment(department);
                _departmentCreating = false;
                _departmentEditCode = added.Code;
                MarkDirty();
                RebuildLookups();
                RefreshAllGrids(selectFirst: false);
                SetStatus($"Кафедра «{added.Name}» добавлена.");
            }
            else if (_departmentEditCode is not null)
            {
                var updated = _service.UpdateDepartment(department, _departmentEditCode);
                _departmentEditCode = updated.Code;
                MarkDirty();
                RebuildLookups();
                RefreshAllGrids(selectFirst: false);
                SetStatus($"Кафедра «{updated.Name}» сохранена.");
            }
            else
            {
                SetStatus("Выберите запись в таблице или создайте новую.");
            }
        }
        catch (UniversityValidationException exception)
        {
            ShowValidationError(exception.Message);
        }
        catch (Exception exception)
        {
            ShowUnexpectedError("Не удалось сохранить кафедру", exception);
        }
    }

    private void SaveRoom()
    {
        try
        {
            var room = new Room
            {
                Number = textBoxRoomNumber_AP.Text,
                Building = textBoxRoomBuilding_AP.Text,
                Capacity = (int)numericUpDownRoomCapacity_AP.Value
            };

            if (_roomCreating)
            {
                var added = _service.AddRoom(room);
                _roomCreating = false;
                _roomEditNumber = added.Number;
                MarkDirty();
                RebuildLookups();
                RefreshAllGrids(selectFirst: false);
                SetStatus($"Аудитория «{added.Number}» добавлена.");
            }
            else if (_roomEditNumber is not null)
            {
                var updated = _service.UpdateRoom(room, _roomEditNumber);
                _roomEditNumber = updated.Number;
                MarkDirty();
                RebuildLookups();
                RefreshAllGrids(selectFirst: false);
                SetStatus($"Аудитория «{updated.Number}» сохранена.");
            }
            else
            {
                SetStatus("Выберите запись в таблице или создайте новую.");
            }
        }
        catch (UniversityValidationException exception)
        {
            ShowValidationError(exception.Message);
        }
        catch (Exception exception)
        {
            ShowUnexpectedError("Не удалось сохранить аудиторию", exception);
        }
    }

    private void DeleteTeacher()
    {
        if (_teacherCreating || _teacherEditNumber is not int number)
        {
            SetStatus("Выберите преподавателя для удаления.");
            return;
        }

        var teacher = _service.Teachers.FirstOrDefault(item => item.Number == number);
        if (teacher is null)
        {
            SetStatus("Запись не найдена.");
            return;
        }

        var confirmation = MessageBox.Show(
            this,
            $"Удалить преподавателя «{teacher.FullName}»?\r\n\r\n" +
            "Если он заведовал кафедрой, ссылка на заведующего будет очищена.",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _service.DeleteTeacher(number);
            _teacherCreating = false;
            _teacherEditNumber = null;
            MarkDirty();
            RebuildLookups();
            RefreshAllGrids(selectFirst: true);
            SetStatus($"Преподаватель «{teacher.FullName}» удалён.");
        }
        catch (UniversityValidationException exception)
        {
            ShowValidationError(exception.Message);
        }
        catch (Exception exception)
        {
            ShowUnexpectedError("Не удалось удалить преподавателя", exception);
        }
    }

    private void DeleteSubject()
    {
        if (_subjectCreating || _subjectEditCode is null)
        {
            SetStatus("Выберите дисциплину для удаления.");
            return;
        }

        var subject = _service.Subjects.FirstOrDefault(item =>
            string.Equals(item.Code, _subjectEditCode, StringComparison.OrdinalIgnoreCase));
        if (subject is null)
        {
            SetStatus("Запись не найдена.");
            return;
        }

        var confirmation = MessageBox.Show(
            this,
            $"Удалить дисциплину «{subject.Code} — {subject.Title}»?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _service.DeleteSubject(subject.Code);
            _subjectCreating = false;
            _subjectEditCode = null;
            MarkDirty();
            RebuildLookups();
            RefreshAllGrids(selectFirst: true);
            SetStatus($"Дисциплина «{subject.Title}» удалена.");
        }
        catch (UniversityValidationException exception)
        {
            ShowValidationError(exception.Message);
        }
        catch (Exception exception)
        {
            ShowUnexpectedError("Не удалось удалить дисциплину", exception);
        }
    }

    private void DeleteDepartment()
    {
        if (_departmentCreating || _departmentEditCode is null)
        {
            SetStatus("Выберите кафедру для удаления.");
            return;
        }

        var department = _service.Departments.FirstOrDefault(item =>
            string.Equals(item.Code, _departmentEditCode, StringComparison.OrdinalIgnoreCase));
        if (department is null)
        {
            SetStatus("Запись не найдена.");
            return;
        }

        var confirmation = MessageBox.Show(
            this,
            $"Удалить кафедру «{department.Code} — {department.Name}»?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _service.DeleteDepartment(department.Code);
            _departmentCreating = false;
            _departmentEditCode = null;
            MarkDirty();
            RebuildLookups();
            RefreshAllGrids(selectFirst: true);
            SetStatus($"Кафедра «{department.Name}» удалена.");
        }
        catch (UniversityValidationException exception)
        {
            ShowValidationError(exception.Message);
        }
        catch (Exception exception)
        {
            ShowUnexpectedError("Не удалось удалить кафедру", exception);
        }
    }

    private void DeleteRoom()
    {
        if (_roomCreating || _roomEditNumber is null)
        {
            SetStatus("Выберите аудиторию для удаления.");
            return;
        }

        var room = _service.Rooms.FirstOrDefault(item =>
            string.Equals(item.Number, _roomEditNumber, StringComparison.OrdinalIgnoreCase));
        if (room is null)
        {
            SetStatus("Запись не найдена.");
            return;
        }

        var confirmation = MessageBox.Show(
            this,
            $"Удалить аудиторию «{room.Number} — {room.Building}»?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _service.DeleteRoom(room.Number);
            _roomCreating = false;
            _roomEditNumber = null;
            MarkDirty();
            RebuildLookups();
            RefreshAllGrids(selectFirst: true);
            SetStatus($"Аудитория «{room.Number}» удалена.");
        }
        catch (UniversityValidationException exception)
        {
            ShowValidationError(exception.Message);
        }
        catch (Exception exception)
        {
            ShowUnexpectedError("Не удалось удалить аудиторию", exception);
        }
    }

    private void SaveCurrentRecord()
    {
        switch (tabControlSections_AP.SelectedIndex)
        {
            case 0:
                SaveTeacher();
                break;
            case 1:
                SaveSubject();
                break;
            case 2:
                SaveDepartment();
                break;
            case 3:
                SaveRoom();
                break;
        }
    }

    private void AddCurrentRecord()
    {
        switch (tabControlSections_AP.SelectedIndex)
        {
            case 0:
                BeginNewTeacher(focus: true);
                break;
            case 1:
                BeginNewSubject(focus: true);
                break;
            case 2:
                BeginNewDepartment(focus: true);
                break;
            case 3:
                BeginNewRoom(focus: true);
                break;
        }
    }

    private void DeleteCurrentRecord()
    {
        switch (tabControlSections_AP.SelectedIndex)
        {
            case 0:
                DeleteTeacher();
                break;
            case 1:
                DeleteSubject();
                break;
            case 2:
                DeleteDepartment();
                break;
            case 3:
                DeleteRoom();
                break;
        }
    }

    private void ClearCurrentForm()
    {
        switch (tabControlSections_AP.SelectedIndex)
        {
            case 0:
                BeginNewTeacher(focus: true);
                break;
            case 1:
                BeginNewSubject(focus: true);
                break;
            case 2:
                BeginNewDepartment(focus: true);
                break;
            case 3:
                BeginNewRoom(focus: true);
                break;
        }
    }

    private void FilterControl_Changed(object? sender, EventArgs e)
    {
        if (_suppressFilterEvents)
        {
            return;
        }

        if (sender == textBoxTeacherSearch_AP ||
            sender == comboBoxTeacherFilterDepartment_AP ||
            sender == comboBoxTeacherFilterPosition_AP)
        {
            RefreshTeacherGrid(selectFirst: true);
        }
        else if (sender == textBoxSubjectSearch_AP || sender == comboBoxSubjectFilterControl_AP)
        {
            RefreshSubjectGrid(selectFirst: true);
        }
        else if (sender == textBoxDepartmentSearch_AP)
        {
            RefreshDepartmentGrid(selectFirst: true);
        }
        else if (sender == textBoxRoomSearch_AP)
        {
            RefreshRoomGrid(selectFirst: true);
        }

        UpdateStatusCounts();
    }

    private void ResetTeacherFilters()
    {
        _suppressFilterEvents = true;
        textBoxTeacherSearch_AP.Clear();
        if (comboBoxTeacherFilterDepartment_AP.Items.Count > 0)
        {
            comboBoxTeacherFilterDepartment_AP.SelectedIndex = 0;
        }
        if (comboBoxTeacherFilterPosition_AP.Items.Count > 0)
        {
            comboBoxTeacherFilterPosition_AP.SelectedIndex = 0;
        }
        _suppressFilterEvents = false;
        RefreshTeacherGrid(selectFirst: true);
        SetStatus("Фильтры преподавателей сброшены.");
    }

    private void ResetSubjectFilters()
    {
        _suppressFilterEvents = true;
        textBoxSubjectSearch_AP.Clear();
        if (comboBoxSubjectFilterControl_AP.Items.Count > 0)
        {
            comboBoxSubjectFilterControl_AP.SelectedIndex = 0;
        }
        _suppressFilterEvents = false;
        RefreshSubjectGrid(selectFirst: true);
        SetStatus("Фильтры дисциплин сброшены.");
    }

    private void ResetDepartmentFilters()
    {
        _suppressFilterEvents = true;
        textBoxDepartmentSearch_AP.Clear();
        _suppressFilterEvents = false;
        RefreshDepartmentGrid(selectFirst: true);
        SetStatus("Поиск по кафедрам сброшен.");
    }

    private void ResetRoomFilters()
    {
        _suppressFilterEvents = true;
        textBoxRoomSearch_AP.Clear();
        _suppressFilterEvents = false;
        RefreshRoomGrid(selectFirst: true);
        SetStatus("Поиск по аудиториям сброшен.");
    }

    private void UpdateStatusCounts()
    {
        var (visible, total) = tabControlSections_AP.SelectedIndex switch
        {
            0 => (dataGridViewTeachers_AP.Rows.Count, _service.Teachers.Count),
            1 => (dataGridViewSubjects_AP.Rows.Count, _service.Subjects.Count),
            2 => (dataGridViewDepartments_AP.Rows.Count, _service.Departments.Count),
            _ => (dataGridViewRooms_AP.Rows.Count, _service.Rooms.Count)
        };

        toolStripStatusLabelCount_AP.Text = visible == total
            ? $"Записей: {total}"
            : $"Показано: {visible} из {total}";
    }

    private void UpdateSortStatus()
    {
        var text = tabControlSections_AP.SelectedIndex switch
        {
            0 => $"Сортировка: {GetTeacherSortName(_teacherSortField)} {Arrow(_teacherSortAscending)}",
            1 => $"Сортировка: {GetSubjectSortName(_subjectSortField)} {Arrow(_subjectSortAscending)}",
            2 => $"Сортировка: {GetDepartmentSortName(_departmentSortField)} {Arrow(_departmentSortAscending)}",
            _ => $"Сортировка: {GetRoomSortName(_roomSortField)} {Arrow(_roomSortAscending)}"
        };
        toolStripStatusLabelSort_AP.Text = text;
    }

    private static string Arrow(bool ascending) => ascending ? "↑" : "↓";

    private static string GetTeacherSortName(TeacherSortField field) => field switch
    {
        TeacherSortField.Number => "номер",
        TeacherSortField.FullName => "ФИО",
        TeacherSortField.Position => "должность",
        TeacherSortField.Department => "кафедра",
        TeacherSortField.Subject => "дисциплина",
        TeacherSortField.Hours => "часы",
        TeacherSortField.Room => "аудитория",
        TeacherSortField.Address => "адрес",
        _ => "—"
    };

    private static string GetSubjectSortName(SubjectSortField field) => field switch
    {
        SubjectSortField.Code => "код",
        SubjectSortField.Title => "название",
        SubjectSortField.Hours => "часы",
        SubjectSortField.ControlType => "контроль",
        SubjectSortField.Section => "раздел",
        SubjectSortField.TeacherCount => "преподаватели",
        _ => "—"
    };

    private static string GetDepartmentSortName(DepartmentSortField field) => field switch
    {
        DepartmentSortField.Code => "код",
        DepartmentSortField.Name => "название",
        DepartmentSortField.HeadTeacher => "заведующий",
        DepartmentSortField.TeacherCount => "преподаватели",
        _ => "—"
    };

    private static string GetRoomSortName(RoomSortField field) => field switch
    {
        RoomSortField.Number => "номер",
        RoomSortField.Building => "корпус",
        RoomSortField.Capacity => "вместимость",
        RoomSortField.TeacherCount => "преподаватели",
        _ => "—"
    };

    private void SetStatus(string message)
    {
        toolStripStatusLabelMessage_AP.Text = message;
    }

    private void ShowValidationError(string message)
    {
        SetStatus("Проверка данных не пройдена: " + message);
        MessageBox.Show(this, message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ShowUnexpectedError(string title, Exception exception)
    {
        SetStatus(title + ": " + exception.Message);
        MessageBox.Show(this, title + ":\n\n" + exception.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void MarkDirty()
    {
        SetDirty(true);
    }

    private void SetDirty(bool dirty)
    {
        _isDirty = dirty;
        UpdateWindowTitle();
    }

    private void UpdateWindowTitle()
    {
        Text = "АИС «Университет» — Tyuiu.SprintAP.Sprint7" + (_isDirty ? " *" : string.Empty);
    }

    private void UpdateDataPath()
    {
        string shortName;
        if (_service.HasAssignedDirectory)
        {
            var trimmed = _service.DataDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            shortName = Path.GetFileName(trimmed);
            if (string.IsNullOrWhiteSpace(shortName))
            {
                shortName = _service.DataDirectory;
            }

            shortName = "CSV: " + shortName;
        }
        else
        {
            shortName = "Демо-данные (не сохранены)";
        }

        labelDataPath_AP.Text = shortName;
        var toolTipText = _service.HasAssignedDirectory
            ? "Папка данных: " + _service.DataDirectory
            : "Демонстрационные данные находятся только в памяти и ещё не сохранены в CSV.";
        toolTipMain_AP.SetToolTip(labelDataPath_AP, toolTipText);
    }

    private bool TrySaveData()
    {
        if (!_service.HasAssignedDirectory)
        {
            return SaveDataAs();
        }

        try
        {
            _service.Save();
            SetDirty(false);
            UpdateDataPath();
            SetStatus("Все изменения сохранены в CSV-файлы.");
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or DataFileException or UniversityValidationException)
        {
            ShowUnexpectedError("Не удалось сохранить данные", exception);
            return false;
        }
    }

    private bool SaveDataAs()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Выберите папку для сохранения четырёх CSV-файлов",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true,
            SelectedPath = _service.HasAssignedDirectory
                ? _service.DataDirectory
                : Path.Combine(AppContext.BaseDirectory, "Data")
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return false;
        }

        try
        {
            _service.SaveAs(dialog.SelectedPath);
            SetDirty(false);
            UpdateDataPath();
            SetStatus("Данные сохранены в выбранную папку.");
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or DataFileException or UniversityValidationException)
        {
            ShowUnexpectedError("Не удалось сохранить данные", exception);
            return false;
        }
    }

    private bool EnsureCanDiscardChanges()
    {
        if (!_isDirty)
        {
            return true;
        }

        var result = MessageBox.Show(
            this,
            "Есть несохранённые изменения. Сохранить их перед продолжением?",
            "Несохранённые изменения",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button1);

        return result switch
        {
            DialogResult.Yes => TrySaveData(),
            DialogResult.No => true,
            _ => false
        };
    }

    private void LoadDataFromFolder()
    {
        if (!EnsureCanDiscardChanges())
        {
            return;
        }

        using var dialog = new FolderBrowserDialog
        {
            Description = "Выберите папку с CSV-файлами данных (teachers.csv, subjects.csv, departments.csv, rooms.csv)",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = false,
            SelectedPath = _service.HasAssignedDirectory
                ? _service.DataDirectory
                : Path.Combine(AppContext.BaseDirectory, "Data")
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _service.Load(dialog.SelectedPath);
            ResetAllEditorKeys();
            RebuildLookups();
            RefreshAllGrids(selectFirst: true);
            SetDirty(false);
            UpdateDataPath();
            SetStatus("Данные успешно загружены из CSV-файлов.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or DataFileException or UniversityValidationException)
        {
            ShowUnexpectedError("Не удалось загрузить данные", exception);
        }
    }

    private void OpenStatistics()
    {
        using var form = new StatisticsForm_AP(_service.CreateSnapshot());
        form.ShowDialog(this);
    }

    private void OpenChart()
    {
        using var form = new ChartForm_AP(_service.CreateSnapshot());
        form.ShowDialog(this);
    }

    private void OpenUserGuide()
    {
        using var form = new UserGuideForm_AP();
        form.ShowDialog(this);
    }

    private void OpenAbout()
    {
        using var form = new AboutForm_AP();
        form.ShowDialog(this);
    }

    private void comboBoxTeacherSubject_AP_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_suppressLookupEvents)
        {
            UpdateTeacherDetails();
        }
    }

    private void dataGridViewTeachers_AP_SelectionChanged(object? sender, EventArgs e)
    {
        if (_suppressSelection)
        {
            return;
        }

        if (dataGridViewTeachers_AP.SelectedRows.Count == 1 &&
            dataGridViewTeachers_AP.SelectedRows[0].DataBoundItem is TeacherView view)
        {
            LoadTeacherEditor(view);
        }
    }

    private void dataGridViewSubjects_AP_SelectionChanged(object? sender, EventArgs e)
    {
        if (_suppressSelection)
        {
            return;
        }

        if (dataGridViewSubjects_AP.SelectedRows.Count == 1 &&
            dataGridViewSubjects_AP.SelectedRows[0].DataBoundItem is SubjectView view)
        {
            LoadSubjectEditor(view);
        }
    }

    private void dataGridViewDepartments_AP_SelectionChanged(object? sender, EventArgs e)
    {
        if (_suppressSelection)
        {
            return;
        }

        if (dataGridViewDepartments_AP.SelectedRows.Count == 1 &&
            dataGridViewDepartments_AP.SelectedRows[0].DataBoundItem is DepartmentView view)
        {
            LoadDepartmentEditor(view);
        }
    }

    private void dataGridViewRooms_AP_SelectionChanged(object? sender, EventArgs e)
    {
        if (_suppressSelection)
        {
            return;
        }

        if (dataGridViewRooms_AP.SelectedRows.Count == 1 &&
            dataGridViewRooms_AP.SelectedRows[0].DataBoundItem is RoomView view)
        {
            LoadRoomEditor(view);
        }
    }

    private void dataGridViewTeachers_AP_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.ColumnIndex >= dataGridViewTeachers_AP.Columns.Count)
        {
            return;
        }

        var field = (TeacherSortField)e.ColumnIndex;
        if (_teacherSortField == field)
        {
            _teacherSortAscending = !_teacherSortAscending;
        }
        else
        {
            _teacherSortField = field;
            _teacherSortAscending = true;
        }

        RefreshTeacherGrid(selectFirst: true);
        UpdateSortStatus();
    }

    private void dataGridViewSubjects_AP_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.ColumnIndex >= dataGridViewSubjects_AP.Columns.Count)
        {
            return;
        }

        var field = (SubjectSortField)e.ColumnIndex;
        if (_subjectSortField == field)
        {
            _subjectSortAscending = !_subjectSortAscending;
        }
        else
        {
            _subjectSortField = field;
            _subjectSortAscending = true;
        }

        RefreshSubjectGrid(selectFirst: true);
        UpdateSortStatus();
    }

    private void dataGridViewDepartments_AP_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.ColumnIndex >= dataGridViewDepartments_AP.Columns.Count)
        {
            return;
        }

        var field = (DepartmentSortField)e.ColumnIndex;
        if (_departmentSortField == field)
        {
            _departmentSortAscending = !_departmentSortAscending;
        }
        else
        {
            _departmentSortField = field;
            _departmentSortAscending = true;
        }

        RefreshDepartmentGrid(selectFirst: true);
        UpdateSortStatus();
    }

    private void dataGridViewRooms_AP_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.ColumnIndex >= dataGridViewRooms_AP.Columns.Count)
        {
            return;
        }

        var field = (RoomSortField)e.ColumnIndex;
        if (_roomSortField == field)
        {
            _roomSortAscending = !_roomSortAscending;
        }
        else
        {
            _roomSortField = field;
            _roomSortAscending = true;
        }

        RefreshRoomGrid(selectFirst: true);
        UpdateSortStatus();
    }

    private void menuItemFileLoad_AP_Click(object? sender, EventArgs e) => LoadDataFromFolder();

    private void menuItemFileSave_AP_Click(object? sender, EventArgs e)
    {
        TrySaveData();
    }

    private void menuItemFileSaveAs_AP_Click(object? sender, EventArgs e)
    {
        SaveDataAs();
    }

    private void menuItemFileExit_AP_Click(object? sender, EventArgs e) => Close();

    private void menuItemAddRecord_AP_Click(object? sender, EventArgs e) => AddCurrentRecord();

    private void menuItemSaveRecord_AP_Click(object? sender, EventArgs e) => SaveCurrentRecord();

    private void menuItemDeleteRecord_AP_Click(object? sender, EventArgs e) => DeleteCurrentRecord();

    private void menuItemClearForm_AP_Click(object? sender, EventArgs e) => ClearCurrentForm();

    private void menuItemRefresh_AP_Click(object? sender, EventArgs e)
    {
        RefreshAllGrids(selectFirst: false);
        SetStatus("Представления обновлены.");
    }

    private void menuItemStatistics_AP_Click(object? sender, EventArgs e) => OpenStatistics();

    private void menuItemChart_AP_Click(object? sender, EventArgs e) => OpenChart();

    private void menuItemUserGuide_AP_Click(object? sender, EventArgs e) => OpenUserGuide();

    private void menuItemAbout_AP_Click(object? sender, EventArgs e) => OpenAbout();

    private void buttonTeacherResetFilters_AP_Click(object? sender, EventArgs e) => ResetTeacherFilters();

    private void buttonSubjectResetFilters_AP_Click(object? sender, EventArgs e) => ResetSubjectFilters();

    private void buttonDepartmentResetFilters_AP_Click(object? sender, EventArgs e) => ResetDepartmentFilters();

    private void buttonRoomResetFilters_AP_Click(object? sender, EventArgs e) => ResetRoomFilters();

    private void buttonTeacherNew_AP_Click(object? sender, EventArgs e) => BeginNewTeacher(focus: true);

    private void buttonTeacherSave_AP_Click(object? sender, EventArgs e) => SaveTeacher();

    private void buttonTeacherDelete_AP_Click(object? sender, EventArgs e) => DeleteTeacher();

    private void buttonTeacherClear_AP_Click(object? sender, EventArgs e) => BeginNewTeacher(focus: true);

    private void buttonSubjectNew_AP_Click(object? sender, EventArgs e) => BeginNewSubject(focus: true);

    private void buttonSubjectSave_AP_Click(object? sender, EventArgs e) => SaveSubject();

    private void buttonSubjectDelete_AP_Click(object? sender, EventArgs e) => DeleteSubject();

    private void buttonSubjectClear_AP_Click(object? sender, EventArgs e) => BeginNewSubject(focus: true);

    private void buttonDepartmentNew_AP_Click(object? sender, EventArgs e) => BeginNewDepartment(focus: true);

    private void buttonDepartmentSave_AP_Click(object? sender, EventArgs e) => SaveDepartment();

    private void buttonDepartmentDelete_AP_Click(object? sender, EventArgs e) => DeleteDepartment();

    private void buttonDepartmentClear_AP_Click(object? sender, EventArgs e) => BeginNewDepartment(focus: true);

    private void buttonRoomNew_AP_Click(object? sender, EventArgs e) => BeginNewRoom(focus: true);

    private void buttonRoomSave_AP_Click(object? sender, EventArgs e) => SaveRoom();

    private void buttonRoomDelete_AP_Click(object? sender, EventArgs e) => DeleteRoom();

    private void buttonRoomClear_AP_Click(object? sender, EventArgs e) => BeginNewRoom(focus: true);

    private void tabControlSections_AP_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateStatusCounts();
        UpdateSortStatus();
        AdjustInitialSplitLayout();
    }

    private void tabControlSections_AP_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= tabControlSections_AP.TabPages.Count)
        {
            return;
        }

        var selected = e.Index == tabControlSections_AP.SelectedIndex;
        var tabPage = tabControlSections_AP.TabPages[e.Index];
        var bounds = tabControlSections_AP.GetTabRect(e.Index);

        using var backgroundBrush = new SolidBrush(selected ? Color.White : Color.FromArgb(234, 240, 248));
        e.Graphics.FillRectangle(backgroundBrush, bounds);

        if (selected)
        {
            using var accentBrush = new SolidBrush(ThemePalette_AP.Accent);
            e.Graphics.FillRectangle(accentBrush, bounds.Left + 12, bounds.Bottom - 3, bounds.Width - 24, 3);
        }

        var font = selected
            ? ThemePalette_AP.CreateFont(9.5F, FontStyle.Bold)
            : ThemePalette_AP.CreateFont(9.5F);
        TextRenderer.DrawText(
            e.Graphics,
            tabPage.Text,
            font,
            bounds,
            selected ? ThemePalette_AP.AccentDark : ThemePalette_AP.TextSecondary,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        font.Dispose();
    }

    private void MainForm_AP_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!EnsureCanDiscardChanges())
        {
            e.Cancel = true;
        }
    }

    private static string? GetComboString(ComboBox combo)
    {
        return combo.SelectedItem switch
        {
            ComboItem_AP { Value: string value } => value,
            string text => text,
            _ => null
        };
    }

    private static int? GetComboInt(ComboBox combo)
    {
        return combo.SelectedItem is ComboItem_AP { Value: int value } ? value : null;
    }

    private static void SelectComboValue(ComboBox combo, object? value)
    {
        for (var index = 0; index < combo.Items.Count; index++)
        {
            if (combo.Items[index] is ComboItem_AP item &&
                (Equals(item.Value, value) ||
                 (item.Value is string itemText && value is string valueText &&
                  string.Equals(itemText, valueText, StringComparison.OrdinalIgnoreCase))))
            {
                combo.SelectedIndex = index;
                return;
            }

            if (value is string plainText && combo.Items[index] is string plainItem &&
                string.Equals(plainItem, plainText, StringComparison.OrdinalIgnoreCase))
            {
                combo.SelectedIndex = index;
                return;
            }
        }

        combo.SelectedIndex = combo.Items.Count > 0 ? 0 : -1;
    }

    private sealed class ComboItem_AP
    {
        public ComboItem_AP(object? value, string text)
        {
            Value = value;
            Text = text;
        }

        public object? Value { get; }

        public string Text { get; }

        public override string ToString() => Text;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }
}
