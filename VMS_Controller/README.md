# VMS Controller

Modbus TCP ile haberleşen VMS (Variable Message Sign) anakart kontrol uygulaması. C# WinForms (.NET 6) tabanlı Windows masaüstü uygulaması.

## Özellikler

### 1. Bağlantı ve Cihaz Ayarları
- **Modbus TCP Bağlantısı**: IP adresi ve port ile cihaza bağlanma
- **Ethernet Ayarları**: Cihazın IP adresi ve TCP port okuma/yazma
- **Pano Ebatları**: Piksel satır (8-128) ve sütun (16-512) ayarlama
- **Çalışma Modu**: Online/Offline mod seçimi

### 2. Resim Yükleme ve Okuma
- **Çoklu Resim Seçimi**: Birden fazla BMP/PNG/JPG dosyasını aynı anda seç
- **MBI Format**: 24-bit RGB LED modül bazlı format (8×16 piksel modüller)
- **Otomatik Dosya Atama**: Başlangıç File No'dan otomatik sıralı atama
- **Çakışma Kontrolü**: Resim dosya aralıklarının çakışmasını engelleme
- Resimleri cihaz hafızasına (File No 16-4015) yükleme
- Cihazdan resimleri okuma ve RGB renk önizleme
- Flash hafıza yapısına uygun dosya silme işlemi
- `.mbi` dosya formatı desteği (kaydet/yükle)

#### MBI Format Detayları
- **Header**: 32 byte (SIGNA imzası + boyut bilgisi)
- **Piksel Verisi**: LED modül bazlı encoding (8 satır × 16 sütun)
- **Boyut**: (3 × rows × cols) + 32 byte
- Modül sırası: Önce sütun modülleri, sonra satır modülleri
- Her modül: 384 byte (192 byte alt yarı + 192 byte üst yarı)

### 3. Animasyon Tasarımı
5 farklı animasyon adımı türü:
- **Resim Ekle (0x01)**: Kayıtlı resmi ekrana basar
- **Bekleme Ekle (0x02)**: Belirtilen süre kadar bekletir
- **Flash Ekle (0x03)**: Görüntüyü belirtilen sayıda açıp kapatır
- **Ekranı Temizle (0x04)**: Ekranı siler
- **Animasyona Git (0x05)**: Belirtilen adıma dallanır

Animasyonlar File No 3'e kaydedilir ve cihazdan okunabilir.

### 4. Hafıza Yönetimi
- Dosya (sektör) silme işlemi
- Flash hafıza haritası bilgisi

## Teknoloji

- **.NET 6 Windows Forms**: Modern Windows masaüstü uygulaması
- **NModbus4**: Modbus TCP iletişimi
- **Modbus Fonksiyonları**:
  - FC=3: Holding register okuma
  - FC=6: Tek register yazma
  - FC=20: File record okuma
  - FC=21: File record yazma

## Flash Hafıza Yapısı

```
16MB Flash hafıza (4096 sektör × 4096 byte)
- Her sektör = 1 Modbus File = 2048 adet 16-bit Record
- Adres = (FileNo × 4096) + (RecordNo × 2)

File 0-1      : Cihaz Ayarları (ERİŞİM YOK)
File 2        : Rezerve
File 3        : Animasyon Kaydı
File 4-15     : Rezerve
File 16-4015  : Resim Kayıtları
File 4016-4031: Hata Kayıtları
File 4032-4095: Online Resim
```

## Kurulum

### Gereksinimler
- Windows işletim sistemi
- .NET 6.0 Runtime veya SDK
- VMS cihazına Modbus TCP erişimi

### Derleme

```bash
cd VMS_Controller
dotnet restore
dotnet build
dotnet run
```

## Kullanım

1. **Bağlantı Kurma**
   - IP adresi ve port girin (varsayılan: 502)
   - "Bağlan" butonuna tıklayın
   - Bağlantı durumu yeşil ● ile gösterilir

2. **Cihaz Ayarları**
   - Ethernet IP/Port, pano ebatları ve çalışma modunu okuyun/yazın
   - Her grup için Oku/Yaz butonları mevcuttur
   - Pano boyutları 8'in (satır) ve 16'nın (sütun) katı olmalıdır

3. **Çoklu Resim Yükleme**
   - "Çoklu Resim Seç" ile birden fazla resim seçin (BMP/PNG/JPG)
   - Seçilen resimler DataGridView'de listelenir
   - Başlangıç File No belirleyin (minimum 16)
   - "Otomatik Ata" ile tüm resimlere dosya numaraları atanır
   - Çakışma kontrolü: Kırmızı satırlar çakışmayı, yeşil satırlar OK durumunu gösterir
   - "Tümünü Yükle" ile geçerli tüm resimleri yükleyin
   - "Seçili Yükle" ile sadece seçili resmi yükleyin
   - "Resmi Oku" ile cihazdan RGB formatında okuyun

4. **Animasyon Tasarımı**
   - Sağ panelden animasyon adımları ekleyin
   - Sol panelde listeyi düzenleyin (sil, taşı)
   - "Cihaza Yükle" ile File 3'e kaydedin
   - "Cihazdan Oku" ile mevcut animasyonu yükleyin

5. **Hafıza Yönetimi**
   - File No girerek dosya silebilirsiniz
   - Hafıza haritası bilgisini görüntüleyin

## Modbus Register Adresleri

```
0x33 (REG51): Pano Piksel Satır Sayısı
0x34 (REG52): Pano Piksel Sütun Sayısı
0x35 (REG53): Çalışma Modu (HIGH byte: 0=Offline, 1=Online)
0x39 (REG57): Ethernet IP [0:1] (HIGH=ip[0], LOW=ip[1])
0x3A (REG58): Ethernet IP [2:3] (HIGH=ip[2], LOW=ip[3])
0x3F (REG63): TCP Port
50   (REG50): Silinecek Dosya No
51   (REG51): Silme Komutu (0x55AA)
```

## Proje Yapısı

```
VMS_Controller/
├── MainForm.cs                  # Ana form (UI olayları)
├── MainForm.Designer.cs         # WinForms Designer UI
├── Services/
│   ├── ModbusService.cs         # Modbus TCP bağlantı ve işlemler
│   ├── MbiConverter.cs          # BMP ↔ MBI (24-bit RGB) dönüştürücü
│   ├── ImageConverter.cs        # BMP ↔ VMS monokrom dönüştürücü (eski)
│   ├── AnimationBuilder.cs      # Animasyon oluşturma ve serileştirme
│   └── FileRecordHelper.cs      # Dosya kayıt hafızası yardımcıları
├── Models/
│   ├── AnimationStep.cs         # Animasyon adım modeli
│   ├── ImageRecord.cs           # Çoklu resim kayıt modeli
│   ├── DeviceSettings.cs        # Cihaz ayarları modeli
│   └── VmsConstants.cs          # Register adresleri ve sabitler
├── Program.cs                   # Giriş noktası
└── VMS_Controller.csproj        # Proje dosyası
```

## Lisans

Bu proje, VMS anakart kontrol sistemi için geliştirilmiştir.

## Notlar

- Resim yükleme işleminden önce hedef dosya otomatik olarak silinir
- Animasyon en fazla 512 adım içerebilir (4096 byte)
- BMP dönüşümünde parlaklık eşiği 128'dir
- Tüm işlemler log panelinde gösterilir
- Hata durumlarında detaylı mesajlar görüntülenir
