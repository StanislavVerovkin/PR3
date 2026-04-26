using System.Drawing;

namespace GeometryShapes
{
    public class Rhombus : Quadrilateral
    {
        public float DiagonalH { get; private set; }
        public float DiagonalV { get; private set; }

        public Rhombus(PointF center, float d1, float d2) : base(center)
        {
            DiagonalH = System.Math.Max(0f, d1); DiagonalV = System.Math.Max(0f, d2);
            Recalculate();
        }

        void Recalculate()
        {
            pts[0] = new PointF(0, -DiagonalV / 2f);
            pts[1] = new PointF(DiagonalH / 2f, 0);
            pts[2] = new PointF(0, DiagonalV / 2f);
            pts[3] = new PointF(-DiagonalH / 2f, 0);
        }

        public override void Resize(float scaleFactor)
        {
            base.Resize(scaleFactor);
            if (scaleFactor > 0) { DiagonalH *= scaleFactor; DiagonalV *= scaleFactor; Recalculate(); }
        }
    }
}
