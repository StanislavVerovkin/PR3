using System.Drawing;

namespace GeometryShapes
{
    public class Trapezoid : Quadrilateral
    {
        public float TopWidth { get; private set; }
        public float BottomWidth { get; private set; }
        public float Height { get; private set; }

        public Trapezoid(PointF center, float topWidth, float bottomWidth, float height) : base(center)
        {
            TopWidth = System.Math.Max(0f, topWidth); BottomWidth = System.Math.Max(0f, bottomWidth); Height = System.Math.Max(0f, height);
            Recalculate();
        }

        void Recalculate()
        {
            pts[0] = new PointF(-TopWidth / 2f, -Height / 2f);
            pts[1] = new PointF(TopWidth / 2f, -Height / 2f);
            pts[2] = new PointF(BottomWidth / 2f, Height / 2f);
            pts[3] = new PointF(-BottomWidth / 2f, Height / 2f);
        }

        public override void Resize(float scaleFactor)
        {
            base.Resize(scaleFactor);
            if (scaleFactor > 0) { TopWidth *= scaleFactor; BottomWidth *= scaleFactor; Height *= scaleFactor; Recalculate(); }
        }
    }
}