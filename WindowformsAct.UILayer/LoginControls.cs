using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace WindowformsAct.UILayer
{
    internal static class RoundedShape
    {
        public static GraphicsPath Create(Rectangle bounds, int radius)
        {
            int d = Math.Max(1, radius * 2);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // A panel with rounded corners, a fill color and a border (the border changes color when Highlighted)
    internal class RoundedPanel : Panel
    {
        private bool highlighted;

        [DefaultValue(10)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Radius { get; set; } = 10;

        [DefaultValue(typeof(Color), "White")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FillColor { get; set; } = Color.White;

        [DefaultValue(typeof(Color), "Gainsboro")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor { get; set; } = Color.Gainsboro;

        [DefaultValue(typeof(Color), "HotPink")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FocusBorderColor { get; set; } = Color.HotPink;

        [DefaultValue(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Highlighted
        {
            get { return highlighted; }
            set
            {
                highlighted = value;
                Invalidate();
            }
        }

        public RoundedPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = (int)(Radius * DeviceDpi / 96f);
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = RoundedShape.Create(bounds, radius))
            using (SolidBrush fill = new SolidBrush(FillColor))
            using (Pen border = new Pen(highlighted ? FocusBorderColor : BorderColor, highlighted ? 1.6f : 1f))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
            }

            base.OnPaint(e);
        }
    }

    internal enum IconKind
    {
        User,
        Lock,
        Eye,
        EyeOff
    }

    // A small line icon drawn with GDI+ (no image files needed)
    internal class IconBox : Control
    {
        [DefaultValue(IconKind.User)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public IconKind Kind
        {
            get { return kind; }
            set
            {
                kind = value;
                Invalidate();
            }
        }

        private IconKind kind = IconKind.User;

        [DefaultValue(typeof(Color), "122, 96, 104")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color IconColor { get; set; } = Color.FromArgb(122, 96, 104);

        public IconBox()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Everything below is drawn on a 20 x 20 grid and scaled to the control size
            g.ScaleTransform(Width / 20f, Height / 20f);

            using (Pen pen = new Pen(IconColor, 1.6f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                if (kind == IconKind.User)
                {
                    g.DrawEllipse(pen, 6.5f, 2.5f, 7f, 7f);
                    g.DrawArc(pen, 3f, 11.5f, 14f, 14f, 180, 180);
                }
                else if (kind == IconKind.Lock)
                {
                    using (GraphicsPath body = RoundedShape.Create(new Rectangle(4, 9, 12, 9), 2))
                    {
                        g.DrawPath(pen, body);
                    }

                    g.DrawArc(pen, 6f, 2.5f, 8f, 9f, 180, 180);
                    g.DrawLine(pen, 6f, 7f, 6f, 9f);
                    g.DrawLine(pen, 14f, 7f, 14f, 9f);

                    using (SolidBrush dot = new SolidBrush(IconColor))
                    {
                        g.FillEllipse(dot, 8.8f, 12f, 2.4f, 2.4f);
                    }
                }
                else
                {
                    using (GraphicsPath eye = new GraphicsPath())
                    {
                        eye.AddBezier(1.5f, 10f, 6f, 3.5f, 14f, 3.5f, 18.5f, 10f);
                        eye.AddBezier(18.5f, 10f, 14f, 16.5f, 6f, 16.5f, 1.5f, 10f);
                        g.DrawPath(pen, eye);
                    }

                    g.DrawEllipse(pen, 7.2f, 7.2f, 5.6f, 5.6f);

                    if (kind == IconKind.EyeOff)
                    {
                        g.DrawLine(pen, 3.5f, 17f, 16.5f, 3f);
                    }
                }
            }
        }
    }

    // A flat, rounded button that changes color when the mouse is over it
    internal class RoundedButton : Button
    {
        private bool hover;
        private bool pressed;

        [DefaultValue(10)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Radius { get; set; } = 10;

        [DefaultValue(typeof(Color), "250, 64, 99")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color NormalColor { get; set; } = Color.FromArgb(250, 64, 99);

        [DefaultValue(typeof(Color), "232, 48, 84")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color HoverColor { get; set; } = Color.FromArgb(232, 48, 84);

        [DefaultValue(typeof(Color), "210, 36, 70")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PressedColor { get; set; } = Color.FromArgb(210, 36, 70);

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            pressed = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            pressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;

            // Paint what is behind the button first, so the rounded corners show the form's background
            ButtonRenderer.DrawParentBackground(g, ClientRectangle, this);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill = pressed ? PressedColor : (hover ? HoverColor : NormalColor);
            int radius = (int)(Radius * DeviceDpi / 96f);

            using (GraphicsPath path = RoundedShape.Create(new Rectangle(0, 0, Width - 1, Height - 1), radius))
            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }
}
