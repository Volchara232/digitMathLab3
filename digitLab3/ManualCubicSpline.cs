using System;
using System.Collections.Generic;

namespace InterpolationApp
{
    public class ManualCubicSpline : IPolynomialInterpolator
    {
        private readonly double[] x; // узлы
        private readonly double[] a, b, c, d; // коэффициенты сегментов
        private readonly int n;

        public string Name => "Ручной сплайн";

        public ManualCubicSpline(double[] nodes, double[] aCoeffs, double[] bCoeffs,
                                 double[] cCoeffs, double[] dCoeffs)
        {
            if (nodes.Length != aCoeffs.Length + 1)
                throw new ArgumentException("Неверное количество коэффициентов");
            x = nodes;
            n = nodes.Length;
            a = aCoeffs;
            b = bCoeffs;
            c = cCoeffs;
            d = dCoeffs;
        }

        public double Compute(double xVal)
        {
            int i = 0;
            if (xVal <= x[0]) i = 0;
            else if (xVal >= x[n - 1]) i = n - 2;
            else
            {
                while (i < n - 1 && x[i + 1] < xVal) i++;
            }
            double dx = xVal - x[i];
            return a[i] + b[i] * dx + c[i] * dx * dx + d[i] * dx * dx * dx;
        }
    }
}