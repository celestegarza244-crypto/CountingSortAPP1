using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace CountingSortAPP1
{
    /// <summary>One line of the chart. A null value means "no measurement" and leaves a gap.</summary>
    public sealed record ChartSeries(string Name, IReadOnlyList<double?> Values);

    /// <summary>
    /// Simple line chart (one line per series, one category per input size).
    /// Every measure (margins, marker size, legend) is derived from the control's font and size,
    /// so it adapts to window resizing and DPI changes. The texts are properties set by the form.
    /// </summary>
    public sealed class BenchmarkChart : Control
    {
        private IReadOnlyList<string> categories = Array.Empty<string>();
        private IReadOnlyList<ChartSeries> series = Array.Empty<ChartSeries>();
        private bool logScale;

        public BenchmarkChart()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        // These values are set from code (BenchmarkForm), so the designer must not serialize them.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string YAxisTitle { get; set; } = "";

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EmptyText { get; set; } = "";

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool LogScale
        {
            get => logScale;
            set
            {
                logScale = value;
                Invalidate();
            }
        }

        public void SetData(IReadOnlyList<string> categoryLabels, IReadOnlyList<ChartSeries> chartSeries)
        {
            categories = categoryLabels;
            series = chartSeries;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            List<double> allValues = series.SelectMany(s => s.Values)
                                           .Where(v => v.HasValue && v.Value > 0)
                                           .Select(v => v!.Value)
                                           .ToList();
            if (categories.Count == 0 || allValues.Count == 0)
            {
                DrawCenteredText(g, EmptyText);
                return;
            }

            int padding = Font.Height / 2;
            using var brush = new SolidBrush(ForeColor);

            // Legend (top), wrapping to more lines when the control is narrow.
            List<(RectangleF Bounds, int SeriesIndex)> legend = LayoutLegend(g, padding, out float legendHeight);

            // Value axis range.
            (double axisMin, double axisMax) = GetAxisRange(allValues);
            List<double> ticks = GetTicks(axisMin, axisMax);

            float labelHeight = g.MeasureString("0", Font).Height;
            float tickLabelWidth = ticks.Max(t => g.MeasureString(FormatTick(t), Font).Width);

            float titleHeight = string.IsNullOrEmpty(YAxisTitle) ? 0 : labelHeight;
            var plot = new RectangleF(
                padding + tickLabelWidth + padding,
                padding + legendHeight + titleHeight,
                Width - (padding + tickLabelWidth + padding) - padding,
                Height - (padding + legendHeight + titleHeight) - padding - labelHeight - padding);
            if (plot.Width <= 0 || plot.Height <= 0) return;

            if (titleHeight > 0)
                g.DrawString(YAxisTitle, Font, brush, padding, padding + legendHeight);

            DrawGridAndTicks(g, brush, plot, ticks, axisMin, axisMax);
            DrawCategoryLabels(g, brush, plot, padding);
            DrawSeries(g, plot, axisMin, axisMax);
            DrawLegend(g, brush, legend);
        }

        #region Layout helpers

        private List<(RectangleF Bounds, int SeriesIndex)> LayoutLegend(Graphics g, int padding, out float totalHeight)
        {
            var items = new List<(RectangleF, int)>();
            float lineHeight = Font.Height + padding / 2f;
            float markerWidth = Font.Height;
            float x = padding, y = padding;

            for (int i = 0; i < series.Count; i++)
            {
                float width = markerWidth + padding / 2f + g.MeasureString(series[i].Name, Font).Width;
                if (x + width > Width - padding && x > padding)
                {
                    x = padding;
                    y += lineHeight;
                }
                items.Add((new RectangleF(x, y, width, Font.Height), i));
                x += width + padding;
            }

            totalHeight = y + lineHeight;
            return items;
        }

        private void DrawLegend(Graphics g, Brush textBrush, List<(RectangleF Bounds, int SeriesIndex)> legend)
        {
            foreach ((RectangleF bounds, int index) in legend)
            {
                using var colorBrush = new SolidBrush(GetSeriesColor(index));
                float marker = Font.Height * 0.7f;
                g.FillRectangle(colorBrush, bounds.X, bounds.Y + (bounds.Height - marker) / 2, marker, marker);
                g.DrawString(series[index].Name, Font, textBrush, bounds.X + Font.Height, bounds.Y);
            }
        }

        private (double Min, double Max) GetAxisRange(List<double> values)
        {
            double min = values.Min();
            double max = values.Max();

            if (logScale)
            {
                double low = Math.Floor(Math.Log10(min));
                double high = Math.Ceiling(Math.Log10(max));
                if (high <= low) high = low + 1;
                return (Math.Pow(10, low), Math.Pow(10, high));
            }

            return (0, max * 1.05);
        }

        private List<double> GetTicks(double axisMin, double axisMax)
        {
            var ticks = new List<double>();
            if (logScale)
            {
                for (double exponent = Math.Log10(axisMin); exponent <= Math.Log10(axisMax) + 1e-9; exponent++)
                    ticks.Add(Math.Pow(10, Math.Round(exponent)));
            }
            else
            {
                const int intervals = 5;
                for (int i = 0; i <= intervals; i++)
                    ticks.Add(axisMin + (axisMax - axisMin) * i / intervals);
            }
            return ticks;
        }

        private float MapY(double value, RectangleF plot, double axisMin, double axisMax)
        {
            double fraction = logScale
                ? (Math.Log10(Math.Max(value, axisMin)) - Math.Log10(axisMin)) / (Math.Log10(axisMax) - Math.Log10(axisMin))
                : (value - axisMin) / (axisMax - axisMin);
            return (float)(plot.Bottom - fraction * plot.Height);
        }

        private float MapX(int categoryIndex, RectangleF plot)
            => plot.Left + (categoryIndex + 0.5f) * plot.Width / categories.Count;

        private static string FormatTick(double value)
            => value.ToString("G3", CultureInfo.CurrentCulture);

        #endregion

        #region Drawing helpers

        private void DrawGridAndTicks(Graphics g, Brush textBrush, RectangleF plot, List<double> ticks, double axisMin, double axisMax)
        {
            using var gridPen = new Pen(Color.Gainsboro);
            using var axisPen = new Pen(ForeColor);

            foreach (double tick in ticks)
            {
                float y = MapY(tick, plot, axisMin, axisMax);
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);

                string label = FormatTick(tick);
                SizeF size = g.MeasureString(label, Font);
                g.DrawString(label, Font, textBrush, plot.Left - size.Width - Font.Height / 4f, y - size.Height / 2);
            }

            g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
            g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
        }

        private void DrawCategoryLabels(Graphics g, Brush textBrush, RectangleF plot, int padding)
        {
            for (int i = 0; i < categories.Count; i++)
            {
                SizeF size = g.MeasureString(categories[i], Font);
                g.DrawString(categories[i], Font, textBrush, MapX(i, plot) - size.Width / 2, plot.Bottom + padding / 2f);
            }
        }

        private void DrawSeries(Graphics g, RectangleF plot, double axisMin, double axisMax)
        {
            float radius = Font.Height / 4f;

            for (int s = 0; s < series.Count; s++)
            {
                Color color = GetSeriesColor(s);
                using var pen = new Pen(color, Math.Max(2f, Font.Height / 8f));
                using var brush = new SolidBrush(color);

                PointF? previous = null;
                for (int i = 0; i < categories.Count && i < series[s].Values.Count; i++)
                {
                    double? value = series[s].Values[i];
                    if (!value.HasValue || value.Value <= 0)
                    {
                        previous = null;
                        continue;
                    }

                    var point = new PointF(MapX(i, plot), MapY(value.Value, plot, axisMin, axisMax));
                    if (previous.HasValue) g.DrawLine(pen, previous.Value, point);
                    g.FillEllipse(brush, point.X - radius, point.Y - radius, radius * 2, radius * 2);
                    previous = point;
                }
            }
        }

        private void DrawCenteredText(Graphics g, string text)
        {
            using var brush = new SolidBrush(ForeColor);
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(text, Font, brush, ClientRectangle, format);
        }

        #endregion

        #region Series colors

        // Colors are spread evenly around the color wheel, so any number of algorithms gets distinct colors.
        private Color GetSeriesColor(int index)
            => FromHsv(index * 360.0 / Math.Max(series.Count, 1), 0.75, 0.80);

        private static Color FromHsv(double hue, double saturation, double value)
        {
            double chroma = value * saturation;
            double second = chroma * (1 - Math.Abs(hue / 60 % 2 - 1));
            double match = value - chroma;

            (double r, double g, double b) = (int)(hue / 60) switch
            {
                0 => (chroma, second, 0.0),
                1 => (second, chroma, 0.0),
                2 => (0.0, chroma, second),
                3 => (0.0, second, chroma),
                4 => (second, 0.0, chroma),
                _ => (chroma, 0.0, second)
            };

            return Color.FromArgb((int)((r + match) * 255), (int)((g + match) * 255), (int)((b + match) * 255));
        }

        #endregion
    }
}
