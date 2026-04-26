using System;
using System.Drawing;

namespace GeometryShapes
{
    public class GeneralQuadrilateral : Quadrilateral
    {
        public GeneralQuadrilateral(PointF center, PointF p0, PointF p1, PointF p2, PointF p3) : base(center)
        {
            pts[0] = new PointF(p0.X - center.X, p0.Y - center.Y);
            pts[1] = new PointF(p1.X - center.X, p1.Y - center.Y);
            pts[2] = new PointF(p2.X - center.X, p2.Y - center.Y);
            pts[3] = new PointF(p3.X - center.X, p3.Y - center.Y);
        }
    }
}
