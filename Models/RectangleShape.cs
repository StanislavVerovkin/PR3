using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShapes
{
    public class RectangleShape : Quadrilateral
    {
        public float Width { get; private set; }
        public float Height { get; private set; }

        public RectangleShape(PointF center, float width, float height) : base(center)
        {
            Width = System.Math.Max(0f, width); Height = System.Math.Max(0f, height);
            Recalculate();
        }

        void Recalculate()
        {
            pts[0] = new PointF(-Width / 2f, -Height / 2f);
            pts[1] = new PointF(Width / 2f, -Height / 2f);
            pts[2] = new PointF(Width / 2f, Height / 2f);
            pts[3] = new PointF(-Width / 2f, Height / 2f);
        }

        public override void Resize(float scaleFactor)
        {
            base.Resize(scaleFactor);
            if (scaleFactor > 0) { Width *= scaleFactor; Height *= scaleFactor; Recalculate(); }
        }
    }
}
