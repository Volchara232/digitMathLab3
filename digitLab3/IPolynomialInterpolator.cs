namespace InterpolationApp
{
    public interface IPolynomialInterpolator
    {
        double Compute(double x);
        string Name { get; }
    }
}