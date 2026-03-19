namespace LinearRegression
{
    public partial class Form1 : Form
    {
        private bool btnRotateIsClicked = false;
        private float angle = 0;
        private Image originalImage; //stores the original image to rotate angle based on the origin
        
        private float[] x = new float[100];
        private float[] y = new float[100];
        private float weight = 0;
        private float bias = 0;
        private float learningRate = 0.1f;
        public Form1()
        {
            InitializeComponent();
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            if (pbLine.Image != null)
                originalImage = new Bitmap(pbLine.Image);
            for(int i = 0; i < 3; i++)
            {
                x[i] = i + 1;
                y[i] = i + 2;
            }
        }

        private void RotateLine(float angle)
        {
            if (originalImage == null) return;
            int canvasWidth = pnlAxis.Width;
            int canvasHeight = pnlAxis.Height;

            if (angle <= -50)
            {
                canvasHeight = (int)(pnlAxis.Height * 0.95);
            }
            else canvasWidth = pnlAxis.Width;
                //creates a new bitmap with the same size as the panel to hold the rotated image
                Bitmap rotatedImage = new Bitmap(canvasWidth, canvasHeight);
            rotatedImage.SetResolution(originalImage.HorizontalResolution, originalImage.VerticalResolution);

            using (Graphics gfx = Graphics.FromImage(rotatedImage))
            {
                gfx.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                gfx.TranslateTransform(0, canvasHeight-5); //translates the origin to the bottom left corner of the panel
                gfx.RotateTransform(angle); //rotates the line by the specified angle
                gfx.DrawImage(originalImage, new Point(0, 0));
            }

            pbLine.Image.Dispose();
            pbLine.Image = rotatedImage;
            pbLine.Left = 0;
            pbLine.Top = pnlAxis.Height-pbLine.Height;

            //sets the width and height of the line to match the panel
            pbLine.Width = pnlAxis.Width; 
            pbLine.Height = pnlAxis.Height;
        }

        private void btnRotate_Click(object sender, EventArgs e)
        {
            //timer starts when button is clicked and stops when it is clicked again
            if (btnRotateIsClicked == false)
            {
                timer.Start();
                btnRotateIsClicked = true;
            }
            else
            {
                timer.Stop();
                btnRotateIsClicked = false;
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            //every time the timer ticks, the line rotates by 10 degrees counterclockwise
            //if it reached y axis, it will reset to 10 degrees and continue rotating
            if (angle <= -90)
                angle = 10;
            angle -= 10;
            RotateLine(angle);

        }
    }
}
