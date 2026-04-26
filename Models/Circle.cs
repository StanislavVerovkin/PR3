using System;
using System.Drawing;

namespace GeometryShapes
{
    public class Circle : Shape
    {
        public float Radius { get; private set; }

        public Circle(PointF center, float radius) : base(center) { Radius = System.Math.Max(0f, radius); }

        public override void Resize(float scaleFactor)
        {
            base.Resize(scaleFactor);
            if (scaleFactor > 0) Radius *= scaleFactor;
        }

        public override void DrawCore(Graphics g)
        {
            using (var pen = new Pen(Color, StrokeWidth / System.Math.Max(Scale, 1f)))
            using (var brush = new SolidBrush(FillColor))
            {
                var rect = new RectangleF(-Radius, -Radius, Radius * 2f, Radius * 2f);
                if (IsFilled) g.FillEllipse(brush, rect);
                g.DrawEllipse(pen, rect);
            }
        }

        protected override bool ContainsLocal(PointF localPoint)
        {
            var d2 = localPoint.X * localPoint.X + localPoint.Y * localPoint.Y;
            return d2 <= Radius * Radius;
        }
    }
}
