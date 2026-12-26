using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SComAssistant.Controls
{
    public class RoundedButton : Control, IButtonControl
    {
        private int cornerRadius = 6;
        private Color normalBackColor = Color.White;
        private Color hoverBackColor = Color.FromArgb(241, 245, 249);
        private Color pressedBackColor = Color.FromArgb(226, 232, 240);
        private Color borderColor = Color.FromArgb(214, 222, 234);
        private float borderThickness = 1f;
        private bool isHovered;
        private bool isPressed;
        private bool isDefault;
        private DialogResult dialogResult = DialogResult.None;

        public RoundedButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.UserPaint,
                true);
            SetStyle(ControlStyles.StandardDoubleClick, false);
            TabStop = true;
            Cursor = Cursors.Hand;
            BackColor = Color.White;
            ForeColor = Color.FromArgb(51, 65, 85);
            Size = new Size(88, 30);
            UpdateStyles();
        }

        [Category("Behavior")]
        [DefaultValue(DialogResult.None)]
        public DialogResult DialogResult
        {
            get { return dialogResult; }
            set { dialogResult = value; }
        }

        [Category("Appearance")]
        [DefaultValue(6)]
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
        public Color NormalBackColor
        {
            get { return normalBackColor; }
            set
            {
                if (normalBackColor == value)
                    return;
                normalBackColor = value;
                BackColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color HoverBackColor
        {
            get { return hoverBackColor; }
            set
            {
                if (hoverBackColor == value)
                    return;
                hoverBackColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color PressedBackColor
        {
            get { return pressedBackColor; }
            set
            {
                if (pressedBackColor == value)
                    return;
                pressedBackColor = value;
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

        public void NotifyDefault(bool value)
        {
            if (isDefault == value)
                return;
            isDefault = value;
            Invalidate();
        }

        public void PerformClick()
        {
            if (Enabled && Visible)
                OnClick(EventArgs.Empty);
        }

        public void SetPalette(Color normal, Color hover, Color pressed, Color foreColor, Color border, float borderWidth = 1f)
        {
            normalBackColor = normal;
            hoverBackColor = hover;
            pressedBackColor = pressed;
            ForeColor = foreColor;
            borderColor = border;
            borderThickness = Math.Max(0f, borderWidth);
            BackColor = normal;
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled)
            {
                Focus();
                isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (isPressed)
            {
                isPressed = false;
                Invalidate();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                e.Handled = true;
                PerformClick();
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled)
            {
                isHovered = false;
                isPressed = false;
            }
            Invalidate();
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

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // No Win32 BUTTON background chrome: painted entirely inside OnPaint.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var outer = CardPanel.ResolveOuterBackColor(this);
            using (var bgBrush = new SolidBrush(outer))
            {
                g.FillRectangle(bgBrush, ClientRectangle);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color fill;
            Color stroke;
            Color textColor;
            var strokeWidth = borderThickness;

            if (!Enabled)
            {
                fill = Color.FromArgb(241, 245, 249);
                stroke = Color.FromArgb(226, 232, 240);
                textColor = Color.FromArgb(148, 163, 184);
                if (strokeWidth <= 0f)
                    strokeWidth = 1f;
            }
            else if (isPressed)
            {
                fill = pressedBackColor;
                stroke = borderColor;
                textColor = ForeColor;
            }
            else if (isHovered)
            {
                fill = hoverBackColor;
                stroke = borderColor;
                textColor = ForeColor;
            }
            else
            {
                fill = normalBackColor;
                stroke = borderColor;
                textColor = ForeColor;
            }

            var rect = new RectangleF(0.5f, 0.5f, Math.Max(1f, Width - 2f), Math.Max(1f, Height - 2f));
            var radius = Math.Min(cornerRadius, Math.Min(rect.Width, rect.Height) / 2f);

            using (var path = CardPanel.CreateRoundedPath(rect, radius))
            {
                using (var fillBrush = new SolidBrush(fill))
                {
                    g.FillPath(fillBrush, path);
                }

                if (strokeWidth > 0f && stroke.A > 0)
                {
                    using (var pen = new Pen(stroke, strokeWidth))
                    {
                        pen.Alignment = PenAlignment.Center;
                        g.DrawPath(pen, path);
                    }
                }
            }

            var textRect = new Rectangle(
                Padding.Left,
                Padding.Top,
                Math.Max(1, Width - Padding.Horizontal),
                Math.Max(1, Height - Padding.Vertical));

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                textRect,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
        }
    }
}
