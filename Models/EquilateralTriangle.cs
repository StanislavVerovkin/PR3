using System;
using System.Drawing;

namespace GeometryShapes
{
    public class EquilateralTriangle : Triangle
    {
        public float Side { get; private set; }

        public EquilateralTriangle(PointF center, float side) : base(center)
        {
            Side = System.Math.Max(0f, side);
            Recalculate();
        }

        void Recalculate()
        {
            float h = (float)(System.Math.Sqrt(3) / 2 * Side);
            points[0] = new PointF(0, -2f * h / 3f);
            points[1] = new PointF(-Side / 2f, h / 3f);
            points[2] = new PointF(Side / 2f, h / 3f);
        }

        public override void Resize(float scaleFactor)
        {
            base.Resize(scaleFactor);
            if (scaleFactor > 0) { Side *= scaleFactor; Recalculate(); }
        }
    }
}
