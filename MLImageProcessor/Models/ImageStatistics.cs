namespace MLImageProcessor.Models;

public class ImageStatistics
{
    public int Width { get; set; }
    public int Height { get; set; }
    public long PixelCount { get; set; }
    public double MeanBrightness { get; set; }
    public double Variance { get; set; }
    public double StandardDeviation { get; set; }
    public int MinValue { get; set; }
    public int MaxValue { get; set; }
}

