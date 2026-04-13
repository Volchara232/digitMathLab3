using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace InterpolationApp
{
    public partial class Task3Window : Window
    {
        private PlotRenderer renderer;
        private List<Point> splinePoints;
        private CubicSplineInterpolator spline;
        private Func<double, double> cubicPoly;

        public Task3Window()
        {
            InitializeComponent();
            Loaded += (s, e) =>
            {
                renderer = new PlotRenderer(PlotCanvas);
                ApplyBounds();
                // Начальное построение сплайна по умолчанию
                ParsePointsAndBuildSpline();
                RefreshPlot();
            };
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e) => RefreshPlot();

        private void ApplyBounds()
        {
            var culture = CultureInfo.InvariantCulture;
            if (double.TryParse(XMinTextBox.Text, NumberStyles.Any, culture, out double xMin) &&
                double.TryParse(XMaxTextBox.Text, NumberStyles.Any, culture, out double xMax) &&
                double.TryParse(YMinTextBox.Text, NumberStyles.Any, culture, out double yMin) &&
                double.TryParse(YMaxTextBox.Text, NumberStyles.Any, culture, out double yMax) &&
                xMin < xMax && yMin < yMax)
            {
                renderer?.SetBounds(xMin, xMax, yMin, yMax);
            }
        }

        private void ParsePointsAndBuildSpline()
        {
            try
            {
                var text = PointsTextBox.Text;
                var parts = text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                var points = new List<Point>();
                var culture = CultureInfo.InvariantCulture;
                foreach (var part in parts)
                {
                    var nums = part.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (nums.Length >= 2 &&
                        double.TryParse(nums[0], NumberStyles.Any, culture, out double x) &&
                        double.TryParse(nums[1], NumberStyles.Any, culture, out double y))
                    {
                        points.Add(new Point(x, y));
                    }
                }
                if (points.Count < 2)
                {
                    MessageBox.Show("Необходимо минимум 2 точки.");
                    return;
                }
                splinePoints = points;
                spline = new CubicSplineInterpolator(points);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка разбора точек: {ex.Message}");
            }
        }

        private void PlotSplineButton_Click(object sender, RoutedEventArgs e)
        {
            ParsePointsAndBuildSpline();
            ApplyBounds();
            RefreshPlot();
        }

        private void PlotPolyButton_Click(object sender, RoutedEventArgs e)
        {
            var culture = CultureInfo.InvariantCulture;
            if (double.TryParse(A0TextBox.Text, NumberStyles.Any, culture, out double a0) &&
                double.TryParse(A1TextBox.Text, NumberStyles.Any, culture, out double a1) &&
                double.TryParse(A2TextBox.Text, NumberStyles.Any, culture, out double a2) &&
                double.TryParse(A3TextBox.Text, NumberStyles.Any, culture, out double a3))
            {
                cubicPoly = x => a0 + a1 * x + a2 * x * x + a3 * x * x * x;
                ApplyBounds();
                RefreshPlot();
            }
            else
            {
                MessageBox.Show("Некорректные коэффициенты многочлена.");
            }
        }
        private ManualCubicSpline manualSpline;

        private void LoadVariant4Button_Click(object sender, RoutedEventArgs e)
        {
            // Заполняем поля коэффициентами из пункта 1
            S1a.Text = "18"; S1b.Text = "-3.875"; S1c.Text = "0"; S1d.Text = "0.21875";
            S2a.Text = "12"; S2b.Text = "-1.25"; S2c.Text = "1.3125"; S2d.Text = "-0.96875";
            S3a.Text = "7"; S3b.Text = "-7.625"; S3c.Text = "-4.5"; S3d.Text = "4.125";
            S4a.Text = "-1"; S4b.Text = "-4.25"; S4c.Text = "7.875"; S4d.Text = "-2.625";
        }

        private void PlotManualSplineButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var culture = CultureInfo.InvariantCulture;
                double[] nodes = { -2.0, 0.0, 2.0, 3.0, 4.0 };
                double[] a = { double.Parse(S1a.Text, culture), double.Parse(S2a.Text, culture), double.Parse(S3a.Text, culture), double.Parse(S4a.Text, culture) };
                double[] b = { double.Parse(S1b.Text, culture), double.Parse(S2b.Text, culture), double.Parse(S3b.Text, culture), double.Parse(S4b.Text, culture) };
                double[] c = { double.Parse(S1c.Text, culture), double.Parse(S2c.Text, culture), double.Parse(S3c.Text, culture), double.Parse(S4c.Text, culture) };
                double[] d = { double.Parse(S1d.Text, culture), double.Parse(S2d.Text, culture), double.Parse(S3d.Text, culture), double.Parse(S4d.Text, culture) };

                manualSpline = new ManualCubicSpline(nodes, a, b, c, d);
                ShowManualSplineCheckBox.IsChecked = true;
                RefreshPlot();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в коэффициентах: {ex.Message}");
            }
        }
        private void RefreshPlot(object sender = null, RoutedEventArgs e = null)
        {
            
            RefreshPlot();
           
        }

        private void RefreshPlot()
        {
            if (renderer == null || PlotCanvas.ActualWidth <= 0) return;
            ApplyBounds();

            renderer.Clear();
            renderer.DrawGridAndLabels();
            renderer.DrawAxes();

            // Рисуем сплайн
            if (ShowSplineCheckBox.IsChecked == true && spline != null)
            {
                renderer.DrawCurve(spline, Brushes.Blue);
            }

            // Рисуем кубический многочлен
            if (ShowPolyCheckBox.IsChecked == true && cubicPoly != null)
            {
                renderer.DrawFunction(cubicPoly, Brushes.Red);
            }

            // Рисуем точки
            if (ShowPointsCheckBox.IsChecked == true && splinePoints != null)
            {
                renderer.DrawPoints(splinePoints);
            }
            if (ShowManualSplineCheckBox.IsChecked == true && manualSpline != null)
            {
                renderer.DrawCurve(manualSpline, Brushes.Purple, new DoubleCollection { 4, 2 });
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            spline = null;
            cubicPoly = null;
            splinePoints = null;
            renderer?.Clear();
        }
    }
}