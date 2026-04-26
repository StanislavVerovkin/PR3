using System.Drawing;

namespace GeometryShapes
{
    public abstract class Triangle : Shape
    {
        protected PointF[] points = new PointF[3];

        protected Triangle(PointF position) : base(position) { }

        public override void DrawCore(Graphics g)
        {
            using (var pen = new Pen(Color, StrokeWidth / System.Math.Max(Scale, 1f)))
            using (var brush = new SolidBrush(FillColor))
            {
                if (IsFilled) g.FillPolygon(brush, points);
                g.DrawPolygon(pen, points);
            }
        }

        protected override bool ContainsLocal(PointF localPoint) => PointInPolygon(points, localPoint);
    }
}
