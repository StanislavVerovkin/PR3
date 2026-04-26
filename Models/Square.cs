using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace GeometryShapes
{
    public class Square : RectangleShape
    {
        public Square(PointF center, float side) : base(center, side, side) { }
    }
}
