using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace InterpolationApp
{
    public partial class Task2Window : Window
    {
        private PlotRenderer renderer;
        private Func<double, double> selectedFunction;

        private List<Point> currentPoints;
        private LagrangeInterpolator lagrangeInterpolator;
        private NewtonInterpolator newtonInterpolator;
        private SLAEInterpolator slaeInterpolator;

        public Task2Window()
        {
            InitializeComponent();

            Loaded += (s, e) =>
            {
                renderer = new PlotRenderer(PlotCanvas);
                if (TryParseBounds(out double xMin, out double xMax, out double yMin, out double yMax))
                    renderer.SetBounds(xMin, xMax, yMin, yMax);
                UpdateFunction();
                DrawAll();
            };

            FunctionComboBox.SelectionChanged += (s, e) => UpdateFunction();
        }

        private void UpdateFunction()
        {
            int index = FunctionComboBox.SelectedIndex;
            switch (index)
            {
                case 0:
                    selectedFunction = x => -0.5 * x * x + 2 * x - 1;
                    break;
                case 1:
                    selectedFunction = x => 0.2 * x * x * x + x * x - 1.5 * x;
                    break;
                case 2:
                    selectedFunction = x => 1.0 / (1.0 + Math.Exp(-x));
                    break;
                default:
                    selectedFunction = x => 0;
                    break;
            }
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (IsLoaded && renderer != null)
                DrawAll();
        }

        private void CheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (renderer != null)
                DrawAll();
        }

        private void PlotButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TryParseAllInputs(out double x0, out double h, out int n,
                                   out double xMin, out double xMax,
                                   out double yMin, out double yMax))
                return;

            if (renderer == null) return;

            renderer.SetBounds(xMin, xMax, yMin, yMax);
            GeneratePoints(x0, h, n);
            CreateInterpolators();
            DrawAll();
        }

        private bool TryParseBounds(out double xMin, out double xMax, out double yMin, out double yMax)
        {
            xMin = xMax = yMin = yMax = 0;
            var culture = CultureInfo.InvariantCulture;

            if (!double.TryParse(XMinTextBox.Text, NumberStyles.Any, culture, out xMin) ||
                !double.TryParse(XMaxTextBox.Text, NumberStyles.Any, culture, out xMax) ||
                xMin >= xMax)
                return false;

            if (!double.TryParse(YMinTextBox.Text, NumberStyles.Any, culture, out yMin) ||
                !double.TryParse(YMaxTextBox.Text, NumberStyles.Any, culture, out yMax) ||
                yMin >= yMax)
                return false;

            return true;
        }

        private bool TryParseAllInputs(out double x0, out double h, out int n,
                                       out double xMin, out double xMax,
                                       out double yMin, out double yMax)
        {
            x0 = h = xMin = xMax = yMin = yMax = 0;
            n = 0;
            var culture = CultureInfo.InvariantCulture;

            if (!double.TryParse(X0TextBox.Text, NumberStyles.Any, culture, out x0))
            {
                MessageBox.Show("Некорректное значение x0. Используйте точку как разделитель.");
                return false;
            }
            if (!double.TryParse(HTextBox.Text, NumberStyles.Any, culture, out h) || h <= 0)
            {
                MessageBox.Show("Шаг h должен быть положительным числом. Используйте точку.");
                return false;
            }
            if (!int.TryParse(NTextBox.Text, out n) || n < 2)
            {
                MessageBox.Show("Количество точек n должно быть целым числом >= 2.");
                return false;
            }
            if (!double.TryParse(XMinTextBox.Text, NumberStyles.Any, culture, out xMin) ||
                !double.TryParse(XMaxTextBox.Text, NumberStyles.Any, culture, out xMax) ||
                xMin >= xMax)
            {
                MessageBox.Show("Некорректные границы по X.");
                return false;
            }
            if (!double.TryParse(YMinTextBox.Text, NumberStyles.Any, culture, out yMin) ||
                !double.TryParse(YMaxTextBox.Text, NumberStyles.Any, culture, out yMax) ||
                yMin >= yMax)
            {
                MessageBox.Show("Некорректные границы по Y.");
                return false;
            }
            return true;
        }

        private void GeneratePoints(double x0, double h, int n)
        {
            currentPoints = new List<Point>();
            for (int i = 0; i < n; i++)
            {
                double x = x0 + i * h;
                double y = selectedFunction(x);
                currentPoints.Add(new Point(x, y));
            }
        }

        private void CreateInterpolators()
        {
            if (currentPoints == null || currentPoints.Count < 2) return;
            lagrangeInterpolator = new LagrangeInterpolator(currentPoints);
            newtonInterpolator = new NewtonInterpolator(currentPoints);
            slaeInterpolator = new SLAEInterpolator(currentPoints);
        }

        private void DrawAll()
        {
            if (renderer == null) return;
            if (PlotCanvas.ActualWidth <= 0 || PlotCanvas.ActualHeight <= 0) return;


            renderer.DrawGridAndLabels();
            renderer.DrawAxes();

            if (ShowFunctionCheckBox.IsChecked == true && selectedFunction != null)
                renderer.DrawFunction(selectedFunction, Brushes.Black);

            if (ShowLagrangeCheckBox.IsChecked == true && lagrangeInterpolator != null)
                renderer.DrawCurve(lagrangeInterpolator, Brushes.Green);

            if (ShowNewtonCheckBox.IsChecked == true && newtonInterpolator != null)
                renderer.DrawCurve(newtonInterpolator, Brushes.Orange);

            if (ShowSLAECheckBox.IsChecked == true && slaeInterpolator != null)
                renderer.DrawCurve(slaeInterpolator, Brushes.Blue);

            if (currentPoints != null)
                renderer.DrawPoints(currentPoints);
        }

        private void CompareSpeedButton_Click(object sender, RoutedEventArgs e)
        {
            // Для замера скорости используем только X-границы, Y не важны
            if (!TryParseAllInputs(out double x0, out double h, out int n,
                                   out double xMin, out double xMax,
                                   out double yMin, out double yMax))
                return;

            GeneratePoints(x0, h, n);
            CreateInterpolators();

            int testSteps = 1000;
            double[] testX = new double[testSteps];
            double step = (xMax - xMin) / (testSteps - 1);
            for (int i = 0; i < testSteps; i++)
                testX[i] = xMin + i * step;

            var sw = Stopwatch.StartNew();
            for (int i = 0; i < testSteps; i++)
                lagrangeInterpolator.Compute(testX[i]);
            sw.Stop();
            long lagrangeTime = sw.ElapsedTicks;

            sw.Restart();
            for (int i = 0; i < testSteps; i++)
                newtonInterpolator.Compute(testX[i]);
            sw.Stop();
            long newtonTime = sw.ElapsedTicks;

            string report = $"Сравнение времени вычисления {testSteps} значений:\n";
            report += $"Лагранж: {lagrangeTime} тиков ({lagrangeTime / (double)Stopwatch.Frequency * 1000:F3} мс)\n";
            report += $"Ньютон:  {newtonTime} тиков ({newtonTime / (double)Stopwatch.Frequency * 1000:F3} мс)\n";
            report += $"Отношение Лагранж/Ньютон: {(double)lagrangeTime / newtonTime:F2}";

            TimeTextBox.Text = report;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (renderer != null)
                renderer.Clear();

            currentPoints = null;
            lagrangeInterpolator = null;
            newtonInterpolator = null;
            slaeInterpolator = null;
            TimeTextBox.Text = "";
        }
    }
}