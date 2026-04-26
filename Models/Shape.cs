using System;
using System.Drawing;

namespace GeometryShapes
{
    public abstract class Shape : IShape
    {
        public PointF Position { get; set; }
        public Color Color { get; set; } = Color.Black;
        public Color FillColor { get; set; } = Color.Transparent;
        public bool IsFilled { get; set; } = false;
        public float StrokeWidth { get; set; } = 1f;
        public float Scale { get; private set; } = 1f;
        public float RotationDegrees { get; set; } = 0f;

        protected Shape(PointF position) { Position = position; }

        public virtual void Move(float dx, float dy) => Position = new PointF(Position.X + dx, Position.Y + dy);
        public virtual void SetColor(Color color) => Color = color;
        public virtual void Resize(float scaleFactor) { if (scaleFactor > 0) Scale *= scaleFactor; }
        public virtual void Rotate(float degrees) => RotationDegrees = (RotationDegrees + degrees) % 360f;

        public abstract void DrawCore(Graphics g);

        public void Draw(Graphics g)
        {
            var state = g.Save();
            g.TranslateTransform(Position.X, Position.Y);
            g.RotateTransform(RotationDegrees);
            g.ScaleTransform(Scale, Scale);
            DrawCore(g);
            g.Restore(state);
        }

        public virtual bool Contains(PointF worldPoint)
        {
            var local = new PointF(worldPoint.X - Position.X, worldPoint.Y - Position.Y);
            if (Scale != 0f) { local.X /= Scale; local.Y /= Scale; }

            if (RotationDegrees != 0f)
            {
                var radians = -RotationDegrees * (float)Math.PI / 180f;
                var cos = (float)Math.Cos(radians);
                var sin = (float)Math.Sin(radians);
                var x = local.X * cos - local.Y * sin;
                var y = local.X * sin + local.Y * cos;
                local = new PointF(x, y);
            }

            return ContainsLocal(local);
        }

        protected abstract bool ContainsLocal(PointF localPoint);

        protected static bool PointInPolygon(PointF[] polygon, PointF test)
        {
            bool inside = false;
            int j = polygon.Length - 1;
            for (int i = 0; i < polygon.Length; j = i++)
            {
                var xi = polygon[i].X; var yi = polygon[i].Y;
                var xj = polygon[j].X; var yj = polygon[j].Y;
                bool intersect = ((yi > test.Y) != (yj > test.Y)) &&
                                 (test.X < (xj - xi) * (test.Y - yi) / (yj - yi + float.Epsilon) + xi);
                if (intersect) inside = !inside;
            }
            return inside;
        }
    }
}
