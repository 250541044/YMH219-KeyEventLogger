# YMH219-KeyEventLogger — Eğitsel Klavye Olay Kaydedici ⌨️

**Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi 2: Key Event Logger (Eğitsel Keylogger)**

Windows Forms'ta klavye olaylarının (**KeyDown**, **KeyUp**, **KeyPress**) nasıl yakalandığını ve işlendiğini
gösteren eğitsel bir uygulamadır. Uygulama **yalnızca kendi penceresi aktifken** basılan tuşları, tuş adı, tuş kodu,
değiştirici tuşlar ve milisaniye hassasiyetinde zaman bilgisiyle listeler; kullanıcı isterse kayıtları yerel bir
`.txt` dosyasına kaydeder.

> ⚠️ **Kapsam ve güvenlik sınırı:** Bu uygulama gerçek bir sistem keylogger'ı **değildir**.
> Global klavye kancası (hook) kullanılmaz, arka planda/gizli çalışmaz, Windows ile otomatik başlamaz,
> başka uygulamalardan veri toplamaz ve hiçbir veriyi ağ üzerinden göndermez. Parola alanına yazılanlar kaydedilmez.

---

## Ekran Görüntüleri

**Kayıt açıkken** — yanıp sönen kırmızı gösterge, renkli olay listesi ve canlı istatistikler:

![Kayıt açık](docs/screenshots/01-kayit-acik.png)

**Kayıt durdurulmuş ve tarih/saat filtresi uygulanmış** hali:

![Kayıt durduruldu ve filtre](docs/screenshots/02-kayit-durduruldu-filtre.png)

---

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# 12 / .NET 8 (`net8.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Form, buton, ListBox, DateTimePicker, Timer, StatusStrip |
| `KeyPreview`, `KeyDown`, `KeyUp`, `KeyPress` | Klavye olaylarının form düzeyinde yakalanması |
| `StreamWriter` (System.IO) | Kayıtların UTF-8 `.txt` dosyasına yazılması |
| `DateTime` | Olay zaman damgası (`yyyy-MM-dd HH:mm:ss.fff`) |
| NuGet paketi | **Yok** — yalnızca .NET'in kendi kütüphaneleri kullanıldı |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download) veya daha yenisi
(Visual Studio 2022 17.8+ ya da Visual Studio 2026).

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/250541044/YMH219-KeyEventLogger.git`
2. `YMH219-KeyEventLogger.sln` dosyasını açın.
3. `F5` ile çalıştırın.

**Komut satırı ile:**
```bash
git clone https://github.com/250541044/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run --project KeyEventLogger
```

**Kullanım:** `▶ Başlat` butonuna basın, "Deneme Alanı"na yazı yazın; olaylar ortadaki listeye eklenir.
`■ Durdur` ile kaydı durdurun, `Kaydet (.txt)` ile dosyaya kaydedin, `Temizle` ile listeyi boşaltın.

## Uygulamanın Temel Özellikleri

**Asgari gereksinimler**
- ✅ Pencere aktifken basılan tuşun **adı ve zaman bilgisi** ListBox üzerinde gösterilir
  (olay türüne göre renklendirilmiş, sahibi tarafından çizilen — *owner-draw* — liste).
- ✅ **Başlat** ve **Durdur** butonları ile kayıt durumu kontrol edilir (o anki duruma göre biri pasif olur).
- ✅ **Temizle** butonu ekrandaki kayıtları siler (kaydedilmemiş kayıt varsa onay ister).
- ✅ **Kaydet (.txt)** butonu ile kayıtlar kullanıcının seçtiği `.txt` dosyasına yazılır (`SaveFileDialog` + `StreamWriter`).
- ✅ **Açık kayıt göstergesi:** yanıp sönen kırmızı daire, "KAYIT AÇIK / KAYIT KAPALI" yazısı ve pencere başlığı.

**İsteğe bağlı geliştirmeler**
- ⭐ **İstatistikler:** toplam tuş basımı, toplam olay, kayıt süresi, dakikadaki tuş sayısı ve
  **en sık kullanılan 10 tuş** (çubuk grafikli liste).
- ⭐ **Tarih/saat aralığına göre filtreleme** (`DateTimePicker` ile başlangıç–bitiş seçimi).

**Ek özellikler**
- Hangi olay türlerinin (KeyDown / KeyUp / KeyPress) kaydedileceği seçilebilir.
- **Parola alanı koruması:** odak bir parola kutusundayken hiçbir tuş kaydedilmez.
- **Pencere odak göstergesi:** pencere arka plana geçtiğinde "hiçbir tuş yakalanmıyor" uyarısı gösterilir.
- Türkçe Q klavyedeki `Ğ Ü Ş İ Ö Ç` tuşları, klavye düzeninden okunarak doğru adla gösterilir.
- Kaydedilmemiş kayıt varken pencere kapatılırsa kaydetme önerilir.
- Dosya hataları (`IOException`, `UnauthorizedAccessException`) yakalanır ve kullanıcıya mesajla bildirilir.

### Kayıt dosyası örneği

```text
==================================================================
 Key Event Logger - Klavye Olay Kayıtları (YMH219 Eğitsel Uygulama)
==================================================================
 Oluşturulma zamanı : 2026-11-29 22:20:37.220
 Kayıt sayısı       : 9
 Filtre             : Yok (tüm kayıtlar)
------------------------------------------------------------------
[2026-11-29 22:16:42.211] KeyDown  | Tuş: A              | Kod:  65 | Değiştirici: -
[2026-11-29 22:16:42.217] KeyPress | Tuş: 'a'            | Kod:  97 | Değiştirici: -
[2026-11-29 22:16:42.219] KeyUp    | Tuş: A              | Kod:  65 | Değiştirici: -
```

## Proje Yapısı ve Sınıf Tasarımı

```
YMH219-KeyEventLogger/
├── YMH219-KeyEventLogger.sln
├── KeyEventLogger/
│   ├── Program.cs
│   ├── MainForm.cs / .Designer.cs   # Arayüz ve olay yönetimi
│   ├── Models/
│   │   ├── KeyEventKind.cs          # KeyDown / KeyUp / KeyPress (enum)
│   │   ├── KeyLogEntry.cs           # Tek olay kaydı (immutable record)
│   │   ├── KeyNameFormatter.cs      # Tuş kodu → okunabilir ad
│   │   └── NativeMethods.cs         # MapVirtualKey (yalnızca tuş adı için)
│   └── Services/
│       ├── KeyEventRecorder.cs      # Kayıt durumu, liste, istatistik, filtre
│       └── LogFileService.cs        # .txt dosyasına yazma
└── docs/screenshots/
```

```mermaid
classDiagram
    class KeyLogEntry {
        <<record>>
        +DateTime Timestamp
        +KeyEventKind Kind
        +string KeyName
        +int KeyCode
        +string Modifiers
        +FromKeyEvent()$
        +FromKeyPress()$
        +ToLogLine()
    }
    class KeyEventRecorder {
        +bool IsRecording
        +IReadOnlyList~KeyLogEntry~ Entries
        +int TotalKeyPresses
        +Start()
        +Stop()
        +Record(entry) bool
        +Clear()
        +GetTopKeys(n)
        +Filter(from, to)
        +event EntryRecorded
    }
    class LogFileService {
        <<static>>
        +Save(path, entries)$
    }
    MainForm --> KeyEventRecorder
    MainForm --> LogFileService
    KeyEventRecorder o-- KeyLogEntry
    KeyLogEntry --> KeyNameFormatter
```

**Olay akışı:** Formun `KeyPreview = true` olduğu için odak hangi kontrolde olursa olsun klavye olayları önce
forma gelir → `MainForm_KeyDown/KeyUp/KeyPress` → `TryRecord()` kayıt açık mı, olay türü seçili mi ve parola alanı
odakta mı diye kontrol eder → `KeyEventRecorder.Record()` kaydı ekler ve `EntryRecorded` olayını tetikler →
form listeyi ve istatistikleri günceller.

**Kullanılan OOP kavramları:** kapsülleme (kayıt listesi dışarıya yalnızca `IReadOnlyList` olarak açılır),
sorumlulukların ayrılması (model / servis / arayüz), `record` ile değişmez veri, `enum`, olaylar (`event`),
fabrika metotları (`FromKeyEvent`, `FromKeyPress`), istisna yönetimi.

## Bilinen Sınırlamalar / Geliştirme Notları

- Olaylar yalnızca uygulama penceresi odaktayken yakalanır (bu bilinçli bir güvenlik tercihidir).
- Bir buton veya onay kutusu odaktayken `Tab` ve yön tuşları Windows Forms tarafından odak değiştirmek için
  kullanıldığından (`ProcessDialogKey`) bu tuşlar listeye düşmeyebilir; bu nedenle butonlarda `TabStop = false`
  ayarlanmış ve tıklamadan sonra odak deneme alanına geri verilmiştir.
- Bazı sistem kısayolları (ör. `Alt+Tab`, `Win` tuş kombinasyonları) işletim sistemi tarafından işlendiği için uygulamaya ulaşmaz.
- Kayıtlar bellekte tutulur; çok uzun oturumlarda düzenli olarak dosyaya kaydedilmesi önerilir.

## Öğrenci Bilgileri

| | |
|---|---|
| **Ad Soyad** | Eren Bilge Kocak |
| **Öğrenci No** | 250541044 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
