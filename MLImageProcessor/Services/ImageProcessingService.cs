using OpenCvSharp;

namespace MLImageProcessor.Services;

public class ImageProcessingService
{
    public Mat DetectEdges(Mat source)
    {
        if (source == null || source.Empty())
            throw new ArgumentException("Source image is null or empty");

        Mat gray = new Mat();
        Mat edges = new Mat();

        try
        {
            // Gri tonlama
            if (source.Channels() == 3)
            {
                Cv2.CvtColor(source, gray, ColorConversionCodes.BGR2GRAY);
            }
            else
            {
                gray = source.Clone();
            }

            // Canny kenar tespiti
            Cv2.Canny(gray, edges, 50, 150);

            return edges;
        }
        finally
        {
            gray?.Dispose();
        }
    }

    public Mat ApplyBlur(Mat source)
    {
        if (source == null || source.Empty())
            throw new ArgumentException("Source image is null or empty");

        Mat blurred = new Mat();
        Cv2.GaussianBlur(source, blurred, new Size(15, 15), 0);
        return blurred;
    }

    public Mat ConvertToGrayscale(Mat source)
    {
        if (source == null || source.Empty())
            throw new ArgumentException("Source image is null or empty");

        Mat gray = new Mat();

        if (source.Channels() == 3)
        {
            Cv2.CvtColor(source, gray, ColorConversionCodes.BGR2GRAY);
        }
        else
        {
            gray = source.Clone();
        }

        return gray;
    }

    public Mat ApplyThreshold(Mat source, double threshold = 127)
    {
        if (source == null || source.Empty())
            throw new ArgumentException("Source image is null or empty");

        Mat gray = ConvertToGrayscale(source);
        Mat thresh = new Mat();
        Cv2.Threshold(gray, thresh, threshold, 255, ThresholdTypes.Binary);
        gray.Dispose();
        return thresh;
    }

    public Mat ApplyMorphology(Mat source, MorphTypes morphType = MorphTypes.Close)
    {
        if (source == null || source.Empty())
            throw new ArgumentException("Source image is null or empty");

        Mat gray = ConvertToGrayscale(source);
        Mat kernel = Cv2.GetStructuringElement(MorphShapes.Ellipse, new Size(5, 5));
        Mat result = new Mat();
        Cv2.MorphologyEx(gray, result, morphType, kernel);
        
        gray.Dispose();
        kernel.Dispose();
        return result;
    }
}

