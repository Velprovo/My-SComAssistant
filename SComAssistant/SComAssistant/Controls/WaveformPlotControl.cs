using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace SComAssistant.Controls
{
    public class WaveformPlotControl : Control
    {
        private static readonly Color[] SeriesColors =
        {
            Color.FromArgb(37, 99, 235),   // Blue
            Color.FromArgb(5, 150, 105),   // Emerald
            Color.FromArgb(217, 119, 6),   // Amber
            Color.FromArgb(225, 29, 72),   // Rose
            Color.FromArgb(124, 58, 237),  // Violet
            Color.FromArgb(8, 145, 178),   // Cyan
            Color.FromArgb(71, 85, 105),   // Slate
            Color.FromArgb(79, 70, 229)    // Indigo
        };

        private sealed class ChannelSeries
        {
            public string Label { get; set; }
            public Color Color { get; set; }
            public List<double> Values { get; set; }
        }

        private readonly List<ChannelSeries> channels = new List<ChannelSeries>();
        private int maxPoints = 500;
        private int sampleCount;

        public WaveformPlotControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.UserPaint,
                true);
            BackColor = Color.FromArgb(248, 250, 252);
            ForeColor = Color.FromArgb(100, 116, 139);
            Font = new Font("Microsoft YaHei UI", 8.25F);
            Size = new Size(320, 240);
            UpdateStyles();
        }

        [Category("Behavior")]
        [DefaultValue(500)]
        public int MaxPoints
        {
            get { return maxPoints; }
            set
            {
                var clamped = Math.Max(50, Math.Min(5000, value));
                if (maxPoints == clamped)
                    return;
                maxPoints = clamped;
                TrimAllSeries();
                Invalidate();
            }
        }

        [Browsable(false)]
        public int ChannelCount
        {
            get { return channels.Count; }
        }

        [Browsable(false)]
        public int SampleCount
        {
            get { return sampleCount; }
        }

        public void AddSample(double[] values, string[] labels = null)
        {
            if (values == null || values.Length == 0)
                return;

            var count = Math.Min(values.Length, SeriesColors.Length);
            while (channels.Count < count)
            {
                var idx = channels.Count;
                var label = (labels != null && idx < labels.Length && !string.IsNullOrWhiteSpace(labels[idx]))
                    ? labels[idx]
                    : ("CH" + (idx + 1));

                var initial = new List<double>(sampleCount + 1);
                for (var p = 0; p < sampleCount; p++)
                    initial.Add(double.NaN);

                channels.Add(new ChannelSeries
                {
                    Label = label,
                    Color = SeriesColors[idx % SeriesColors.Length],
                    Values = initial
                });
            }

            for (var i = 0; i < channels.Count; i++)
            {
                if (i < count)
                {
                    if (labels != null && i < labels.Length && !string.IsNullOrWhiteSpace(labels[i]))
                        channels[i].Label = labels[i];
                    channels[i].Values.Add(values[i]);
                }
                else
                {
                    channels[i].Values.Add(double.NaN);
                }
            }

            sampleCount++;
            TrimAllSeries();
            Invalidate();
        }

        public void Clear()
        {
            channels.Clear();
            sampleCount = 0;
            Invalidate();
        }

        public string ExportCsv()
        {
            var sb = new StringBuilder();
            sb.Append("Index");
            for (var c = 0; c < channels.Count; c++)
            {
                sb.Append(',');
                sb.Append(channels[c].Label);
            }
            sb.AppendLine();

            for (var i = 0; i < sampleCount; i++)
            {
                sb.Append(i);
                for (var c = 0; c < channels.Count; c++)
                {
                    sb.Append(',');
                    var val = i < channels[c].Values.Count ? channels[c].Values[i] : double.NaN;
                    if (!double.IsNaN(val) && !double.IsInfinity(val))
                        sb.Append(val.ToString("G", CultureInfo.InvariantCulture));
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        private void TrimAllSeries()
        {
            if (sampleCount <= maxPoints)
                return;

            var remove = sampleCount - maxPoints;
            for (var i = 0; i < channels.Count; i++)
            {
                if (channels[i].Values.Count >= remove)
                    channels[i].Values.RemoveRange(0, remove);
                else
                    channels[i].Values.Clear();
            }
            sampleCount = maxPoints;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var legendHeight = channels.Count > 0 ? 28 : 8;
            var leftMargin = 46;
            var rightMargin = 10;
            var topMargin = legendHeight + 4;
            var bottomMargin = 14;

            var plotRect = new Rectangle(
                leftMargin,
                topMargin,
                Math.Max(20, Width - leftMargin - rightMargin),
                Math.Max(20, Height - topMargin - bottomMargin));

            DrawGrid(g, plotRect);

            if (sampleCount == 0 || channels.Count == 0)
            {
                var hintRect = new Rectangle(12, 12, Math.Max(10, Width - 24), Math.Max(10, Height - 24));
                TextRenderer.DrawText(
                    g,
                    "启用绘图后自动解析每行数值\r\n示例：12.5, 36.8  或  temp:25.4, hum:60.1",
                    Font,
                    hintRect,
                    Color.FromArgb(148, 163, 184),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }

            double minVal;
            double maxVal;
            ComputeRange(out minVal, out maxVal);

            DrawLegend(g, new Rectangle(8, 4, Math.Max(10, Width - 16), legendHeight - 2));
            DrawYAxisLabels(g, plotRect, minVal, maxVal);
            DrawSeriesLines(g, plotRect, minVal, maxVal);
        }

        private void DrawGrid(Graphics g, Rectangle plotRect)
        {
            using (var borderPen = new Pen(Color.FromArgb(218, 226, 238), 1f))
            using (var gridPen = new Pen(Color.FromArgb(226, 232, 240), 1f))
            {
                gridPen.DashStyle = DashStyle.Dash;
                for (var i = 1; i <= 3; i++)
                {
                    var y = plotRect.Top + (plotRect.Height * i) / 4;
                    g.DrawLine(gridPen, plotRect.Left, y, plotRect.Right, y);
                }
                for (var i = 1; i <= 4; i++)
                {
                    var x = plotRect.Left + (plotRect.Width * i) / 5;
                    g.DrawLine(gridPen, x, plotRect.Top, x, plotRect.Bottom);
                }
                g.DrawRectangle(borderPen, plotRect);
            }
        }

        private void ComputeRange(out double minVal, out double maxVal)
        {
            minVal = double.MaxValue;
            maxVal = double.MinValue;
            var hasData = false;

            for (var c = 0; c < channels.Count; c++)
            {
                var list = channels[c].Values;
                for (var i = 0; i < list.Count; i++)
                {
                    var v = list[i];
                    if (double.IsNaN(v) || double.IsInfinity(v))
                        continue;
                    hasData = true;
                    if (v < minVal) minVal = v;
                    if (v > maxVal) maxVal = v;
                }
            }

            if (!hasData)
            {
                minVal = 0;
                maxVal = 100;
                return;
            }

            var span = maxVal - minVal;
            if (span < 1e-6)
            {
                var pad = Math.Max(1.0, Math.Abs(maxVal) * 0.1);
                minVal -= pad;
                maxVal += pad;
            }
            else
            {
                var pad = span * 0.1;
                minVal -= pad;
                maxVal += pad;
            }
        }

        private void DrawYAxisLabels(Graphics g, Rectangle plotRect, double minVal, double maxVal)
        {
            var labelColor = Color.FromArgb(100, 116, 139);
            for (var i = 0; i <= 4; i++)
            {
                var ratio = i / 4.0;
                var value = maxVal - (maxVal - minVal) * ratio;
                var y = plotRect.Top + (int)(plotRect.Height * ratio) - 7;
                var text = Math.Abs(value) >= 1000 ? value.ToString("F0", CultureInfo.InvariantCulture)
                         : Math.Abs(value) >= 10 ? value.ToString("F1", CultureInfo.InvariantCulture)
                         : value.ToString("F2", CultureInfo.InvariantCulture);

                var rect = new Rectangle(0, y, plotRect.Left - 5, 14);
                TextRenderer.DrawText(g, text, Font, rect, labelColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void DrawLegend(Graphics g, Rectangle legendRect)
        {
            var x = legendRect.Left;
            var y = legendRect.Top + 4;
            for (var c = 0; c < channels.Count; c++)
            {
                var ch = channels[c];
                var latestText = "-";
                for (var i = ch.Values.Count - 1; i >= 0; i--)
                {
                    var v = ch.Values[i];
                    if (!double.IsNaN(v) && !double.IsInfinity(v))
                    {
                        latestText = v.ToString("G5", CultureInfo.InvariantCulture);
                        break;
                    }
                }

                var labelText = ch.Label + ": " + latestText;
                var textSize = TextRenderer.MeasureText(g, labelText, Font, new Size(200, 20), TextFormatFlags.NoPadding);
                if (x + 14 + textSize.Width > legendRect.Right)
                    break;

                using (var dotBrush = new SolidBrush(ch.Color))
                {
                    g.FillEllipse(dotBrush, x, y + 3, 8, 8);
                }

                TextRenderer.DrawText(
                    g,
                    labelText,
                    Font,
                    new Rectangle(x + 12, y - 1, textSize.Width + 4, 16),
                    Color.FromArgb(51, 65, 85),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                x += 22 + textSize.Width;
            }
        }

        private void DrawSeriesLines(Graphics g, Rectangle plotRect, double minVal, double maxVal)
        {
            var span = maxVal - minVal;
            if (span <= 0)
                return;

            var oldClip = g.Clip;
            g.SetClip(plotRect);
            try
            {
                var denom = Math.Max(1, sampleCount - 1);
                for (var c = 0; c < channels.Count; c++)
                {
                    var series = channels[c];
                    var values = series.Values;
                    if (values.Count == 0)
                        continue;

                    using (var pen = new Pen(series.Color, 1.75f))
                    {
                        pen.LineJoin = LineJoin.Round;
                        var segment = new List<PointF>(values.Count);

                        for (var i = 0; i < values.Count; i++)
                        {
                            var v = values[i];
                            if (double.IsNaN(v) || double.IsInfinity(v))
                            {
                                FlushSegment(g, pen, segment, series.Color);
                                continue;
                            }

                            var px = plotRect.Left + (sampleCount == 1 ? plotRect.Width / 2f : (float)i / denom * plotRect.Width);
                            var py = plotRect.Bottom - (float)((v - minVal) / span * plotRect.Height);
                            segment.Add(new PointF(px, py));
                        }

                        FlushSegment(g, pen, segment, series.Color);
                    }
                }
            }
            finally
            {
                g.Clip = oldClip;
            }
        }

        private static void FlushSegment(Graphics g, Pen pen, List<PointF> segment, Color color)
        {
            if (segment.Count >= 2)
            {
                g.DrawLines(pen, segment.ToArray());
            }
            else if (segment.Count == 1)
            {
                using (var dotBrush = new SolidBrush(color))
                {
                    g.FillEllipse(dotBrush, segment[0].X - 2.5f, segment[0].Y - 2.5f, 5f, 5f);
                }
            }
            segment.Clear();
        }
    }
}
