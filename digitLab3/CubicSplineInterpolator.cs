using System;
using System.Collections.Generic;
using System.Linq;

namespace InterpolationApp
{
    public class CubicSplineInterpolator : IPolynomialInterpolator
    {
        private readonly double[] x;
        private readonly double[] a, b, c, d;
        private readonly int n;

        public string Name => "Кубический сплайн";

        public CubicSplineInterpolator(IList<Point> points)
        {
            if (points == null || points.Count < 2)
                throw new ArgumentException("Требуется минимум 2 точки.");

            n = points.Count;
            var sorted = points.OrderBy(p => p.X).ToArray();
            x = new double[n];
            a = new double[n];
            for (int i = 0; i < n; i++)
            {
                x[i] = sorted[i].X;
                a[i] = sorted[i].Y;
            }

            b = new double[n];
            c = new double[n + 1]; // c[n] не используется, но для удобства прогонки
            d = new double[n];

            // Шаг 1: решение СЛАУ для c[i] (коэффициенты при (x-x_i)^2/2)
            double[] h = new double[n - 1];
            double[] alpha = new double[n - 1];
            for (int i = 0; i < n - 1; i++)
            {
                h[i] = x[i + 1] - x[i];
                if (h[i] <= 0) throw new ArgumentException("Узлы должны быть строго возрастающими.");
            }

            for (int i = 1; i < n - 1; i++)
            {
                alpha[i] = 3.0 / h[i] * (a[i + 1] - a[i]) - 3.0 / h[i - 1] * (a[i] - a[i - 1]);
            }

            // Прогонка для трёхдиагональной системы
            double[] l = new double[n];
            double[] mu = new double[n];
            double[] z = new double[n];

            l[0] = 1.0;
            mu[0] = 0.0;
            z[0] = 0.0;

            for (int i = 1; i < n - 1; i++)
            {
                l[i] = 2.0 * (x[i + 1] - x[i - 1]) - h[i - 1] * mu[i - 1];
                mu[i] = h[i] / l[i];
                z[i] = (alpha[i] - h[i - 1] * z[i - 1]) / l[i];
            }

            l[n - 1] = 1.0;
            z[n - 1] = 0.0;
            c[n - 1] = 0.0;

            // Обратный ход
            for (int j = n - 2; j >= 0; j--)
            {
                c[j] = z[j] - mu[j] * c[j + 1];
                b[j] = (a[j + 1] - a[j]) / h[j] - h[j] * (c[j + 1] + 2.0 * c[j]) / 3.0;
                d[j] = (c[j + 1] - c[j]) / (3.0 * h[j]);
            }

            // Коэффициенты b, c, d для последнего сегмента (не используются при вычислении, но для полноты)
            // Для последнего сегмента b[n-1] не определено, но и не нужно
        }

        public double Compute(double xVal)
        {
            // Поиск интервала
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