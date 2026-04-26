using System;
using System.Drawing;

namespace GeometryShapes
{
    public class ScaleneTriangle : Triangle
    {
        public ScaleneTriangle(PointF center, PointF a, PointF b, PointF c) : base(center)
        {
            points[0] = new PointF(a.X - center.X, a.Y - center.Y);
            points[1] = new PointF(b.X - center.X, b.Y - center.Y);
            points[2] = new PointF(c.X - center.X, c.Y - center.Y);
        }
    }
}
