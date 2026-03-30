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
            btnRotate = new Button();
            timer = new System.Windows.Forms.Timer(components);
            pnlAxis = new Panel();
            lblStatus = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            txtboxInput = new TextBox();
            lblInput = new Label();
            lblN = new Label();
            SuspendLayout();
            // 
            // btnRotate
            // 
            btnRotate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRotate.Location = new Point(785, 558);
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
            pnlAxis.BackColor = Color.Transparent;
            pnlAxis.BackgroundImageLayout = ImageLayout.Stretch;
            pnlAxis.BorderStyle = BorderStyle.FixedSingle;
            pnlAxis.Location = new Point(12, 12);
            pnlAxis.Name = "pnlAxis";
            pnlAxis.Padding = new Padding(20);
            pnlAxis.Size = new Size(754, 629);
            pnlAxis.TabIndex = 2;
            pnlAxis.Paint += pnlAxis_Paint;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Location = new Point(764, 22);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(106, 79);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Regression: Not Started";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtboxInput
            // 
            txtboxInput.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtboxInput.Location = new Point(778, 439);
            txtboxInput.Name = "txtboxInput";
            txtboxInput.Size = new Size(92, 27);
            txtboxInput.TabIndex = 4;
            txtboxInput.TextAlign = HorizontalAlignment.Center;
            txtboxInput.KeyDown += txtboxInput_KeyDown;
            // 
            // lblInput
            // 
            lblInput.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblInput.AutoSize = true;
            lblInput.Location = new Point(797, 416);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(58, 20);
            lblInput.TabIndex = 5;
            lblInput.Text = "Input n:";
            // 
            // lblN
            // 
            lblN.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblN.Location = new Point(778, 479);
            lblN.Name = "lblN";
            lblN.Size = new Size(92, 63);
            lblN.TabIndex = 6;
            lblN.Text = "Current n: 10";
            lblN.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 653);
            Controls.Add(lblN);
            Controls.Add(lblInput);
            Controls.Add(txtboxInput);
            Controls.Add(lblStatus);
            Controls.Add(pnlAxis);
            Controls.Add(btnRotate);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Linear Regression";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnRotate;
        private System.Windows.Forms.Timer timer;
        private Panel pnlAxis;
        private Label lblStatus;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TextBox txtboxInput;
        private Label lblInput;
        private Label lblN;
    }
}
