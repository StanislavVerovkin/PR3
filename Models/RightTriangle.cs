using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShapes
{
    public class RightTriangle : Triangle
    {
        public float Width { get; private set; }
        public float Height { get; private set; }

        public RightTriangle(PointF center, float width, float height) : base(center)
        {
            Width = System.Math.Max(0f, width); Height = System.Math.Max(0f, height);
            Recalculate();
        }

        void Recalculate()
        {
            points[0] = new PointF(-Width / 2f, Height / 2f);
            points[1] = new PointF(-Width / 2f, -Height / 2f);
            points[2] = new PointF(Width / 2f, Height / 2f);
        }

        public override void Resize(float scaleFactor)
        {
            base.Resize(scaleFactor);
            if (scaleFactor > 0) { Width *= scaleFactor; Height *= scaleFactor; Recalculate(); }
        }
    }
}
