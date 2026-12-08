using System.Drawing.Drawing2D;

namespace Project.V3;

/// <summary>Единая палитра и базовые стили интерфейса.</summary>
internal static class ThemePalette_AP
{
    internal static readonly Color Navy = Color.FromArgb(22, 50, 79);
    internal static readonly Color NavyLight = Color.FromArgb(38, 72, 109);
    internal static readonly Color Accent = Color.FromArgb(37, 125, 224);
    internal static readonly Color AccentDark = Color.FromArgb(23, 96, 184);
    internal static readonly Color AccentSoft = Color.FromArgb(232, 241, 253);
    internal static readonly Color WindowBackground = Color.FromArgb(244, 247, 251);
    internal static readonly Color CardBackground = Color.White;
    internal static readonly Color Border = Color.FromArgb(219, 226, 236);
    internal static readonly Color TextPrimary = Color.FromArgb(25, 25, 25);
    internal static readonly Color TextSecondary = Color.FromArgb(102, 112, 128);
    internal static readonly Color TextMuted = Color.FromArgb(137, 148, 163);
    internal static readonly Color Success = Color.FromArgb(10, 140, 60);
    internal static readonly Color Danger = Color.FromArgb(190, 50, 50);
    internal static readonly Color DangerSoft = Color.FromArgb(253, 238, 238);
    internal static readonly Color GridLine = Color.FromArgb(231, 235, 241);
    internal static readonly Color RowAlternate = Color.FromArgb(249, 251, 254);

    internal static Font CreateFont(float size, FontStyle style = FontStyle.Regular) =>
        new("Segoe UI", size, style, GraphicsUnit.Point);

    internal static void StylePrimaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = AccentDark;
        button.ForeColor = Color.White;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = NavyLight;
        button.FlatAppearance.MouseDownBackColor = Navy;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }

    internal static void StyleSecondaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = Color.White;
        button.ForeColor = TextPrimary;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.MouseOverBackColor = AccentSoft;
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(216, 231, 250);
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }

    internal static void StyleDangerButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = DangerSoft;
        button.ForeColor = Danger;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Color.FromArgb(242, 201, 201);
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 226, 226);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 214, 214);
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }

    internal static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = GridLine;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 30;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Navy,
            ForeColor = Color.White,
            Font = CreateFont(9F, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(6, 0, 4, 0),
            SelectionBackColor = Navy,
            SelectionForeColor = Color.White
        };
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = TextPrimary,
            SelectionBackColor = AccentSoft,
            SelectionForeColor = TextPrimary,
            Font = CreateFont(9F),
            Padding = new Padding(6, 0, 4, 0)
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = RowAlternate,
            SelectionBackColor = AccentSoft,
            SelectionForeColor = TextPrimary
        };
    }

    internal static GraphicsPath CreateTopRoundedRectangle(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        var diameter = radius * 2;
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddLine(bounds.Right, bounds.Top + radius, bounds.Right, bounds.Bottom);
        path.AddLine(bounds.Right, bounds.Bottom, bounds.Left, bounds.Bottom);
        path.AddLine(bounds.Left, bounds.Bottom, bounds.Left, bounds.Top + radius);
        path.CloseFigure();
        return path;
    }
}

/// <summary>Панель-карточка с тонкой рамкой.</summary>
internal sealed class CardPanel_AP : Panel
{
    public CardPanel_AP()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public Color BorderColor { get; set; } = ThemePalette_AP.Border;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(BorderColor);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}

/// <summary>Цветовая таблица для меню и панели инструментов.</summary>
internal sealed class OfficeColorTable_AP : ProfessionalColorTable
{
    public override Color MenuStripGradientBegin => Color.White;
    public override Color MenuStripGradientEnd => Color.White;
    public override Color ToolStripGradientBegin => Color.White;
    public override Color ToolStripGradientMiddle => Color.White;
    public override Color ToolStripGradientEnd => Color.White;
    public override Color ToolStripDropDownBackground => Color.White;
    public override Color ImageMarginGradientBegin => Color.White;
    public override Color ImageMarginGradientMiddle => Color.White;
    public override Color ImageMarginGradientEnd => Color.White;
    public override Color MenuBorder => ThemePalette_AP.Border;
    public override Color MenuItemBorder => Color.Transparent;
    public override Color MenuItemSelected => ThemePalette_AP.AccentSoft;
    public override Color MenuItemSelectedGradientBegin => ThemePalette_AP.AccentSoft;
    public override Color MenuItemSelectedGradientEnd => ThemePalette_AP.AccentSoft;
    public override Color ButtonSelectedHighlight => ThemePalette_AP.AccentSoft;
    public override Color ButtonSelectedBorder => Color.Transparent;
    public override Color ButtonSelectedGradientBegin => ThemePalette_AP.AccentSoft;
    public override Color ButtonSelectedGradientEnd => ThemePalette_AP.AccentSoft;
    public override Color ButtonPressedHighlight => Color.FromArgb(216, 231, 250);
    public override Color ButtonPressedGradientBegin => Color.FromArgb(216, 231, 250);
    public override Color ButtonPressedGradientEnd => Color.FromArgb(216, 231, 250);
    public override Color SeparatorDark => ThemePalette_AP.Border;
    public override Color SeparatorLight => Color.White;
}
