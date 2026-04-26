using System.Drawing;

namespace GeometryShapes
{
    public class Parallelogram : Quadrilateral
    {
        public float Width { get; private set; }
        public float Height { get; private set; }
        public float Offset { get; private set; }

        public Parallelogram(PointF center, float width, float height, float offset) : base(center)
        {
            Width = System.Math.Max(0f, width); Height = System.Math.Max(0f, height); Offset = offset;
            Recalculate();
        }

        void Recalculate()
        {
            pts[0] = new PointF(-Width / 2f + Offset / 2f, -Height / 2f);
            pts[1] = new PointF(Width / 2f + Offset / 2f, -Height / 2f);
            pts[2] = new PointF(Width / 2f - Offset / 2f, Height / 2f);
            pts[3] = new PointF(-Width / 2f - Offset / 2f, Height / 2f);
        }

        public override void Resize(float scaleFactor)
        {
            base.Resize(scaleFactor);
            if (scaleFactor > 0) { Width *= scaleFactor; Height *= scaleFactor; Offset *= scaleFactor; Recalculate(); }
        }
    }
}
