# VMS Controller - Application UI Overview

## Main Window (1200 x 800 px)

```
╔════════════════════════════════════════════════════════════════════════╗
║ VMS Controller - Modbus TCP                                      [_][□][X] ║
╠════════════════════════════════════════════════════════════════════════╣
║                                                                        ║
║  ┌─ Bağlantı ───────────────────────────────────────────────────────┐  ║
║  │ IP Adresi: [192.168.1.100▼]  Port: [502▼]                        │  ║
║  │ [Bağlan] [Bağlantıyı Kes]  ● Bağlı Değil (Kırmızı)              │  ║
║  └──────────────────────────────────────────────────────────────────┘  ║
║                                                                        ║
║  ┌────────────────────────────────────────────────────────────────┐   ║
║  │ [Cihaz Ayarları][Resim Yükleme/Okuma][Animasyon][Hafıza Yönetimi]│ ║
║  │━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ │   ║
║  │                                                                  │   ║
║  │  TAB CONTENT AREA                                               │   ║
║  │  (See detailed tabs below)                                      │   ║
║  │                                                                  │   ║
║  │                                                                  │   ║
║  │                                                                  │   ║
║  │                                                                  │   ║
║  └──────────────────────────────────────────────────────────────────┘   ║
║                                                                        ║
║  ┌─ İşlem Kayıtları ────────────────────────────────────────────────┐  ║
║  │ [12:34:56] [Modbus] Connected to 192.168.1.100:502              │  ║
║  │ [12:34:58] Ethernet ayarları okundu: IP=192.168.1.50, Port=502  │  ║
║  │ [12:35:01] Resim başarıyla yüklendi!                            │  ║
║  │                                                                  │  ║
║  │                        (Black background, Green text)           │  ║
║  └──────────────────────────────────────────────────────────────────┘  ║
╚════════════════════════════════════════════════════════════════════════╝
```

---

## Tab 1: Cihaz Ayarları

```
┌─ Ethernet Ayarları ─────┐  ┌─ Pano Ebatları ────────┐  ┌─ Çalışma Modu ──┐
│ Cihaz IP: [192.168.1.50]│  │ Satır (8-128):  [32  ]│  │ ○ Offline        │
│ TCP Port:        [502  ]│  │ Sütun (16-512): [96  ]│  │ ● Online         │
│                         │  │                        │  │                  │
│      [Oku]  [Yaz]      │  │      [Oku]  [Yaz]     │  │  [Oku]  [Yaz]   │
└─────────────────────────┘  └────────────────────────┘  └──────────────────┘
```

**Features:**
- Read/Write device Ethernet settings (IP, Port)
- Configure panel dimensions (rows × columns)
- Set work mode (Online/Offline)

---

## Tab 2: Resim Yükleme/Okuma

```
┌─ Kontroller ──────────────┐  ┌─ Önizleme ────────────────────────────┐
│ BMP Dosyası:              │  │                                        │
│ [Dosya Seç...]            │  │   ██  ██  ██    ██                     │
│ sample.bmp                │  │   ██  ██  ██    ██                     │
│                           │  │   ██████████████████                   │
│ File No (16-4015): [16  ]│  │   ██          ██                       │
│ Record No:         [0   ]│  │   ██          ██                       │
│                           │  │                                        │
│ [Resmi Yükle]            │  │   (Yellow/Black LED Simulation)        │
│ [Resmi Oku]              │  │   Black background, Zoom mode          │
│                           │  │                                        │
│ [████████████    ] 75%    │  │                                        │
│ Yazılıyor...              │  │                                        │
└───────────────────────────┘  └────────────────────────────────────────┘
```

**Features:**
- Select BMP file
- Convert to monochrome (1-bit)
- Upload to flash (File 16-4015)
- Read from flash and display
- Progress bar tracking

---

## Tab 3: Animasyon Tasarımı

```
┌─ Adım Listesi ────────────────────────┐  ┌─ Adım Ekleme ──────────────┐
│ İndeks│Tip           │Parametreler │Hex│  │┌─ Resim Ekle (0x01) ─────┐│
│───────┼──────────────┼─────────────┼───│  ││File No: [16  ] Rec: [0 ]││
│   0   │Resim Ekle    │File=16,Rec=0│01.│  ││            [Ekle]        ││
│   1   │Bekleme Ekle  │3000 ms      │02.│  │└──────────────────────────┘│
│   2   │Flash Ekle    │5 kere       │03.│  │┌─ Bekleme Ekle (0x02) ───┐│
│   3   │Ekranı Temizle│-            │04.│  ││Süre (ms): [1000        ]││
│   4   │Animasyona Git│İndeks=0     │05.│  ││            [Ekle]        ││
│       │              │             │   │  │└──────────────────────────┘│
│       │              │             │   │  │┌─ Flash Ekle (0x03) ─────┐│
│       │              │             │   │  ││Sayı: [5    ]             ││
│────────────────────────────────────────│  ││            [Ekle]        ││
│[Adımı Sil][↑Yukarı][↓Aşağı][Tümünü..]│  │└──────────────────────────┘│
└────────────────────────────────────────┘  │┌─ Ekranı Temizle (0x04) ─┐│
                                            ││            [Ekle]        ││
                                            │└──────────────────────────┘│
                                            │┌─ Animasyona Git (0x05) ─┐│
                                            ││İndeks: [0  ]             ││
                                            ││            [Ekle]        ││
                                            │└──────────────────────────┘│
                                            │                            │
                                            │ [Cihaza Yükle]             │
                                            │ [Cihazdan Oku]             │
                                            └────────────────────────────┘
```

**Features:**
- DataGridView with animation steps
- 5 types of animation commands
- Add/Remove/Move/Clear operations
- Upload to File 3
- Read from File 3
- Max 512 steps

---

## Tab 4: Hafıza Yönetimi

```
┌─ Dosya Silme ─────────────┐
│ File No: [16  ]           │
│                           │
│ [Dosyayı Sil]            │
└───────────────────────────┘

┌─ Hafıza Haritası Bilgisi ────────────────────────────────────────────┐
│ FLASH HAFIZA HARİTASI (16MB, 4096 Sektör)                           │
│ ═════════════════════════════════════════════════════════════════   │
│                                                                      │
│ Her sektör = 4096 byte = 1 Modbus File = 2048 adet 16-bit Record   │
│ Adres = (FileNo × 4096) + (RecordNo × 2)                           │
│                                                                      │
│ File 0-1      : Cihaz Ayarları (ERİŞİM YOK)                        │
│ File 2        : Rezerve                                             │
│ File 3        : Animasyon Kaydı (max 512 adım, 4096 byte)          │
│ File 4-15     : Rezerve                                             │
│ File 16-4015  : Resim Kayıtları (Kullanıcı resimleri)              │
│ File 4016-4031: Hata Kayıtları                                      │
│ File 4032-4095: Online Resim (Scratch alanı)                        │
│                                                                      │
│ UYARI: File 0-15 arasına resim yazılamaz!                          │
└──────────────────────────────────────────────────────────────────────┘
```

**Features:**
- Erase files by File No
- View memory map structure
- Flash organization info

---

## Color Scheme & Style

- **Background**: Standard Windows Forms gray
- **GroupBoxes**: 3D border style
- **Status Indicator**: 
  - ● Green (Connected)
  - ● Red (Disconnected)
- **Log Panel**: 
  - Black background
  - Lime green text
  - Consolas 9pt font
- **LED Preview**:
  - Yellow pixels (LED ON)
  - Black pixels (LED OFF)
  - Black background

---

## User Flow Examples

### Upload Image
1. Tab 2 → "Dosya Seç..." → Select BMP
2. Set File No (e.g., 16) and Record No (0)
3. Click "Resmi Yükle"
4. Watch progress bar
5. See confirmation in log

### Create Animation
1. Tab 3 → Right panel
2. Add steps using 5 group boxes
3. View in DataGridView
4. Arrange with up/down buttons
5. Click "Cihaza Yükle"
6. Animation saved to File 3

### Configure Device
1. Tab 1 → Enter device IP/Port
2. Set panel dimensions
3. Choose work mode
4. Click respective "Yaz" buttons
5. Confirm with "Oku" buttons

---

## Technical Implementation Highlights

- **Async/Await**: All Modbus operations non-blocking
- **Error Handling**: Try-catch with user-friendly messages
- **Logging**: Timestamped operations in real-time
- **Validation**: Input ranges enforced with NumericUpDown
- **Progress**: Visual feedback for long operations
- **Modular**: Clean separation (Models/Services/UI)

---

## System Requirements

- **OS**: Windows 7 or later
- **Runtime**: .NET 6.0 Runtime
- **Network**: TCP/IP access to VMS device
- **Display**: 1280×768 or higher recommended

---

This UI provides a professional, intuitive interface for complete VMS control!