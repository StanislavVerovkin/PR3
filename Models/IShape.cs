using System.Drawing;

namespace GeometryShapes
{
    public interface IShape
    {
        PointF Position { get; set; }
        Color Color { get; set; }
        Color FillColor { get; set; }
        bool IsFilled { get; set; }
        float StrokeWidth { get; set; }
        float Scale { get; }
        float RotationDegrees { get; set; }

        void Move(float dx, float dy);
        void SetColor(Color color);
        void Resize(float scaleFactor);
        void Rotate(float degrees);
        void Draw(Graphics g);
        bool Contains(PointF worldPoint);
    }
}