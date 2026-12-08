using System.Drawing.Drawing2D;
using System.Globalization;
using Project.V3.Lib.Analytics;

namespace Project.V3.Controls;

/// <summary>
/// Горизонтальная гистограмма на GDI+: одна серия, один цвет, подписи значений,
/// подсказки при наведении и таблица значений в окне диаграммы.
/// </summary>
internal sealed class HistogramControl_AP : Control
{
    private IReadOnlyList<ChartPoint> _points = Array.Empty<ChartPoint>();
    private string _title = "Диаграмма";
    private string _valueSuffix = string.Empty;
    private int _hoverIndex = -1;
    private readonly ToolTip toolTipHistogram_AP = new()
    {
        InitialDelay = 200,
        AutoPopDelay = 8000,
        ReshowDelay = 100
    };

    private Rectangle[] _barHitAreas = Array.Empty<Rectangle>();

    public HistogramControl_AP()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
        TabStop = true;
        AccessibleRole = AccessibleRole.Graphic;
        SetStyle(ControlStyles.Selectable, true);
    }

    public void SetData(IReadOnlyList<ChartPoint> points, string title, string valueSuffix)
    {
        _points = points?.ToList() ?? new List<ChartPoint>();
        _title = string.IsNullOrWhiteSpace(title) ? "Диаграмма" : title;
        _valueSuffix = valueSuffix ?? string.Empty;
        _hoverIndex = -1;
        toolTipHistogram_AP.Hide(this);
        AccessibleName = _title;
        AccessibleDescription = string.Join("; ", _points.Select(point =>
            $"{point.Label}: {FormatValue(point.Value)} {_valueSuffix}".Trim()));
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.Clear(Color.White);

        var bounds = ClientRectangle;
        if (bounds.Width < 240 || bounds.Height < 180)
        {
            return;
        }

        using var titleFont = new Font(Font.FontFamily, 12F, FontStyle.Bold);
        using var subtitleFont = new Font(Font.FontFamily, 8.5F);
        using var labelFont = new Font(Font.FontFamily, 9F);
        using var valueFont = new Font(Font.FontFamily, 9F, FontStyle.Bold);
        using var tickFont = new Font(Font.FontFamily, 8F);
        using var textBrush = new SolidBrush(ThemePalette_AP.TextPrimary);
        using var secondaryBrush = new SolidBrush(ThemePalette_AP.TextSecondary);
        using var mutedBrush = new SolidBrush(ThemePalette_AP.TextMuted);
        using var barBrush = new SolidBrush(ThemePalette_AP.Accent);
        using var hoverBrush = new SolidBrush(Color.FromArgb(51, 140, 237));
        using var gridPen = new Pen(ThemePalette_AP.GridLine, 1F);
        using var axisPen = new Pen(Color.FromArgb(194, 194, 194), 1F);

        var titleRect = new Rectangle(20, 16, Math.Max(0, bounds.Width - 40), 24);
        TextRenderer.DrawText(graphics, _title, titleFont, titleRect, ThemePalette_AP.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        var subtitle = _points.Count == 0
            ? "Нет данных"
            : $"Категорий: {_points.Count} · по убыванию";
        var subtitleRect = new Rectangle(20, 40, Math.Max(0, bounds.Width - 40), 20);
        TextRenderer.DrawText(graphics, subtitle, subtitleFont, subtitleRect, ThemePalette_AP.TextSecondary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        if (_points.Count == 0)
        {
            DrawEmptyState(graphics, bounds);
            return;
        }

        const int outerLeft = 20;
        const int outerRight = 20;
        const int top = 76;
        const int bottomAxisHeight = 44;
        var plotBottom = bounds.Height - bottomAxisHeight;
        var plotHeight = plotBottom - top;
        if (plotHeight < 40)
        {
            return;
        }

        var maxLabelWidth = Math.Clamp((int)((bounds.Width - 40) * 0.34), 100, 280);
        var maxValue = _points.Max(point => point.Value);
        var tickStep = CalculateNiceStep(maxValue / 4d);
        var axisMax = Math.Max(tickStep, Math.Ceiling(maxValue / tickStep) * tickStep);
        var maxValueText = FormatValue(axisMax);
        var valueTextWidth = TextRenderer.MeasureText(
            graphics,
            maxValueText + (string.IsNullOrEmpty(_valueSuffix) ? string.Empty : " " + _valueSuffix),
            tickFont).Width;
        var valueGutter = Math.Max(54, valueTextWidth + 16);

        var plotLeft = outerLeft + maxLabelWidth + 14;
        var plotRight = bounds.Width - outerRight - valueGutter;
        var plotWidth = plotRight - plotLeft;
        if (plotWidth < 60)
        {
            plotLeft = outerLeft + 60;
            plotRight = Math.Max(plotLeft + 40, bounds.Width - outerRight - 40);
            plotWidth = plotRight - plotLeft;
        }

        DrawGridAndAxis(graphics, plotLeft, plotRight, plotBottom, axisMax, tickStep, tickFont, gridPen, axisPen);

        var rowHeight = (double)plotHeight / _points.Count;
        var barHeight = Math.Clamp(rowHeight * 0.52, 7, 24);
        _barHitAreas = new Rectangle[_points.Count];

        for (var index = 0; index < _points.Count; index++)
        {
            var point = _points[index];
            var rowTop = top + index * rowHeight;
            var barTop = rowTop + (rowHeight - barHeight) / 2d;
            var barWidth = Math.Max(0, point.Value / axisMax * plotWidth);
            if (barWidth > 0)
            {
                barWidth = Math.Max(barWidth, 3);
            }

            var barRect = new RectangleF(
                (float)plotLeft,
                (float)barTop,
                (float)barWidth,
                (float)barHeight);

            var labelRect = new Rectangle(
                outerLeft,
                (int)Math.Floor(rowTop),
                maxLabelWidth,
                Math.Max(18, (int)Math.Floor(rowHeight)));

            TextRenderer.DrawText(
                graphics,
                point.Label,
                labelFont,
                labelRect,
                ThemePalette_AP.TextSecondary,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            if (barRect.Width > 0)
            {
                using var path = CreateRightRoundedRectangle(barRect, Math.Min(4, (int)(barRect.Height / 2)));
                graphics.FillPath(index == _hoverIndex ? hoverBrush : barBrush, path);
            }

            var valueText = FormatValue(point.Value);
            var valueX = (int)Math.Ceiling(barRect.Right) + 8;
            var valueWidth = Math.Max(40, bounds.Width - valueX - 12);
            var valueRect = new Rectangle(valueX, labelRect.Top, valueWidth, labelRect.Height);
            TextRenderer.DrawText(
                graphics,
                valueText,
                valueFont,
                valueRect,
                ThemePalette_AP.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            if (!string.IsNullOrEmpty(_valueSuffix))
            {
                var valueTextSize = TextRenderer.MeasureText(graphics, valueText, valueFont);
                var suffixRect = new Rectangle(valueX + valueTextSize.Width + 4, valueRect.Top,
                    Math.Max(0, valueWidth - valueTextSize.Width - 4), valueRect.Height);
                TextRenderer.DrawText(
                    graphics,
                    _valueSuffix,
                    tickFont,
                    suffixRect,
                    ThemePalette_AP.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            _barHitAreas[index] = new Rectangle(
                outerLeft,
                (int)Math.Floor(rowTop),
                Math.Max(1, bounds.Width - outerLeft - outerRight),
                Math.Max(18, (int)Math.Ceiling(rowHeight)));
        }

        using var watermarkFont = new Font(Font.FontFamily, 8F);
        TextRenderer.DrawText(
            graphics,
            "Наведите курсор на строку, чтобы увидеть точное значение",
            watermarkFont,
            new Rectangle(20, bounds.Height - 22, Math.Max(0, bounds.Width - 40), 18),
            ThemePalette_AP.TextMuted,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        var index = FindBarIndex(e.Y);
        if (index == _hoverIndex)
        {
            return;
        }

        _hoverIndex = index;
        if (index >= 0 && index < _points.Count)
        {
            var point = _points[index];
            toolTipHistogram_AP.Show(
                $"{point.Label}\n{FormatValue(point.Value)} {_valueSuffix}".Trim(),
                this,
                Math.Min(e.X + 16, Math.Max(0, Width - 220)),
                Math.Min(e.Y + 18, Math.Max(0, Height - 60)),
                5000);
            Cursor = Cursors.Hand;
        }
        else
        {
            toolTipHistogram_AP.Hide(this);
            Cursor = Cursors.Default;
        }

        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoverIndex >= 0)
        {
            _hoverIndex = -1;
            toolTipHistogram_AP.Hide(this);
            Invalidate();
        }

        Cursor = Cursors.Default;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (_points.Count == 0)
        {
            return;
        }

        if (e.KeyCode is Keys.Down or Keys.Right)
        {
            _hoverIndex = Math.Min(_points.Count - 1, _hoverIndex + 1);
            ShowKeyboardTooltip();
            e.Handled = true;
        }
        else if (e.KeyCode is Keys.Up or Keys.Left)
        {
            _hoverIndex = Math.Max(0, _hoverIndex - 1);
            ShowKeyboardTooltip();
            e.Handled = true;
        }
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    private void ShowKeyboardTooltip()
    {
        if (_hoverIndex < 0 || _hoverIndex >= _barHitAreas.Length)
        {
            return;
        }

        var area = _barHitAreas[_hoverIndex];
        var point = _points[_hoverIndex];
        toolTipHistogram_AP.Show(
            $"{point.Label}\n{FormatValue(point.Value)} {_valueSuffix}".Trim(),
            this,
            Math.Min(area.Left + 24, Math.Max(0, Width - 220)),
            Math.Min(area.Bottom - 4, Math.Max(0, Height - 60)),
            5000);
        Invalidate();
    }

    private int FindBarIndex(int y)
    {
        for (var index = 0; index < _barHitAreas.Length; index++)
        {
            var area = _barHitAreas[index];
            if (y >= area.Top && y < area.Bottom)
            {
                return index;
            }
        }

        return -1;
    }

    private void DrawGridAndAxis(
        Graphics graphics,
        int plotLeft,
        int plotRight,
        int plotBottom,
        double axisMax,
        double tickStep,
        Font tickFont,
        Pen gridPen,
        Pen axisPen)
    {
        var plotWidth = plotRight - plotLeft;
        for (var value = 0d; value <= axisMax + tickStep / 2; value += tickStep)
        {
            var x = (int)Math.Round(plotLeft + value / axisMax * plotWidth);
            graphics.DrawLine(gridPen, x, plotBottom, x, plotBottom - 4);

            if (value > 0)
            {
                graphics.DrawLine(gridPen, x, 70, x, plotBottom);
            }

            var text = FormatValue(value);
            var textSize = TextRenderer.MeasureText(graphics, text, tickFont);
            TextRenderer.DrawText(
                graphics,
                text,
                tickFont,
                new Rectangle(x - textSize.Width / 2 - 2, plotBottom + 6, textSize.Width + 4, 18),
                ThemePalette_AP.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        graphics.DrawLine(axisPen, plotLeft, plotBottom, plotRight, plotBottom);

        if (Focused)
        {
            using var focusPen = new Pen(ThemePalette_AP.Accent, 1F) { DashStyle = DashStyle.Dot };
            graphics.DrawRectangle(focusPen, 2, 2, Width - 5, Height - 5);
        }
    }

    private void DrawEmptyState(Graphics graphics, Rectangle bounds)
    {
        using var emptyFont = new Font(Font.FontFamily, 10F);
        TextRenderer.DrawText(
            graphics,
            "Нет данных для отображения.\nДобавьте записи в соответствующий раздел.",
            emptyFont,
            new Rectangle(20, 90, bounds.Width - 40, bounds.Height - 120),
            ThemePalette_AP.TextMuted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
    }

    private static GraphicsPath CreateRightRoundedRectangle(RectangleF bounds, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0 || bounds.Width < radius * 2 || bounds.Height < radius * 2)
        {
            path.AddRectangle(bounds);
            return path;
        }

        var diameter = radius * 2;
        path.AddLine(bounds.Left, bounds.Top, bounds.Right - radius, bounds.Top);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddLine(bounds.Right - radius, bounds.Bottom, bounds.Left, bounds.Bottom);
        path.CloseFigure();
        return path;
    }

    private static double CalculateNiceStep(double rawStep)
    {
        if (rawStep <= 0)
        {
            return 1;
        }

        var magnitude = Math.Pow(10, Math.Floor(Math.Log10(rawStep)));
        var normalized = rawStep / magnitude;
        var niceNormalized = normalized switch
        {
            <= 1 => 1,
            <= 2 => 2,
            <= 5 => 5,
            _ => 10
        };

        return Math.Max(1, niceNormalized * magnitude);
    }

    private static string FormatValue(double value) =>
        Math.Abs(value - Math.Round(value)) < 0.0001
            ? Math.Round(value).ToString("N0", CultureInfo.CurrentCulture)
            : value.ToString("N1", CultureInfo.CurrentCulture);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            toolTipHistogram_AP.Dispose();
        }

        base.Dispose(disposing);
    }
}
