using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SComAssistant.Controls
{
    public class CardPanel : Panel
    {
        private int cornerRadius = 10;
        private Color fillColor = Color.White;
        private Color borderColor = Color.FromArgb(218, 226, 238);
        private float borderThickness = 1f;

        public CardPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.UserPaint,
                true);
            BackColor = Color.White;
            UpdateStyles();
        }

        [Category("Appearance")]
        [DefaultValue(10)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set
            {
                var clamped = Math.Max(0, value);
                if (cornerRadius == clamped)
                    return;
                cornerRadius = clamped;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color FillColor
        {
            get { return fillColor; }
            set
            {
                if (fillColor == value)
                    return;
                fillColor = value;
                BackColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                if (borderColor == value)
                    return;
                borderColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue(1f)]
        public float BorderThickness
        {
            get { return borderThickness; }
            set
            {
                var clamped = Math.Max(0f, value);
                if (Math.Abs(borderThickness - clamped) < 0.01f)
                    return;
                borderThickness = clamped;
                Invalidate();
            }
        }

        internal static Color ResolveOuterBackColor(Control control)
        {
            var current = control != null ? control.Parent : null;
            while (current != null)
            {
                if (current.BackColor != Color.Transparent && current.BackColor.A == 255)
                    return current.BackColor;
                current = current.Parent;
            }
            return SystemColors.Control;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Painting happens in OnPaint with OptimizedDoubleBuffer to avoid flicker and artifacts.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var outer = ResolveOuterBackColor(this);
            using (var bgBrush = new SolidBrush(outer))
            {
                g.FillRectangle(bgBrush, ClientRectangle);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var rect = new RectangleF(0.5f, 0.5f, Math.Max(1f, Width - 2f), Math.Max(1f, Height - 2f));
            var radius = Math.Min(cornerRadius, Math.Min(rect.Width, rect.Height) / 2f);

            using (var path = CreateRoundedPath(rect, radius))
            {
                using (var fillBrush = new SolidBrush(fillColor))
                {
                    g.FillPath(fillBrush, path);
                }

                if (borderThickness > 0f && borderColor.A > 0)
                {
                    using (var pen = new Pen(borderColor, borderThickness))
                    {
                        pen.Alignment = PenAlignment.Center;
                        g.DrawPath(pen, path);
                    }
                }
            }
        }

        internal static GraphicsPath CreateRoundedPath(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0.1f)
            {
                path.AddRectangle(bounds);
                path.CloseFigure();
                return path;
            }

            var diameter = radius * 2f;
            var arc = new RectangleF(bounds.X, bounds.Y, diameter, diameter);

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.X;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
