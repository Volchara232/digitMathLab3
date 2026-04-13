using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace InterpolationApp
{
    public class PlotRenderer
    {
        private readonly Canvas canvas;
        private double xMin = -3.0, xMax = 5.0;
        private double yMin = -5.0, yMax = 20.0;
        private const double MarginLeft = 50, MarginRight = 30, MarginTop = 20, MarginBottom = 30;

        public PlotRenderer(Canvas canvas) => this.canvas = canvas;

        public void SetBounds(double xmin, double xmax, double ymin, double ymax)
        {
            xMin = xmin; xMax = xmax; yMin = ymin; yMax = ymax;
        }

        private System.Windows.Point ToScreen(double x, double y, double width, double height)
        {
            double plotW = width - MarginLeft - MarginRight;
            double plotH = height - MarginTop - MarginBottom;
            double screenX = MarginLeft + (x - xMin) / (xMax - xMin) * plotW;
            double screenY = MarginTop + (yMax - y) / (yMax - yMin) * plotH;
            return new System.Windows.Point(screenX, screenY);
        }

        public void Clear() => canvas.Children.Clear();

        public void DrawGridAndLabels()
        {
            double w = canvas.ActualWidth, h = canvas.ActualHeight;
            if (w <= 0 || h <= 0) return;

            double stepX = 1.0, stepY = 5.0;
            Brush gridBrush = Brushes.LightGray;

            for (double x = Math.Ceiling(xMin / stepX) * stepX; x <= xMax; x += stepX)
            {
                var top = ToScreen(x, yMax, w, h);
                var bottom = ToScreen(x, yMin, w, h);
                canvas.Children.Add(new Line { X1 = top.X, Y1 = top.Y, X2 = bottom.X, Y2 = bottom.Y, Stroke = gridBrush, StrokeThickness = 0.5 });

                string label = (Math.Abs(x) < 0.01 ? 0 : x).ToString("0.##");
                var pos = ToScreen(x, yMin, w, h);
                var tb = new TextBlock { Text = label, FontSize = 10, Foreground = Brushes.Black };
                tb.RenderTransform = new TranslateTransform(pos.X - 10, pos.Y + 2);
                canvas.Children.Add(tb);
            }

            for (double y = Math.Ceiling(yMin / stepY) * stepY; y <= yMax; y += stepY)
            {
                var left = ToScreen(xMin, y, w, h);
                var right = ToScreen(xMax, y, w, h);
                canvas.Children.Add(new Line { X1 = left.X, Y1 = left.Y, X2 = right.X, Y2 = right.Y, Stroke = gridBrush, StrokeThickness = 0.5 });

                string label = y.ToString("0.##");
                var pos = ToScreen(xMin, y, w, h);
                var tb = new TextBlock { Text = label, FontSize = 10, Foreground = Brushes.Black };
                tb.RenderTransform = new TranslateTransform(pos.X - 25, pos.Y - 7);
                canvas.Children.Add(tb);
            }

            var xAxisEnd = ToScreen(xMax, yMin, w, h);
            var xLabel = new TextBlock { Text = "X", FontSize = 12, FontWeight = FontWeights.Bold };
            xLabel.RenderTransform = new TranslateTransform(xAxisEnd.X + 5, xAxisEnd.Y - 5);
            canvas.Children.Add(xLabel);

            var yAxisTop = ToScreen(xMin, yMax, w, h);
            var yLabel = new TextBlock { Text = "Y", FontSize = 12, FontWeight = FontWeights.Bold };
            yLabel.RenderTransform = new TranslateTransform(yAxisTop.X - 30, yAxisTop.Y - 15);
            canvas.Children.Add(yLabel);
        }

        public void DrawAxes()
        {
            double w = canvas.ActualWidth, h = canvas.ActualHeight;
            if (w <= 0 || h <= 0) return;

            var origin = ToScreen(0, 0, w, h);
            var xEnd = ToScreen(xMax, 0, w, h);
            var xStart = ToScreen(xMin, 0, w, h);
            var yEnd = ToScreen(0, yMax, w, h);
            var yStart = ToScreen(0, yMin, w, h);

            canvas.Children.Add(new Line { X1 = xStart.X, Y1 = origin.Y, X2 = xEnd.X, Y2 = origin.Y, Stroke = Brushes.Black, StrokeThickness = 1.5 });
            canvas.Children.Add(new Line { X1 = origin.X, Y1 = yStart.Y, X2 = origin.X, Y2 = yEnd.Y, Stroke = Brushes.Black, StrokeThickness = 1.5 });
        }

        public void DrawCurve(IPolynomialInterpolator interpolator, Brush color,
                      DoubleCollection dashArray = null)
        {
            double w = canvas.ActualWidth, h = canvas.ActualHeight;
            if (w <= 0 || h <= 0) return;

            var polyline = new Polyline { Stroke = color, StrokeThickness = 2 };
            if (dashArray != null)
                polyline.StrokeDashArray = dashArray;

            int steps = 500;
            double step = (xMax - xMin) / steps;
            for (int i = 0; i <= steps; i++)
            {
                double x = xMin + i * step;
                double y = interpolator.Compute(x);
                var pt = ToScreen(x, y, w, h);
                polyline.Points.Add(pt);
            }
            canvas.Children.Add(polyline);
        }

        public void DrawPoints(IEnumerable<Point> points)
        {
            double w = canvas.ActualWidth, h = canvas.ActualHeight;
            if (w <= 0 || h <= 0) return;

            foreach (var pt in points)
            {
                var screen = ToScreen(pt.X, pt.Y, w, h);
                var ellipse = new Ellipse { Width = 8, Height = 8, Fill = Brushes.Red, Stroke = Brushes.DarkRed, StrokeThickness = 1 };
                Canvas.SetLeft(ellipse, screen.X - 4);
                Canvas.SetTop(ellipse, screen.Y - 4);
                canvas.Children.Add(ellipse);
            }
        }
        public void DrawFunction(Func<double, double> function, Brush color)
        {
            double w = canvas.ActualWidth, h = canvas.ActualHeight;
            if (w <= 0 || h <= 0) return;

            var polyline = new Polyline { Stroke = color, StrokeThickness = 2 };
            int steps = 500;
            double step = (xMax - xMin) / steps;
            for (int i = 0; i <= steps; i++)
            {
                double x = xMin + i * step;
                double y = function(x);
                var pt = ToScreen(x, y, w, h);
                polyline.Points.Add(pt);
            }
            canvas.Children.Add(polyline);
        }
    }
}