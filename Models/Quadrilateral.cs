using System.Drawing;

namespace GeometryShapes
{
    public abstract class Quadrilateral : Shape
    {
        protected PointF[] pts = new PointF[4];

        protected Quadrilateral(PointF pos) : base(pos) { }

        public override void DrawCore(Graphics g)
        {
            using (var pen = new Pen(Color, StrokeWidth / System.Math.Max(Scale, 1f)))
            using (var brush = new SolidBrush(FillColor))
            {
                if (IsFilled) g.FillPolygon(brush, pts);
                g.DrawPolygon(pen, pts);
            }
        }

        protected override bool ContainsLocal(PointF localPoint) => PointInPolygon(pts, localPoint);
    }
}
