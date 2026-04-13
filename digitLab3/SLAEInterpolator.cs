using System;
using System.Collections.Generic;
using System.Linq;

namespace InterpolationApp
{
    public class SLAEInterpolator : IPolynomialInterpolator
    {
        private readonly double[] coefficients;
        public string Name => "СЛАУ (Ньютон)";

        public SLAEInterpolator(IList<Point> points)
        {
            int n = points.Count;
            var matrix = new double[n, n + 1];
            for (int i = 0; i < n; i++)
            {
                double x = points[i].X;
                double rowPower = 1.0;
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = rowPower;
                    rowPower *= x;
                }
                matrix[i, n] = points[i].Y;
            }
            coefficients = SolveGauss(matrix);
        }

        private double[] SolveGauss(double[,] augmentedMatrix)
        {
            int n = augmentedMatrix.GetLength(0);
            var a = (double[,])augmentedMatrix.Clone();

            for (int k = 0; k < n; k++)
            {
                int maxRow = k;
                for (int i = k + 1; i < n; i++)
                    if (Math.Abs(a[i, k]) > Math.Abs(a[maxRow, k])) maxRow = i;

                for (int j = k; j <= n; j++)
                    (a[k, j], a[maxRow, j]) = (a[maxRow, j], a[k, j]);

                for (int i = k + 1; i < n; i++)
                {
                    double factor = a[i, k] / a[k, k];
                    for (int j = k; j <= n; j++)
                        a[i, j] -= factor * a[k, j];
                }
            }

            var x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++)
                    sum += a[i, j] * x[j];
                x[i] = (a[i, n] - sum) / a[i, i];
            }
            return x;
        }

        public double Compute(double x)
        {
            int last = coefficients.Length - 1;
            double result = coefficients[last];
            for (int i = coefficients.Length - 2; i >= 0; i--)
                result = result * x + coefficients[i];
            return result;
        }
    }
}