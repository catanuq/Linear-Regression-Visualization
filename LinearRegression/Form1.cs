
using System.Configuration;

namespace LinearRegression

{
    public partial class Form1 : Form
    {
        private bool btnRotateIsClicked = false;

        private Regression regression;
        private double[] x;
        private double[] y;

        private Random rand = new Random();
        private double minX, maxX, minY, maxY;
        private int n = 10;

        public Form1()
        {
            InitializeComponent();
            lblStatus.SendToBack();
            pnlAxis.Paint += pnlAxis_Paint;
            RefreshPanel();

            //double buffering for smoother visualization
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic, null, pnlAxis, new object[] { true });
        }

        private void RefreshPanel()
        {   
            if (timer != null)
            {
                timer.Stop();
                timer.Tick -= timer_Tick;
            }

            btnRotateIsClicked = false;
            lblStatus.Text = "Regression: Not started";
        

            x = new double[n];
            y = new double[n];
            DrawValues();
            regression = new Regression(x, y, n);

            if (n > 500)
            {
                regression.SetLearningRate(0.000001);
            }

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1;
            timer.Tick += timer_Tick;

            pnlAxis.Invalidate();
        }
        private void DrawValues()
        {
            for (int i = 0; i < n; i++)
            {
                x[i] = i;
                double noise = (rand.NextDouble() - 0.5) * n;
                y[i] = 2 * x[i] + 1 + noise;

                Console.WriteLine("x[" + i + "]: " + x[i]);

                Console.WriteLine("y[" + i + "]: " + y[i]);
            }

            minX = x.Take(n).Min();
            minY = y.Take(n).Min();
            maxX = x.Take(n).Max();
            maxY = y.Take(n).Max();
        }

        private void btnRotate_Click(object sender, EventArgs e)
        {
            //timer starts when button is clicked and stops when it is clicked again
            if (btnRotateIsClicked == false)
            {
                lblStatus.Text = "Regression: Started";
                btnRotateIsClicked = true;
                timer.Start();
            }
            else
            {
                if (regression.GetIsFinished())
                    lblStatus.Text = "Regression: Finished";
                else lblStatus.Text = "Regression: Stopped";
                timer.Stop();
                btnRotateIsClicked = false;
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (regression.GetIsFinished())
            {
                timer.Stop();
                lblStatus.Text = "Regression: Finished";
                return;
            }

            regression.UpdateWeightAndBias();
            pnlAxis.Invalidate();
        }

        private void pnlAxis_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            int width = pnlAxis.Width - 80;
            int height = pnlAxis.Height - 80;
            int padding = 40;

            double rangeX = maxX - minX;
            double rangeY = maxY - minY;

            if (rangeX == 0) rangeX = 1;
            if (rangeY == 0) rangeY = 1;

            // for the points
            for (int i = 0; i < n; i++)
            {
                int px = padding + (int)((x[i] - minX) / rangeX * width);
                int py = height + padding - (int)((y[i] - minY) / rangeY * height);

                g.FillEllipse(Brushes.Red, px - 3, py - 3, 10, 10);
            }

            //for the line : made using 2 points
            double w = regression.GetWeight();
            double b = regression.GetBias();

            double y1 = w * minX + b;
            double y2 = w * maxX + b;

            int px1 = padding;
            int py1 = height + padding - (int)((y1 - minY) / rangeY * height);

            int px2 = padding + width;
            int py2 = height + padding - (int)((y2 - minY) / rangeY * height);

            g.DrawLine(new Pen(Color.Blue, 3), px1, py1, px2, py2);
        }


        private void txtboxInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int nr;
                if (int.TryParse(txtboxInput.Text, out nr))
                {
                    n = nr;
                    lblN.Text = "Current n: " + n;
                    txtboxInput.Clear();
                 
                    RefreshPanel();
                }
                else
                {
                    lblN.Text = "Couldn't obtain n. Try again.";
                    txtboxInput.Clear();
                }
            }
            else return;
        }
    }
}
