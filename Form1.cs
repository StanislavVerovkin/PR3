using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Imaging;
using GeometryShapes;

namespace PR3
{
    public partial class Form1 : Form
    {
        private ShapeManager manager = new ShapeManager();
        private bool dragging = false;
        private Point lastMouse;

        public Form1()
        {
            InitializeComponent();

            // wire events
            canvasPanel.Paint += CanvasPanel_Paint;
            canvasPanel.MouseDown += CanvasPanel_MouseDown;
            canvasPanel.MouseMove += CanvasPanel_MouseMove;
            canvasPanel.MouseUp += CanvasPanel_MouseUp;

            btnAddRect.Click += BtnAddRect_Click;
            btnAddTriangle.Click += BtnAddTriangle_Click;
            btnAddCircle.Click += BtnAddCircle_Click;
            btnAdd3D.Click += BtnAdd3D_Click;
            btnSave.Click += BtnSave_Click;
            btnOpen.Click += BtnOpen_Click;
            btnScaleUp.Click += BtnScaleUp_Click;
            btnScaleDown.Click += BtnScaleDown_Click;
            btnRotateLeft.Click += BtnRotateLeft_Click;
            btnRotateRight.Click += BtnRotateRight_Click;
            btnColor.Click += BtnColor_Click;

            manager.ShapesChanged += (s, e) => canvasPanel.Invalidate();
            manager.SelectedChanged += (s, e) => canvasPanel.Invalidate();

            this.DoubleBuffered = true;
        }

        private void CanvasPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            // default minimal rendering (outline only)
            foreach (var s in manager.Shapes)
            {
                try
                {
                    s.Draw(e.Graphics);
                }
                catch
                {
                }
            }

            if (manager.Selected != null)
            {
                var sel = manager.Selected;
                using (var pen = new Pen(Color.Red, 2))
                {
                    e.Graphics.DrawRectangle(pen, sel.Position.X - 5, sel.Position.Y - 5, 10, 10);
                }
            }
        }

        private void CanvasPanel_MouseDown(object sender, MouseEventArgs e)
        {
            lastMouse = e.Location;
            if (e.Button == MouseButtons.Left)
            {
                manager.SelectAt(e.Location);
                dragging = manager.Selected != null;
            }
            else if (e.Button == MouseButtons.Right)
            {
                manager.Select(null);
            }
        }

        private void CanvasPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging && manager.Selected != null && e.Button == MouseButtons.Left)
            {
                var dx = e.X - lastMouse.X;
                var dy = e.Y - lastMouse.Y;
                manager.MoveSelected(dx, dy);
                lastMouse = e.Location;
            }
        }

        private void CanvasPanel_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }

        private void BtnAddRect_Click(object sender, EventArgs e)
        {
            var type = cbQuadrilateral.SelectedItem as string;
            Shape s = null;
            switch (type)
            {
                case "Rectangle": s = new RectangleShape(new PointF(60, 100), 140, 90); break;
                case "Square": s = new Square(new PointF(60, 100), 80); break;
                case "Parallelogram": s = new Parallelogram(new PointF(60, 100), 140, 80, 30); break;
                case "Trapezoid": s = new Trapezoid(new PointF(60, 100), 80, 140, 70); break;
                case "Rhombus": s = new Rhombus(new PointF(60, 100), 100, 60); break;
                case "General": s = new GeneralQuadrilateral(new PointF(60, 100), new PointF(20, 80), new PointF(140, 80), new PointF(160, 140), new PointF(40, 160)); break;
            }
            if (s != null) { s.FillColor = Color.LightGray; s.IsFilled = true; manager.Add(s); }
        }

        private void BtnAddTriangle_Click(object sender, EventArgs e)
        {
            var type = cbTriangle.SelectedItem as string;
            Shape s = null;
            switch (type)
            {
                case "Equilateral": s = new EquilateralTriangle(new PointF(200, 120), 80); break;
                case "Right": s = new RightTriangle(new PointF(200, 120), 120, 80); break;
                case "Scalene": s = new ScaleneTriangle(new PointF(200, 120), new PointF(180, 80), new PointF(240, 90), new PointF(220, 160)); break;
            }
            if (s != null) { s.FillColor = Color.LightGray; s.IsFilled = true; manager.Add(s); }
        }

        private void BtnAddCircle_Click(object sender, EventArgs e)
        {
            var type = cbSecondOrder.SelectedItem as string;
            Shape s = null;
            switch (type)
            {
                case "Circle": s = new Circle(new PointF(340, 120), 40); break;
                case "Ellipse": s = new Ellipse(new PointF(340, 120), 70, 40); break;
            }
            if (s != null) { s.FillColor = Color.LightGray; s.IsFilled = true; manager.Add(s); }
        }

        private void BtnAdd3D_Click(object sender, EventArgs e)
        {
            var type = cb3D.SelectedItem as string;
            Shape s = null;
            switch (type)
            {
                case "Cube": s = new Cube(new PointF(440, 220), 80); break;
                case "Sphere": s = new Sphere3D(new PointF(440, 220), 40); break;
                case "Cylinder": s = new Cylinder3D(new PointF(440, 220), 30, 80); break;
            }
            if (s != null) { manager.Add(s); }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (var sd = new SaveFileDialog())
            {
                sd.Filter = "Shapes (text)|*.txt|Enhanced Metafile|*.emf";
                sd.FilterIndex = 1;
                sd.AddExtension = false;
                sd.OverwritePrompt = true;
                sd.FileName = "shapes.txt";
                if (sd.ShowDialog() != DialogResult.OK) return;
                var filename = sd.FileName;
                var ext = Path.GetExtension(filename);
                if (string.IsNullOrEmpty(ext))
                {
                    if (sd.FilterIndex == 2) filename += ".emf"; else filename += ".txt";
                }
                else
                {
                    ext = ext.ToLowerInvariant();
                }

                if (Path.GetExtension(filename).ToLowerInvariant() == ".emf")
                {
                    using (var g = canvasPanel.CreateGraphics())
                    {
                        manager.ExportToEmf(filename, canvasPanel.ClientRectangle, g);
                    }
                }
                else
                {
                    manager.SaveToFile(filename);
                }
            }
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
            var path = openFileDialog1.FileName;
            var ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".emf")
            {
                var mf = new System.Drawing.Imaging.Metafile(path);
                canvasPanel.Tag = mf;
                canvasPanel.Invalidate();
                canvasPanel.Paint -= CanvasPanel_Paint;
                canvasPanel.Paint += CanvasPanel_Paint_Emf;
            }
            else
            {
                canvasPanel.Paint -= CanvasPanel_Paint_Emf;
                canvasPanel.Paint += CanvasPanel_Paint;
                manager.LoadFromFile(path);
            }
        }

        private void CanvasPanel_Paint_Emf(object sender, PaintEventArgs pe)
        {
            pe.Graphics.Clear(Color.White);
            var stored = canvasPanel.Tag as System.Drawing.Imaging.Metafile;
            if (stored != null) pe.Graphics.DrawImage(stored, canvasPanel.ClientRectangle);
        }

        private void BtnScaleUp_Click(object sender, EventArgs e)
        {
            manager.ResizeSelected(1.1f);
        }

        private void BtnScaleDown_Click(object sender, EventArgs e)
        {
            manager.ResizeSelected(1f / 1.1f);
        }

        private void BtnRotateLeft_Click(object sender, EventArgs e)
        {
            manager.RotateSelected(-10f);
        }

        private void BtnRotateRight_Click(object sender, EventArgs e)
        {
            manager.RotateSelected(10f);
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            if (manager.Selected == null) return;
            using (var cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    manager.SetSelectedFill(cd.Color, true);
                }
            }
        }

        private void InitAllShapes()
        {
            manager.Add(new RectangleShape(new PointF(50,50), 120, 80) { Color = Color.DarkBlue, FillColor = Color.LightBlue, IsFilled = true });
            manager.Add(new Square(new PointF(200,50), 60) { Color = Color.Green, FillColor = Color.LightGreen, IsFilled = true });
            manager.Add(new Parallelogram(new PointF(320,60), 120, 60, 30) { Color = Color.Brown });
            manager.Add(new Trapezoid(new PointF(460,60), 60, 140, 70) { Color = Color.Purple });
            manager.Add(new Rhombus(new PointF(600,60), 80, 120) { Color = Color.Orange });
            manager.Add(new GeneralQuadrilateral(new PointF(100,180), new PointF(20,160), new PointF(140,150), new PointF(160,220), new PointF(40,230)) { Color = Color.Gray });
            manager.Add(new Circle(new PointF(260,180), 40) { Color = Color.Red, FillColor = Color.Pink, IsFilled = true });
            manager.Add(new Ellipse(new PointF(360,180), 70, 40) { Color = Color.Navy, FillColor = Color.LightSteelBlue, IsFilled = true });
            manager.Add(new EquilateralTriangle(new PointF(480,180), 80) { Color = Color.Maroon });
            manager.Add(new RightTriangle(new PointF(580,180), 100, 60) { Color = Color.Teal });
            manager.Add(new ScaleneTriangle(new PointF(700,180), new PointF(660,140), new PointF(740,150), new PointF(720,210)) { Color = Color.DarkCyan });
            manager.Add(new Cube(new PointF(140,340), 80) { Color = Color.SlateGray });
            manager.Add(new Sphere3D(new PointF(300,340), 40) { Color = Color.Navy });
            manager.Add(new Cylinder3D(new PointF(420,340), 30, 80) { Color = Color.DarkOliveGreen });
            canvasPanel.Invalidate();
        }
    }
}
