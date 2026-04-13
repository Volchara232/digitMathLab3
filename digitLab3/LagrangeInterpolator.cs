using System.Collections.Generic;

namespace InterpolationApp
{
    public class LagrangeInterpolator : IPolynomialInterpolator
    {
        private readonly IList<Point> points;
        public string Name => "Лагранж";

        public LagrangeInterpolator(IList<Point> points) => this.points = points;

        public double Compute(double x)
        {
            double result = 0.0;
            int n = points.Count;
            for (int i = 0; i < n; i++)
            {
                double term = points[i].Y;
                for (int j = 0; j < n; j++)
                {
                    if (j != i)
                        term *= (x - points[j].X) / (points[i].X - points[j].X);
                }
                result += term;
            }
            return result;
        }
    }
}