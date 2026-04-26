using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShapes
{
    public class Sphere3D : Shape3D
    {
        public float Radius { get; private set; }

        public Sphere3D(PointF center, float radius) : base(center) { Radius = System.Math.Max(0f, radius); }

        public override void DrawCore(Graphics g)
        {
            using (var pen = new Pen(Color, StrokeWidth / System.Math.Max(Scale, 1f)))
            using (var brush = new SolidBrush(FillColor))
            {
                var rect = new RectangleF(-Radius, -Radius, Radius * 2f, Radius * 2f);
                if (IsFilled) g.FillEllipse(brush, rect);
                g.DrawEllipse(pen, rect);
                // simple equator for 3D cue
                g.DrawEllipse(pen, -Radius * 0.8f, -Radius * 0.2f, Radius * 1.6f, Radius * 0.4f);
            }
        }

        protected override bool ContainsLocal(PointF localPoint)
        {
            var d2 = localPoint.X * localPoint.X + localPoint.Y * localPoint.Y;
            return d2 <= Radius * Radius;
        }
    }
}
