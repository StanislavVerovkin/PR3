using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShapes
{
    public class Cube : Shape3D
    {
        public float Size { get; private set; }

        public Cube(PointF center, float size) : base(center)
        {
            Size = System.Math.Max(0f, size);
        }

        public override void DrawCore(Graphics g)
        {
            var half = Size / 2f;
            var pts3 = new[]
            {
                new Point3(-half, -half, -half),
                new Point3(half, -half, -half),
                new Point3(half, half, -half),
                new Point3(-half, half, -half),
                new Point3(-half, -half, half),
                new Point3(half, -half, half),
                new Point3(half, half, half),
                new Point3(-half, half, half),
            };
            var proj = new PointF[8];
            for (int i = 0; i < 8; i++) proj[i] = Project(pts3[i], 0.5f);

            int[][] edges = {
                new[]{0,1},new[]{1,2},new[]{2,3},new[]{3,0},
                new[]{4,5},new[]{5,6},new[]{6,7},new[]{7,4},
                new[]{0,4},new[]{1,5},new[]{2,6},new[]{3,7}
            };

            using (var pen = new Pen(Color, StrokeWidth / System.Math.Max(Scale, 1f)))
            {
                foreach (var e in edges) g.DrawLine(pen, proj[e[0]], proj[e[1]]);
            }
        }

        protected override bool ContainsLocal(PointF localPoint)
        {
            var half = Size / 2f;
            return localPoint.X >= -half && localPoint.X <= half && localPoint.Y >= -half && localPoint.Y <= half;
        }
    }
}
