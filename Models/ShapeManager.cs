using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

namespace GeometryShapes
{
    public class ShapeManager
    {
        private readonly List<Shape> shapes = new List<Shape>();
        private Shape selected;

        public IReadOnlyList<Shape> Shapes => shapes.AsReadOnly();

        public Shape Selected
        {
            get => selected;
            private set
            {
                if (selected == value) return;
                selected = value;
                SelectedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public event EventHandler SelectedChanged;
        public event EventHandler ShapesChanged;

        public void Add(Shape s)
        {
            if (s == null) return;
            shapes.Add(s);
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool Remove(Shape s)
        {
            if (s == null) return false;
            var removed = shapes.Remove(s);
            if (removed)
            {
                if (Selected == s) Selected = null;
                ShapesChanged?.Invoke(this, EventArgs.Empty);
            }
            return removed;
        }

        public void Clear()
        {
            shapes.Clear();
            Selected = null;
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public Shape HitTest(PointF p)
        {
            for (int i = shapes.Count - 1; i >= 0; i--)
            {
                if (shapes[i].Contains(p)) return shapes[i];
            }
            return null;
        }

        public void SelectAt(PointF p)
        {
            Selected = HitTest(p);
        }

        public void Select(Shape s)
        {
            Selected = s;
        }

        public void MoveSelected(float dx, float dy)
        {
            if (Selected == null) return;
            Selected.Move(dx, dy);
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void ResizeSelected(float scaleFactor)
        {
            if (Selected == null) return;
            Selected.Resize(scaleFactor);
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void RotateSelected(float degrees)
        {
            if (Selected == null) return;
            Selected.Rotate(degrees);
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetSelectedColor(Color color)
        {
            if (Selected == null) return;
            Selected.SetColor(color);
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetSelectedFill(Color fill, bool filled)
        {
            if (Selected == null) return;
            Selected.FillColor = fill;
            Selected.IsFilled = filled;
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetSelectedStroke(float stroke)
        {
            if (Selected == null) return;
            Selected.StrokeWidth = stroke;
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void BringToFront(Shape s)
        {
            if (s == null) return;
            if (!shapes.Remove(s)) return;
            shapes.Add(s);
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SendToBack(Shape s)
        {
            if (s == null) return;
            if (!shapes.Remove(s)) return;
            shapes.Insert(0, s);
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SaveToFile(string path)
        {
            using (var sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                foreach (var s in shapes)
                {
                    var sb = new StringBuilder();
                    sb.Append(s.GetType().Name);
                    sb.Append('|');
                    sb.Append("x=").Append(s.Position.X.ToString(CultureInfo.InvariantCulture)).Append(';');
                    sb.Append("y=").Append(s.Position.Y.ToString(CultureInfo.InvariantCulture)).Append(';');
                    sb.Append("c=").Append(s.Color.ToArgb()).Append(';');
                    sb.Append("fc=").Append(s.FillColor.ToArgb()).Append(';');
                    sb.Append("filled=").Append(s.IsFilled ? "1" : "0").Append(';');
                    sb.Append("stroke=").Append(s.StrokeWidth.ToString(CultureInfo.InvariantCulture)).Append(';');
                    sb.Append("scale=").Append(s.Scale.ToString(CultureInfo.InvariantCulture)).Append(';');
                    sb.Append("rot=").Append(s.RotationDegrees.ToString(CultureInfo.InvariantCulture)).Append(';');

                    switch (s)
                    {
                        case Square sq:
                            sb.Append("side=").Append(sq.Width.ToString(CultureInfo.InvariantCulture)).Append(';');
                            break;
                        case RectangleShape r:
                            sb.Append("w=").Append(r.Width.ToString(CultureInfo.InvariantCulture)).Append(';');
                            sb.Append("h=").Append(r.Height.ToString(CultureInfo.InvariantCulture)).Append(';');
                            break;
                        case Circle c:
                            sb.Append("r=").Append(c.Radius.ToString(CultureInfo.InvariantCulture)).Append(';');
                            break;
                        case Ellipse e:
                            sb.Append("rx=").Append(e.RadiusX.ToString(CultureInfo.InvariantCulture)).Append(';');
                            sb.Append("ry=").Append(e.RadiusY.ToString(CultureInfo.InvariantCulture)).Append(';');
                            break;
                        case EquilateralTriangle et:
                            sb.Append("side=").Append(et.Side.ToString(CultureInfo.InvariantCulture)).Append(';');
                            break;
                        case RightTriangle rt:
                            sb.Append("w=").Append(rt.Width.ToString(CultureInfo.InvariantCulture)).Append(';');
                            sb.Append("h=").Append(rt.Height.ToString(CultureInfo.InvariantCulture)).Append(';');
                            break;
                        case Cube cu:
                            sb.Append("size=").Append(cu.Size.ToString(CultureInfo.InvariantCulture)).Append(';');
                            break;
                        case Sphere3D sp:
                            sb.Append("r=").Append(sp.Radius.ToString(CultureInfo.InvariantCulture)).Append(';');
                            break;
                        case Cylinder3D cy:
                            sb.Append("r=").Append(cy.Radius.ToString(CultureInfo.InvariantCulture)).Append(';');
                            sb.Append("h=").Append(cy.Height.ToString(CultureInfo.InvariantCulture)).Append(';');
                            break;
                    }

                    sw.WriteLine(sb.ToString());
                }
            }
        }

        public void LoadFromFile(string path)
        {
            var list = new List<Shape>();
            foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(new[] { '|' }, 2);
                if (parts.Length != 2) continue;
                var type = parts[0];
                var kv = parts[1].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in kv)
                {
                    var p = item.Split(new[] { '=' }, 2);
                    if (p.Length == 2) dict[p[0]] = p[1];
                }

                float x = ParseFloat(dict, "x");
                float y = ParseFloat(dict, "y");
                var pos = new PointF(x, y);
                var color = ParseColor(dict, "c", Color.Black);
                var fill = ParseColor(dict, "fc", Color.Transparent);
                var filled = dict.ContainsKey("filled") && dict["filled"] == "1";
                var stroke = ParseFloat(dict, "stroke", 1f);
                var scale = ParseFloat(dict, "scale", 1f);
                var rot = ParseFloat(dict, "rot", 0f);

                Shape s = null;
                switch (type)
                {
                    case "Square":
                        s = new Square(pos, ParseFloat(dict, "side"));
                        break;
                    case "RectangleShape":
                        s = new RectangleShape(pos, ParseFloat(dict, "w"), ParseFloat(dict, "h"));
                        break;
                    case "Circle":
                        s = new Circle(pos, ParseFloat(dict, "r"));
                        break;
                    case "Ellipse":
                        s = new Ellipse(pos, ParseFloat(dict, "rx"), ParseFloat(dict, "ry"));
                        break;
                    case "EquilateralTriangle":
                        s = new EquilateralTriangle(pos, ParseFloat(dict, "side"));
                        break;
                    case "RightTriangle":
                        s = new RightTriangle(pos, ParseFloat(dict, "w"), ParseFloat(dict, "h"));
                        break;
                    case "Cube":
                        s = new Cube(pos, ParseFloat(dict, "size"));
                        break;
                    case "Sphere3D":
                        s = new Sphere3D(pos, ParseFloat(dict, "r"));
                        break;
                    case "Cylinder3D":
                        s = new Cylinder3D(pos, ParseFloat(dict, "r"), ParseFloat(dict, "h"));
                        break;
                    default:
                        continue;
                }

                if (s != null)
                {
                    s.SetColor(color);
                    s.FillColor = fill;
                    s.IsFilled = filled;
                    s.StrokeWidth = stroke;
                    s.Resize(scale);
                    s.RotationDegrees = rot;
                    list.Add(s);
                }
            }

            Clear();
            foreach (var shape in list) Add(shape);
            ShapesChanged?.Invoke(this, EventArgs.Empty);
        }

        private static float ParseFloat(Dictionary<string, string> d, string key, float def = 0f)
        {
            if (d.TryGetValue(key, out var v) && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var f)) return f;
            return def;
        }

        private static Color ParseColor(Dictionary<string, string> d, string key, Color def)
        {
            if (d.TryGetValue(key, out var v) && int.TryParse(v, out var argb)) return Color.FromArgb(argb);
            return def;
        }

        public void Render(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (var s in shapes) s.Draw(g);
        }

        public void ExportToEmf(string path, Rectangle bounds, Graphics referenceGraphics)
        {
            IntPtr hdc = referenceGraphics.GetHdc();
            try
            {
                using (var mf = new Metafile(path, hdc))
                {
                    using (var mg = Graphics.FromImage(mf))
                    {
                        mg.SmoothingMode = SmoothingMode.AntiAlias;
                        Render(mg);
                    }
                }
            }
            finally
            {
                referenceGraphics.ReleaseHdc(hdc);
            }
        }
    }
}