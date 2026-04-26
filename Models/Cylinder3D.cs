using System.Drawing;

namespace GeometryShapes
{
    public class Cylinder3D : Shape3D
    {
        public float Radius { get; private set; }
        public float Height { get; private set; }

        public Cylinder3D(PointF center, float radius, float height) : base(center)
        {
            Radius = System.Math.Max(0f, radius); Height = System.Math.Max(0f, height);
        }

        public override void DrawCore(Graphics g)
        {
            using (var pen = new Pen(Color, StrokeWidth / System.Math.Max(Scale, 1f)))
            using (var brush = new SolidBrush(FillColor))
            {
                float top = -Height / 2f;
                float bottom = Height / 2f;
                var topRect = new RectangleF(-Radius, top - Radius * 0.2f, Radius * 2, Radius * 0.4f);
                var bottomRect = new RectangleF(-Radius, bottom - Radius * 0.2f, Radius * 2, Radius * 0.4f);
                if (IsFilled) g.FillEllipse(brush, topRect);
                g.DrawEllipse(pen, topRect);
                g.DrawLine(pen, -Radius, top, -Radius, bottom);
                g.DrawLine(pen, Radius, top, Radius, bottom);
                if (IsFilled) g.FillEllipse(brush, bottomRect);
                g.DrawEllipse(pen, bottomRect);
            }
        }

        protected override bool ContainsLocal(PointF localPoint)
        {
            float top = -Height / 2f;
            float bottom = Height / 2f;
            if (localPoint.Y < top || localPoint.Y > bottom) return false;
            return localPoint.X >= -Radius && localPoint.X <= Radius;
        }
    }
}
