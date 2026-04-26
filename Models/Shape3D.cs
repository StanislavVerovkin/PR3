using System.Drawing;

namespace GeometryShapes
{
    public abstract class Shape3D : Shape
    {
        protected Shape3D(PointF pos) : base(pos) { }

        protected struct Point3 { public float X, Y, Z; public Point3(float x, float y, float z) { X = x; Y = y; Z = z; } }

        protected PointF Project(Point3 p, float depthFactor = 0.5f)
        {
            float px = p.X + p.Z * depthFactor;
            float py = p.Y + p.Z * depthFactor;
            return new PointF(px, py);
        }
    }
}
