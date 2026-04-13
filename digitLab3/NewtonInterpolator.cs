using System.Collections.Generic;

namespace InterpolationApp
{
    public class NewtonInterpolator : IPolynomialInterpolator
    {
        private readonly double[] dividedDifferences;
        private readonly double[] xValues;
        public string Name => "Ньютон";

        public NewtonInterpolator(IList<Point> points)
        {
            int n = points.Count;
            xValues = new double[n];
            for (int i = 0; i < n; i++) xValues[i] = points[i].X;

            dividedDifferences = new double[n];
            var temp = new double[n, n];
            for (int i = 0; i < n; i++) temp[i, 0] = points[i].Y;

            for (int j = 1; j < n; j++)
                for (int i = 0; i < n - j; i++)
                    temp[i, j] = (temp[i + 1, j - 1] - temp[i, j - 1]) / (xValues[i + j] - xValues[i]);

            for (int i = 0; i < n; i++)
                dividedDifferences[i] = temp[0, i];
        }

        public double Compute(double x)
        {
            double result = dividedDifferences[0];
            double term = 1.0;
            for (int i = 1; i < dividedDifferences.Length; i++)
            {
                term *= (x - xValues[i - 1]);
                result += dividedDifferences[i] * term;
            }
            return result;
        }
    }
}