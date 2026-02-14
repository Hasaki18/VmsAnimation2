# VmsAnimation

VMS (Variable Message Sign) Controller - Modbus TCP ile haberleşen LED tabela kontrol uygulaması.

## Proje Açıklaması

Bu proje, Modbus TCP protokolü kullanarak VMS (Değişken Mesaj Tabelası) anakartlarını kontrol eden bir Windows masaüstü uygulamasıdır. C# WinForms (.NET 6) ile geliştirilmiştir.

## Özellikler

- ✅ Modbus TCP bağlantı yönetimi
- ✅ Cihaz ayarları (IP, Port, Panel ebatları, Çalışma modu)
- ✅ BMP resim yükleme ve monokrom dönüştürme
- ✅ Flash hafıza yönetimi (File Record işlemleri)
- ✅ 5 tipte animasyon tasarımı
- ✅ LED simülasyonu ile resim önizleme
- ✅ Detaylı işlem kayıtları (log)

## Kurulum ve Derleme

```bash
# Projeyi klonlayın
git clone https://github.com/Hasaki18/VmsAnimation.git
cd VmsAnimation

# Bağımlılıkları yükleyin ve derleyin
dotnet restore
dotnet build

# Uygulamayı çalıştırın
cd VMS_Controller
dotnet run
```

## Kullanılan Teknolojiler

- .NET 6 Windows Forms
- NModbus4 (Modbus TCP iletişimi)
- System.Drawing (Görüntü işleme)

## Daha Fazla Bilgi

Detaylı kullanım kılavuzu ve teknik dokümantasyon için [VMS_Controller/README.md](VMS_Controller/README.md) dosyasına bakınız.

## Lisans

Bu proje VMS anakart kontrol sistemi için geliştirilmiştir.