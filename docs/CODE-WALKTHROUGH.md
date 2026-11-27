# Kod anlatım notları

## Başlangıç akışı

`Program.Main` Windows Forms altyapısını başlatır. Normal kullanımda `MainForm` gösterilir. `--self-test` işlev kontrollerini; `--screenshots docs` arayüzün iki durumunu üretir. Ekran görüntüsü modu üretim uygulamasının kendi kontrollerini çizer.

## Sorumluluklar

| Sınıf | Görev |
|---|---|
| `GameEngine` | Oyunun durumu, fizik, çarpışma, skor ve engel döngüsü. |
| `Bird / Obstacle` | Oyuncu ve engellerin konum/hareket verileri. |
| `GameCanvas` | Oyun dünyasını çift tamponlu çizimle gösterir. |
| `MainForm` | Timer, klavye olayları ve rekor dosyasını yönetir. |

## Açıklayabilmen gereken noktalar

- Formdaki olayların iş mantığına nasıl aktarıldığını göster.
- Durum alanlarını ve bu alanların hangi metotlarda değiştiğini açıkla.
- Hata yakalama ile kullanıcıya durum mesajı verme arasındaki ilişkiyi göster.
- `IDisposable` kaynakların neden kapatıldığını açıkla.
- `SelfTests.Run` içindeki bir kontrolü çalıştır ve hangi bozulmayı yakaladığını anlat.
- Küçük bir özellik değişikliği yapıp derlemeyi ve ilgili testi yeniden çalıştır.

## Gereksinim eşleştirmesi

- SPACE ile yükselme ve yer çekimi
- Sağdan sola ilerleyen, yeniden konumlanan üç engel
- Engel/zemin çarpışmasında Game Over
- Engel başına tek skor artışı
- R ile yeniden başlatma; P ile duraklatma
- Pencere odağı kaybolduğunda otomatik duraklatma
- Artan hız ve yerel dosyada en yüksek skor

Uygulamayı anlatmadan önce README'deki elle kontrol listesini kendi bilgisayarında uygula.
