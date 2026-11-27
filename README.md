# Flappy Bird

Windows Forms üzerinde zaman tabanlı hareket, yer çekimi, çarpışma ve skor yönetimi kullanan masaüstü oyunu.

**Ders:** YMH 219 - Nesne Tabanlı Programlama  
**Öğrenci:** Efecan Önal  
**Öğrenci numarası:** 250541093

## Teknolojiler

C# · .NET 10 · Windows Forms · Windows x64

Harici NuGet paketi gerektirmez.

## Kurulum ve çalıştırma

Windows 10/11 x64 ve .NET 10 SDK gerekir. Visual Studio kullanacaksan .NET 10 destekleyen bir sürümde **.NET masaüstü geliştirme** iş yükü kurulu olmalı.

```powershell
git clone https://github.com/efecan10/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet restore
dotnet build -c Release
dotnet run --project src/FlappyBird/FlappyBird.csproj -c Release
```

Visual Studio'da `YMH219-FlappyBird.sln` dosyasını aç; `FlappyBird` projesini başlangıç projesi seç ve F5 ile çalıştır. NuGet sürümleri `packages.lock.json` içinde sabitlenmiştir. `bin/`, `obj/` ve `.vs/` depoya dahil edilmez.

## Temel özellikler

- SPACE ile yükselme ve yer çekimi
- Sağdan sola ilerleyen, yeniden konumlanan üç engel
- Engel/zemin çarpışmasında Game Over
- Engel başına tek skor artışı
- R ile yeniden başlatma; P ile duraklatma
- Pencere odağı kaybolduğunda otomatik duraklatma
- Artan hız ve yerel dosyada en yüksek skor

## Kullanım

1. Uygulamayı aç; SPACE ile oyunu başlat.
2. SPACE tuşuna tekrar tekrar basarak boşluklardan geç.
3. P ile duraklat/devam et; R veya Yeni oyun ile sıfırla.

## Nesne tabanlı tasarım

| Sınıf | Sorumluluk |
|---|---|
| `GameEngine` | Oyunun durumu, fizik, çarpışma, skor ve engel döngüsü. |
| `Bird / Obstacle` | Oyuncu ve engellerin konum/hareket verileri. |
| `GameCanvas` | Oyun dünyasını çift tamponlu çizimle gösterir. |
| `MainForm` | Timer, klavye olayları ve rekor dosyasını yönetir. |
| `StudioForm / Ui` | Ortak görünüm, durum bildirimi ve arayüz yardımcıları. |
| `SelfTests` | Donanıma bağlı olmayan temel davranışların doğrulanması. |

## Ekran görüntüleri

Gerçek Windows Forms arayüzünden uygulamanın ekran görüntüsü modu ile alınmıştır.

![Ana ekran](docs/screen-1.png)

![İkinci durum](docs/screen-2.png)

## Doğrulama

```powershell
powershell -ExecutionPolicy Bypass -File scripts/verify.ps1
```

Betik Release derlemesini ve `--self-test` kontrollerini çalıştırır. Sonuç `test-results.txt` dosyasına yazılır; başarısızlıkta sıfırdan farklı çıkış kodu döner. Doğrulama kapsamı ve ortamı [test raporunda](docs/TEST-REPORT.md) açıklanmıştır.

### Elle kontrol listesi

- [ ] SPACE ile yüksel, tuşu bırakınca düşüşü gözle.
- [ ] Bir engeli geç ve skorun yalnız bir kez arttığını gör.
- [ ] Engele ve zemine çarparak Game Over durumlarını dene.
- [ ] R ile skor ve konumların sıfırlandığını doğrula.
- [ ] P ile duraklat, pencere dışına geç ve oyunun durakladığını gör.

## Bilinen sınırlamalar / geliştirme notları

Oyun dünyası sabit 1000×510 koordinatından pencereye ölçeklenir. Rekor %LOCALAPPDATA%/YMH219/flappy-record.txt altında tutulur. Oyun çizimleri kodla oluşturulur; dış görsel gerektirmez.

Kaynak kodda yorum satırı kullanılmamıştır. İşleyiş açıklamaları bu README ve [kod anlatım notlarında](docs/CODE-WALKTHROUGH.md) yer alır.

## Geliştirme geçmişi

Commitler çözüm iskeleti, temel işlevler, düzeltmeler ve teslim belgeleri aşamalarında oluşturulmuştur. Commit zamanları gerçek geliştirme zamanlarıdır.
