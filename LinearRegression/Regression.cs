using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

//all math formulas are taken from a course
namespace LinearRegression
{
    public class Regression
    {
        private double[] x;
        private double[] y;

        private double[] errors;
        private double weight = 0;
        private double bias = 0;
        private double learningRate = 0.00001;
        private int n;
        private double previousCost = double.MaxValue;

        private bool isFinished = false;
        private double angle = 0;

        public Regression(double[] x, double[] y, int n)
        {
            this.x = x;
            this.y = y;
            this.n = n;
            x = new double[n];
            y = new double[n];
            errors = new double[n];
        }

        public double CostFunction()
        {
            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += Math.Pow((y[i] - (weight * x[i] + bias)), 2);
            }
            return sum/n;
        }

        public void UpdateWeightAndBias()
        {
            double weightDerivative = 0;
            double biasDerivative = 0;
            Console.WriteLine("Weight: " + weight);
            Console.WriteLine("Bias: " + bias);
            for (int i = 0; i < n; i++)
            {
                errors[i] = y[i] - (weight * x[i] + bias);
                weightDerivative += x[i] * errors[i];
                biasDerivative += errors[i];
            }
            weightDerivative = -2 * weightDerivative / (double)n;
            biasDerivative = -2 * biasDerivative / (double)n;

            Console.WriteLine("Weight Derivative: " + weightDerivative);
            Console.WriteLine("Bias Derivative: " + biasDerivative);

            weight = weight - learningRate * weightDerivative;
            bias = bias - learningRate * biasDerivative;
            
            angle = Math.Atan(weight) * (180 / Math.PI);

            Console.WriteLine("Angle: " + angle);

            CompareErrors();
        }

        public void CompareErrors()
        {
            double cost = CostFunction();
            Console.WriteLine("Cost: " + cost+"\n");
            Console.WriteLine("-----------------------------------------");

            double improvement = previousCost - cost;

            
            if (Math.Abs(improvement) < 1e-4)
            {
                isFinished = true;
                return;
            }

            
            if (cost > previousCost)
            {
                isFinished = true;
                return;
            }

            previousCost = cost;
        }

        public bool GetIsFinished()
        {
            return isFinished;
        }

        public double GetWeight()
        {
            return weight;
        }   

        public double GetBias()
            {
                return bias;
        }

        public void SetLearningRate(double learningRate)
        {
            this.learningRate = learningRate;
        }
    }
}
