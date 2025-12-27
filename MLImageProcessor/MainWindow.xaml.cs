using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;
using MLImageProcessor.Services;
using MLImageProcessor.Models;

namespace MLImageProcessor;

public partial class MainWindow : System.Windows.Window
{
    private Mat? _sourceMat;
    private Mat? _processedMat;
    private ImageProcessingService? _imageProcessingService;
    private MLService? _mlService;
    private MathService? _mathService;

    public MainWindow()
    {
        InitializeComponent();
        InitializeServices();
    }

    private void InitializeServices()
    {
        _imageProcessingService = new ImageProcessingService();
        _mlService = new MLService();
        _mathService = new MathService();
    }

    private void LoadImageButton_Click(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new OpenFileDialog
        {
            Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*",
            Title = "Görüntü Seç"
        };

        if (openFileDialog.ShowDialog() == true)
        {
            try
            {
                _sourceMat = Cv2.ImRead(openFileDialog.FileName);
                
                if (_sourceMat.Empty())
                {
                    MessageBox.Show("Görüntü yüklenemedi!", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Görüntüyü göster
                SourceImage.Source = _sourceMat.ToWriteableBitmap();
                ProcessedImage.Source = _sourceMat.ToWriteableBitmap();
                _processedMat = _sourceMat.Clone();

                // Bilgileri göster
                ImageInfoText.Text = $"Boyut: {_sourceMat.Width}x{_sourceMat.Height} | Kanal: {_sourceMat.Channels()} | Tip: {_sourceMat.Type()}";

                // Butonları aktif et
                ProcessButton.IsEnabled = true;
                SaveImageButton.IsEnabled = true;
                StatisticsButton.IsEnabled = true;
                MLAnalysisButton.IsEnabled = true;
                MathOperationsButton.IsEnabled = true;
                EdgeDetectionButton.IsEnabled = true;
                BlurButton.IsEnabled = true;
                GrayscaleButton.IsEnabled = true;
                HistogramButton.IsEnabled = true;

                ResultsText.Text = "Görüntü başarıyla yüklendi!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void SaveImageButton_Click(object sender, RoutedEventArgs e)
    {
        if (_processedMat == null || _processedMat.Empty())
        {
            MessageBox.Show("Kaydedilecek görüntü yok!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var saveFileDialog = new SaveFileDialog
        {
            Filter = "JPEG files (*.jpg)|*.jpg|PNG files (*.png)|*.png|BMP files (*.bmp)|*.bmp|All files (*.*)|*.*",
            Title = "Görüntüyü Kaydet"
        };

        if (saveFileDialog.ShowDialog() == true)
        {
            try
            {
                Cv2.ImWrite(saveFileDialog.FileName, _processedMat);
                MessageBox.Show("Görüntü başarıyla kaydedildi!", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void EdgeDetectionButton_Click(object sender, RoutedEventArgs e)
    {
        if (_sourceMat == null || _sourceMat.Empty()) return;

        try
        {
            _processedMat = _imageProcessingService?.DetectEdges(_sourceMat);
            if (_processedMat != null)
            {
                ProcessedImage.Source = _processedMat.ToWriteableBitmap();
                ResultsText.Text = "Kenar tespiti uygulandı (Canny algoritması)";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BlurButton_Click(object sender, RoutedEventArgs e)
    {
        if (_sourceMat == null || _sourceMat.Empty()) return;

        try
        {
            _processedMat = _imageProcessingService?.ApplyBlur(_sourceMat);
            if (_processedMat != null)
            {
                ProcessedImage.Source = _processedMat.ToWriteableBitmap();
                ResultsText.Text = "Blur filtresi uygulandı (Gaussian Blur)";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void GrayscaleButton_Click(object sender, RoutedEventArgs e)
    {
        if (_sourceMat == null || _sourceMat.Empty()) return;

        try
        {
            _processedMat = _imageProcessingService?.ConvertToGrayscale(_sourceMat);
            if (_processedMat != null)
            {
                ProcessedImage.Source = _processedMat.ToWriteableBitmap();
                ResultsText.Text = "Gri tonlama uygulandı";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void HistogramButton_Click(object sender, RoutedEventArgs e)
    {
        if (_sourceMat == null || _sourceMat.Empty()) return;

        try
        {
            var histogram = _mathService?.CalculateHistogram(_sourceMat);
            if (histogram != null)
            {
                var stats = _mathService?.CalculateHistogramStatistics(histogram);
                ResultsText.Text = $"Histogram İstatistikleri:\n" +
                                 $"Ortalama: {stats?.Mean:F2}\n" +
                                 $"Standart Sapma: {stats?.StdDev:F2}\n" +
                                 $"Min: {stats?.Min}\n" +
                                 $"Max: {stats?.Max}\n" +
                                 $"Medyan: {stats?.Median:F2}";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ProcessButton_Click(object sender, RoutedEventArgs e)
    {
        if (_sourceMat == null || _sourceMat.Empty()) return;

        try
        {
            // Örnek işlem: Gri tonlama + Kenar tespiti
            var gray = _imageProcessingService?.ConvertToGrayscale(_sourceMat);
            if (gray != null)
            {
                _processedMat = _imageProcessingService?.DetectEdges(gray);
                if (_processedMat != null)
                {
                    ProcessedImage.Source = _processedMat.ToWriteableBitmap();
                    ResultsText.Text = "Görüntü işlendi: Gri tonlama + Kenar tespiti";
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        if (_sourceMat != null && !_sourceMat.Empty())
        {
            _processedMat = _sourceMat.Clone();
            ProcessedImage.Source = _sourceMat.ToWriteableBitmap();
            ResultsText.Text = "Görüntü sıfırlandı";
        }
    }

    private void StatisticsButton_Click(object sender, RoutedEventArgs e)
    {
        if (_sourceMat == null || _sourceMat.Empty()) return;

        try
        {
            var stats = _mathService?.CalculateImageStatistics(_sourceMat);
            if (stats != null)
            {
                ResultsText.Text = $"Görüntü İstatistikleri:\n" +
                                 $"Boyut: {stats.Width}x{stats.Height}\n" +
                                 $"Piksel Sayısı: {stats.PixelCount:N0}\n" +
                                 $"Ortalama Parlaklık: {stats.MeanBrightness:F2}\n" +
                                 $"Varyans: {stats.Variance:F2}\n" +
                                 $"Standart Sapma: {stats.StandardDeviation:F2}\n" +
                                 $"Min Değer: {stats.MinValue}\n" +
                                 $"Max Değer: {stats.MaxValue}";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void MLAnalysisButton_Click(object sender, RoutedEventArgs e)
    {
        if (_sourceMat == null || _sourceMat.Empty()) return;

        try
        {
            var analysis = _mlService?.AnalyzeImage(_sourceMat);
            if (analysis != null)
            {
                ResultsText.Text = $"ML Analiz Sonuçları:\n" +
                                 $"Görüntü Karmaşıklığı: {analysis.Complexity:F2}\n" +
                                 $"Kenar Yoğunluğu: {analysis.EdgeDensity:F2}\n" +
                                 $"Ortalama Gradient: {analysis.MeanGradient:F2}\n" +
                                 $"Tahmin Edilen Kategori: {analysis.PredictedCategory}\n" +
                                 $"Güven Skoru: {analysis.ConfidenceScore:F2}%";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"ML Analiz Hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void MathOperationsButton_Click(object sender, RoutedEventArgs e)
    {
        if (_sourceMat == null || _sourceMat.Empty()) return;

        try
        {
            var operations = _mathService?.PerformMathOperations(_sourceMat);
            if (operations != null)
            {
                ResultsText.Text = $"Matematiksel İşlemler:\n" +
                                 $"Fourier Dönüşümü: {operations.HasFourierTransform}\n" +
                                 $"Korelasyon Katsayısı: {operations.CorrelationCoefficient:F4}\n" +
                                 $"Entropi: {operations.Entropy:F4}\n" +
                                 $"Enerji: {operations.Energy:F2}\n" +
                                 $"Kontrast: {operations.Contrast:F2}";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Matematiksel İşlem Hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _sourceMat?.Dispose();
        _processedMat?.Dispose();
        base.OnClosed(e);
    }
}
