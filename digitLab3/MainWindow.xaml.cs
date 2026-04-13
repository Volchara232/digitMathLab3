using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace InterpolationApp
{
    public partial class MainWindow : Window
    {
        private readonly List<Point> dataPoints = new List<Point>
        {
            new Point(-2, 18), new Point(0, 12), new Point(2, 7), new Point(3, -1), new Point(4, 0)
        };

        private readonly SLAEInterpolator slaeInterpolator;
        private readonly LagrangeInterpolator lagrangeInterpolator;
        private readonly NewtonInterpolator newtonInterpolator;
        private readonly PlotRenderer renderer;

        public MainWindow()
        {
            InitializeComponent();
            slaeInterpolator = new SLAEInterpolator(dataPoints);
            lagrangeInterpolator = new LagrangeInterpolator(dataPoints);
            newtonInterpolator = new NewtonInterpolator(dataPoints);
            renderer = new PlotRenderer(PlotCanvas);
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e) { if (IsLoaded) Draw(); }
        private void CheckBox_Changed(object sender, RoutedEventArgs e) { if (IsLoaded) Draw(); }
        private void PlotButton_Click(object sender, RoutedEventArgs e) => Draw();
        private void OpenTask2Window_Click(object sender, RoutedEventArgs e)
        {
            var task2 = new Task2Window();
            task2.Show();
        }
        private void OpenTask3Window_Click(object sender, RoutedEventArgs e)
        {
            var task3 = new Task3Window();
            task3.Show();
        }
        private void Draw()
        {
            renderer.Clear();
            renderer.DrawGridAndLabels();
            renderer.DrawAxes();

            if (ShowSLAECheckBox.IsChecked == true)
                renderer.DrawCurve(slaeInterpolator, Brushes.Blue);
            if (ShowLagrangeCheckBox.IsChecked == true)
                renderer.DrawCurve(lagrangeInterpolator, Brushes.Green);
            if (ShowNewtonCheckBox.IsChecked == true)
                renderer.DrawCurve(newtonInterpolator, Brushes.Orange);

            renderer.DrawPoints(dataPoints);
            ResultTextBlock.Text = "График построен.";
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            var report = "Проверка значений в узлах:\n\n";
            report += "x\tИсходное\tСЛАУ\t\tЛагранж\t\tНьютон\t\tMax разность\n";

            foreach (var pt in dataPoints)
            {
                double v1 = slaeInterpolator.Compute(pt.X);
                double v2 = lagrangeInterpolator.Compute(pt.X);
                double v3 = newtonInterpolator.Compute(pt.X);
                double maxDiff = new[] { Math.Abs(v1 - pt.Y), Math.Abs(v2 - pt.Y), Math.Abs(v3 - pt.Y) }.Max();
                report += $"{pt.X}\t{pt.Y:F6}\t{v1:F6}\t{v2:F6}\t{v3:F6}\t{maxDiff:E2}\n";
            }

            double testX = 1.0;
            double t1 = slaeInterpolator.Compute(testX);
            double t2 = lagrangeInterpolator.Compute(testX);
            double t3 = newtonInterpolator.Compute(testX);
            report += $"\nЗначения в точке x={testX}:\n";
            report += $"СЛАУ:    {t1:F10}\nЛагранж: {t2:F10}\nНьютон:  {t3:F10}\n";
            report += $"Макс. различие: {Math.Max(Math.Abs(t1 - t2), Math.Abs(t1 - t3)):E2}";

            ResultTextBlock.Text = report;
        }
    }
}