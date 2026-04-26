namespace PR3
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel canvasPanel;
        private System.Windows.Forms.Button btnAddRect;
        private System.Windows.Forms.Button btnAddTriangle;
        private System.Windows.Forms.Button btnAddCircle;
        private System.Windows.Forms.Button btnAdd3D;
        private System.Windows.Forms.ComboBox cbQuadrilateral;
        private System.Windows.Forms.ComboBox cbTriangle;
        private System.Windows.Forms.ComboBox cbSecondOrder;
        private System.Windows.Forms.ComboBox cb3D;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnScaleUp;
        private System.Windows.Forms.Button btnScaleDown;
        private System.Windows.Forms.Button btnRotateLeft;
        private System.Windows.Forms.Button btnRotateRight;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.canvasPanel = new System.Windows.Forms.Panel();
            this.btnAddRect = new System.Windows.Forms.Button();
            this.btnAddTriangle = new System.Windows.Forms.Button();
            this.btnAddCircle = new System.Windows.Forms.Button();
            this.btnAdd3D = new System.Windows.Forms.Button();
            this.cbQuadrilateral = new System.Windows.Forms.ComboBox();
            this.cbTriangle = new System.Windows.Forms.ComboBox();
            this.cbSecondOrder = new System.Windows.Forms.ComboBox();
            this.cb3D = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnScaleUp = new System.Windows.Forms.Button();
            this.btnScaleDown = new System.Windows.Forms.Button();
            this.btnRotateLeft = new System.Windows.Forms.Button();
            this.btnRotateRight = new System.Windows.Forms.Button();
            this.btnColor = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            // 
            // canvasPanel
            // 
            this.canvasPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.canvasPanel.BackColor = System.Drawing.Color.White;
            this.canvasPanel.Location = new System.Drawing.Point(12, 80);
            this.canvasPanel.Name = "canvasPanel";
            this.canvasPanel.Size = new System.Drawing.Size(760, 370);
            this.canvasPanel.TabIndex = 0;
            // 
            // btnAddRect
            // 
            this.btnAddRect.Location = new System.Drawing.Point(12, 12);
            this.btnAddRect.Name = "btnAddRect";
            this.btnAddRect.Size = new System.Drawing.Size(60, 30);
            this.btnAddRect.TabIndex = 1;
            this.btnAddRect.Text = "Quadril";
            this.btnAddRect.UseVisualStyleBackColor = true;
            // 
            // cbQuadrilateral
            // 
            this.cbQuadrilateral.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbQuadrilateral.FormattingEnabled = true;
            this.cbQuadrilateral.Items.AddRange(new object[] {
            "Rectangle",
            "Square",
            "Parallelogram",
            "Trapezoid",
            "Rhombus",
            "General"});
            this.cbQuadrilateral.Location = new System.Drawing.Point(78, 17);
            this.cbQuadrilateral.Name = "cbQuadrilateral";
            this.cbQuadrilateral.Size = new System.Drawing.Size(140, 21);
            this.cbQuadrilateral.TabIndex = 11;
            this.cbQuadrilateral.SelectedIndex = 0;
            // 
            // btnAddTriangle
            // 
            this.btnAddTriangle.Location = new System.Drawing.Point(230, 12);
            this.btnAddTriangle.Name = "btnAddTriangle";
            this.btnAddTriangle.Size = new System.Drawing.Size(60, 30);
            this.btnAddTriangle.TabIndex = 2;
            this.btnAddTriangle.Text = "Triangle";
            this.btnAddTriangle.UseVisualStyleBackColor = true;
            // 
            // cbTriangle
            // 
            this.cbTriangle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTriangle.FormattingEnabled = true;
            this.cbTriangle.Items.AddRange(new object[] {
            "Equilateral",
            "Right",
            "Scalene"});
            this.cbTriangle.Location = new System.Drawing.Point(296, 17);
            this.cbTriangle.Name = "cbTriangle";
            this.cbTriangle.Size = new System.Drawing.Size(120, 21);
            this.cbTriangle.TabIndex = 12;
            this.cbTriangle.SelectedIndex = 0;
            // 
            // btnAddCircle
            // 
            this.btnAddCircle.Location = new System.Drawing.Point(430, 12);
            this.btnAddCircle.Name = "btnAddCircle";
            this.btnAddCircle.Size = new System.Drawing.Size(60, 30);
            this.btnAddCircle.TabIndex = 3;
            this.btnAddCircle.Text = "2ndOrder";
            this.btnAddCircle.UseVisualStyleBackColor = true;
            // 
            // cbSecondOrder
            // 
            this.cbSecondOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSecondOrder.FormattingEnabled = true;
            this.cbSecondOrder.Items.AddRange(new object[] {
            "Circle",
            "Ellipse"});
            this.cbSecondOrder.Location = new System.Drawing.Point(496, 17);
            this.cbSecondOrder.Name = "cbSecondOrder";
            this.cbSecondOrder.Size = new System.Drawing.Size(100, 21);
            this.cbSecondOrder.TabIndex = 13;
            this.cbSecondOrder.SelectedIndex = 0;
            // 
            // btnAdd3D
            // 
            this.btnAdd3D.Location = new System.Drawing.Point(610, 12);
            this.btnAdd3D.Name = "btnAdd3D";
            this.btnAdd3D.Size = new System.Drawing.Size(40, 30);
            this.btnAdd3D.TabIndex = 4;
            this.btnAdd3D.Text = "3D";
            this.btnAdd3D.UseVisualStyleBackColor = true;
            // 
            // cb3D
            // 
            this.cb3D.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb3D.FormattingEnabled = true;
            this.cb3D.Items.AddRange(new object[] {
            "Cube",
            "Sphere",
            "Cylinder"});
            this.cb3D.Location = new System.Drawing.Point(656, 17);
            this.cb3D.Name = "cb3D";
            this.cb3D.Size = new System.Drawing.Size(116, 21);
            this.cb3D.TabIndex = 14;
            this.cb3D.SelectedIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 44);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(60, 30);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(78, 44);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(60, 30);
            this.btnOpen.TabIndex = 6;
            this.btnOpen.Text = "Open";
            this.btnOpen.UseVisualStyleBackColor = true;
            // 
            // btnScaleUp
            // 
            this.btnScaleUp.Location = new System.Drawing.Point(152, 44);
            this.btnScaleUp.Name = "btnScaleUp";
            this.btnScaleUp.Size = new System.Drawing.Size(30, 30);
            this.btnScaleUp.TabIndex = 7;
            this.btnScaleUp.Text = "+";
            this.btnScaleUp.UseVisualStyleBackColor = true;
            // 
            // btnScaleDown
            // 
            this.btnScaleDown.Location = new System.Drawing.Point(188, 44);
            this.btnScaleDown.Name = "btnScaleDown";
            this.btnScaleDown.Size = new System.Drawing.Size(30, 30);
            this.btnScaleDown.TabIndex = 8;
            this.btnScaleDown.Text = "-";
            this.btnScaleDown.UseVisualStyleBackColor = true;
            // 
            // btnRotateLeft
            // 
            this.btnRotateLeft.Location = new System.Drawing.Point(224, 44);
            this.btnRotateLeft.Name = "btnRotateLeft";
            this.btnRotateLeft.Size = new System.Drawing.Size(30, 30);
            this.btnRotateLeft.TabIndex = 9;
            this.btnRotateLeft.Text = "<";
            this.btnRotateLeft.UseVisualStyleBackColor = true;
            // 
            // btnRotateRight
            // 
            this.btnRotateRight.Location = new System.Drawing.Point(260, 44);
            this.btnRotateRight.Name = "btnRotateRight";
            this.btnRotateRight.Size = new System.Drawing.Size(30, 30);
            this.btnRotateRight.TabIndex = 10;
            this.btnRotateRight.Text = ">";
            this.btnRotateRight.UseVisualStyleBackColor = true;
            // 
            // btnColor
            // 
            this.btnColor.Location = new System.Drawing.Point(296, 44);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(60, 30);
            this.btnColor.TabIndex = 15;
            this.btnColor.Text = "Color";
            this.btnColor.UseVisualStyleBackColor = true;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Shapes (text)|*.txt|Enhanced Metafile|*.emf|All files|*.*";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.cb3D);
            this.Controls.Add(this.btnAdd3D);
            this.Controls.Add(this.cbSecondOrder);
            this.Controls.Add(this.cbTriangle);
            this.Controls.Add(this.cbQuadrilateral);
            this.Controls.Add(this.btnAddCircle);
            this.Controls.Add(this.btnAddTriangle);
            this.Controls.Add(this.btnAddRect);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.btnScaleUp);
            this.Controls.Add(this.btnScaleDown);
            this.Controls.Add(this.btnRotateLeft);
            this.Controls.Add(this.btnRotateRight);
            this.Controls.Add(this.btnColor);
            this.Controls.Add(this.canvasPanel);
            this.Name = "Form1";
            this.Text = "Figures";
        }

        #endregion
    }
}

