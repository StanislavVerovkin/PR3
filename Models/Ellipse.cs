using System.Drawing;

namespace GeometryShapes
{
    public class Ellipse : Shape
    {
        public float RadiusX { get; private set; }
        public float RadiusY { get; private set; }

        public Ellipse(PointF center, float rx, float ry) : base(center)
        {
            RadiusX = System.Math.Max(0f, rx);
            RadiusY = System.Math.Max(0f, ry);
        }

        public override void Resize(float scaleFactor)
        {
            base.Resize(scaleFactor);
            if (scaleFactor > 0) { RadiusX *= scaleFactor; RadiusY *= scaleFactor; }
        }

        public override void DrawCore(Graphics g)
        {
            using (var pen = new Pen(Color, StrokeWidth / System.Math.Max(Scale, 1f)))
            using (var brush = new SolidBrush(FillColor))
            {
                var rect = new RectangleF(-RadiusX, -RadiusY, RadiusX * 2f, RadiusY * 2f);
                if (IsFilled) g.FillEllipse(brush, rect);
                g.DrawEllipse(pen, rect);
            }
        }

        protected override bool ContainsLocal(PointF local)
        {
            if (RadiusX <= 0 || RadiusY <= 0) return false;
            var nx = local.X / RadiusX;
            var ny = local.Y / RadiusY;
            return nx * nx + ny * ny <= 1f;
        }
    }
}
