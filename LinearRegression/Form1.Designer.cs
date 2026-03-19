namespace LinearRegression
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pbLine = new PictureBox();
            btnRotate = new Button();
            timer = new System.Windows.Forms.Timer(components);
            pnlAxis = new Panel();
            ((System.ComponentModel.ISupportInitialize)pbLine).BeginInit();
            pnlAxis.SuspendLayout();
            SuspendLayout();
            // 
            // pbLine
            // 
            pbLine.Anchor = AnchorStyles.None;
            pbLine.BackColor = Color.Transparent;
            pbLine.BackgroundImageLayout = ImageLayout.None;
            pbLine.Image = Properties.Resources.line2;
            pbLine.Location = new Point(0, 418);
            pbLine.Name = "pbLine";
            pbLine.Size = new Size(500, 5);
            pbLine.SizeMode = PictureBoxSizeMode.AutoSize;
            pbLine.TabIndex = 0;
            pbLine.TabStop = false;
            // 
            // btnRotate
            // 
            btnRotate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRotate.Location = new Point(703, 355);
            btnRotate.Name = "btnRotate";
            btnRotate.Size = new Size(85, 47);
            btnRotate.TabIndex = 1;
            btnRotate.Text = "Rotate";
            btnRotate.UseVisualStyleBackColor = true;
            btnRotate.Click += btnRotate_Click;
            // 
            // timer
            // 
            timer.Tick += timer_Tick;
            // 
            // pnlAxis
            // 
            pnlAxis.Anchor = AnchorStyles.None;
            pnlAxis.BackgroundImage = Properties.Resources.axiss;
            pnlAxis.BackgroundImageLayout = ImageLayout.Stretch;
            pnlAxis.Controls.Add(pbLine);
            pnlAxis.Location = new Point(126, 12);
            pnlAxis.Name = "pnlAxis";
            pnlAxis.Size = new Size(550, 426);
            pnlAxis.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlAxis);
            Controls.Add(btnRotate);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Linear Regression";
            ((System.ComponentModel.ISupportInitialize)pbLine).EndInit();
            pnlAxis.ResumeLayout(false);
            pnlAxis.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbLine;
        private Button btnRotate;
        private System.Windows.Forms.Timer timer;
        private Panel pnlAxis;
    }
}
