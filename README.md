# 🧠 ML Image Processor

Görüntü İşleme, Makine Öğrenmesi ve Matematiksel Analiz içeren kapsamlı bir WPF uygulaması.

## Özellikler

### 📸 Görüntü İşleme
- **Görüntü Yükleme**: JPG, PNG, BMP formatlarını destekler
- **Kenar Tespiti**: Canny algoritması ile kenar tespiti
- **Blur Filtresi**: Gaussian blur ile görüntü yumuşatma
- **Gri Tonlama**: Renkli görüntüleri gri tonlamaya çevirme
- **Görüntü Kaydetme**: İşlenmiş görüntüleri kaydetme

### 🤖 Makine Öğrenmesi Analizi
- **Görüntü Karmaşıklığı Analizi**: Varyans tabanlı karmaşıklık hesaplama
- **Kenar Yoğunluğu**: Kenar piksel yoğunluğu analizi
- **Gradient Analizi**: Sobel operatörü ile gradient hesaplama
- **Kategori Tahmini**: Kural tabanlı görüntü sınıflandırma
- **Güven Skoru**: Analiz sonuçları için güven skoru

### 📐 Matematiksel İşlemler
- **Histogram Hesaplama**: 256 seviyeli histogram analizi
- **İstatistiksel Analiz**: Ortalama, varyans, standart sapma
- **Entropi Hesaplama**: Görüntü entropisi analizi
- **Enerji Hesaplama**: Görüntü enerjisi analizi
- **Kontrast Analizi**: Görüntü kontrastı hesaplama
- **Korelasyon Katsayısı**: Piksel korelasyonu analizi

## Teknolojiler

- **.NET 8.0**: Modern C# framework
- **WPF**: Windows Presentation Foundation arayüzü
- **OpenCvSharp4**: Görüntü işleme kütüphanesi
- **ML.NET**: Makine öğrenmesi framework'ü
- **Microsoft.ML.Vision**: Görüntü analizi için ML.NET

## Gereksinimler

- .NET 8.0 SDK veya üzeri
- Windows işletim sistemi
- En az 4GB RAM (görüntü işleme için)

## Kurulum

1. Projeyi klonlayın:
   ```bash
   git clone <repository-url>
   cd MLImageProcessor
   ```

2. Projeyi derleyin:
   ```bash
   cd MLImageProcessor
   dotnet restore
   dotnet build
   ```

3. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## Kullanım

1. **Görüntü Yükleme**: "📁 Görüntü Yükle" butonuna tıklayarak bir görüntü seçin
2. **Görüntü İşleme**: 
   - Kenar Tespiti: Canny algoritması ile kenarları tespit eder
   - Blur: Gaussian blur filtresi uygular
   - Gri Tonlama: Renkli görüntüyü gri tonlamaya çevirir
   - Histogram: Görüntü histogramını hesaplar ve istatistiklerini gösterir
3. **İstatistikler**: Görüntü hakkında detaylı istatistiksel bilgiler
4. **ML Analiz**: Makine öğrenmesi tabanlı görüntü analizi
5. **Matematiksel İşlemler**: Entropi, enerji, kontrast ve korelasyon analizleri
6. **Kaydetme**: İşlenmiş görüntüyü kaydedin

## Proje Yapısı

```
MLImageProcessor/
├── Services/
│   ├── ImageProcessingService.cs    # Görüntü işleme servisi
│   ├── MLService.cs                 # ML analiz servisi
│   └── MathService.cs               # Matematiksel işlemler servisi
├── Models/
│   ├── ImageStatistics.cs           # Görüntü istatistikleri modeli
│   ├── HistogramStatistics.cs        # Histogram istatistikleri modeli
│   ├── MLAnalysisResult.cs          # ML analiz sonuçları modeli
│   └── MathOperationsResult.cs       # Matematiksel işlem sonuçları modeli
├── MainWindow.xaml                  # Ana arayüz
└── MainWindow.xaml.cs              # Ana pencere kodları
```

## Özellikler Detayı

### Görüntü İşleme Algoritmaları
- **Canny Edge Detection**: Multi-stage kenar tespit algoritması
- **Gaussian Blur**: Görüntü yumuşatma için Gaussian filtresi
- **Grayscale Conversion**: BGR'dan gri tonlamaya dönüşüm

### ML Analiz Metrikleri
- **Karmaşıklık**: Standart sapma tabanlı görüntü karmaşıklığı
- **Kenar Yoğunluğu**: Kenar piksel oranı
- **Gradient**: Sobel operatörü ile gradient büyüklüğü
- **Kategori**: Kural tabanlı sınıflandırma (Yüksek Detaylı, Orta Detaylı, vb.)

### Matematiksel Metrikler
- **Histogram**: 256 seviyeli piksel dağılımı
- **Entropi**: Bilgi teorisi tabanlı entropi
- **Enerji**: Piksel değerlerinin karesinin ortalaması
- **Kontrast**: Standart sapma tabanlı kontrast
- **Korelasyon**: Piksel değerleri arası korelasyon

## Lisans

Bu proje eğitim amaçlıdır.

## Notlar

- Büyük görüntüler işlenirken bellek kullanımı artabilir
- ML analiz sonuçları basitleştirilmiş kural tabanlıdır
- Gerçek zamanlı görüntü işleme için optimize edilmemiştir

---

🧠 **ML Image Processor - Görüntü İşleme, Makine Öğrenmesi ve Matematiksel Analiz**

