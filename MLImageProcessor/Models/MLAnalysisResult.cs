namespace MLImageProcessor.Models;

public class MLAnalysisResult
{
    public double Complexity { get; set; }
    public double EdgeDensity { get; set; }
    public double MeanGradient { get; set; }
    public string PredictedCategory { get; set; } = string.Empty;
    public double ConfidenceScore { get; set; }
}

