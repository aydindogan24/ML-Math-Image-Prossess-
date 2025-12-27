namespace MLImageProcessor.Models;

public class MathOperationsResult
{
    public bool HasFourierTransform { get; set; }
    public double CorrelationCoefficient { get; set; }
    public double Entropy { get; set; }
    public double Energy { get; set; }
    public double Contrast { get; set; }
}

