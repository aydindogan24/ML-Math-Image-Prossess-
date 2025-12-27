using System;
using OpenCvSharp;
using MLImageProcessor.Models;

namespace MLImageProcessor.Services;

public class MLService
{
    public MLAnalysisResult AnalyzeImage(Mat source)
    {
        if (source == null || source.Empty())
            throw new ArgumentException("Source image is null or empty");

        Mat gray = new Mat();
        try
        {
            if (source.Channels() == 3)
            {
                Cv2.CvtColor(source, gray, ColorConversionCodes.BGR2GRAY);
            }
            else
            {
                gray = source.Clone();
            }

            // Kenar tespiti ile kenar yoğunluğu
            Mat edges = new Mat();
            Cv2.Canny(gray, edges, 50, 150);
            double edgeDensity = (double)Cv2.CountNonZero(edges) / (edges.Width * edges.Height);
            edges.Dispose();

            // Gradient hesaplama (Sobel)
            Mat gradX = new Mat();
            Mat gradY = new Mat();
            Mat gradient = new Mat();
            Cv2.Sobel(gray, gradX, MatType.CV_64F, 1, 0, 3);
            Cv2.Sobel(gray, gradY, MatType.CV_64F, 0, 1, 3);
            Cv2.Magnitude(gradX, gradY, gradient);
            
            var meanGradient = Cv2.Mean(gradient);
            gradX.Dispose();
            gradY.Dispose();
            gradient.Dispose();

            // Görüntü karmaşıklığı (varyans tabanlı)
            var stdDev = new Scalar();
            var mean = new Scalar();
            Cv2.MeanStdDev(gray, out mean, out stdDev);
            double complexity = stdDev.Val0 / 255.0; // Normalize edilmiş

            // Basit kategori tahmini (örnek)
            string category = DetermineCategory(edgeDensity, complexity, meanGradient.Val0);
            double confidence = CalculateConfidence(edgeDensity, complexity);

            return new MLAnalysisResult
            {
                Complexity = complexity,
                EdgeDensity = edgeDensity,
                MeanGradient = meanGradient.Val0,
                PredictedCategory = category,
                ConfidenceScore = confidence
            };
        }
        finally
        {
            gray?.Dispose();
        }
    }

    private string DetermineCategory(double edgeDensity, double complexity, double gradient)
    {
        // Basit kural tabanlı sınıflandırma
        if (edgeDensity > 0.3 && complexity > 0.5)
            return "Yüksek Detaylı";
        else if (edgeDensity > 0.15 && complexity > 0.3)
            return "Orta Detaylı";
        else if (gradient > 50)
            return "Yüksek Kontrast";
        else if (complexity < 0.2)
            return "Düz/Uniform";
        else
            return "Genel";
    }

    private double CalculateConfidence(double edgeDensity, double complexity)
    {
        // Basit güven skoru hesaplama
        double confidence = (edgeDensity * 0.4 + complexity * 0.6) * 100;
        return Math.Min(100, Math.Max(0, confidence));
    }
}

