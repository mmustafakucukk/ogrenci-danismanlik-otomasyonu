# Öğrenci Danışmanlık Otomasyonu

Danışmanların öğrenci bilgilerini, ders/not kayıtlarını ve görüşme notlarını tuttuğu web uygulaması.

**Teknoloji:** ASP.NET Core MVC (.NET 10), Entity Framework Core, SQL Server, ASP.NET Core Identity, Bootstrap 5

## Roller

| Rol | Yapabildikleri |
|---|---|
| Admin | Danışman, öğrenci ve ders tanımlar; öğrenciyi danışmana atar; tüm öğrencileri görür. |
| Danışman | Yalnızca kendi öğrencilerini görür; bilgilerini günceller, ders/not girer, görüşme notu tutar. |
| Öğrenci | Kendi bilgilerini, derslerini, GANO'sunu ve görüşme notlarını salt okunur görür. |

Kayıt sayfası yoktur; hesapları admin açar.

## Çalıştırma

Gerekenler: .NET 10 SDK ve SQL Server Express (`.\SQLEXPRESS`).

```bash
dotnet tool restore
dotnet run --project OgrenciDanismanlik
```

Uygulama ilk açılışta veritabanını (`OgrenciDanismanlikOtomasyonuDb`) oluşturur, rolleri ve ilk admin hesabını ekler:

- E-posta: `admin@selcuk.edu.tr`
- Şifre: `Admin123!`

Bu bilgiler `OgrenciDanismanlik/appsettings.json` içindeki `VarsayilanAdmin` bölümünden değiştirilebilir. İlk girişten sonra şifreyi sağ üstteki menüden değiştirin.

Şifre kuralı: en az 6 karakter, en az bir küçük harf ve bir rakam.

**Yayınlama:** İnternette yayınlama adımları için [YAYINLAMA.md](YAYINLAMA.md) dosyasına bakın (MonsterASP.NET).

**Giriş ve e-postalar:** Öğrenciler öğrenci numarasıyla giriş yapar; e-postaları numaradan otomatik oluşur (`ogrNo@ogr.selcuk.edu.tr`) ve elle değiştirilemez. Admin ve danışmanlar `@selcuk.edu.tr` uzantılı e-postalarıyla giriş yapar.

**"Uygulama Denetimi ilkesi bu dosyayı engelledi" hatası:** Windows'ta Smart App Control açıksa, derlenen DLL bazen engellenebiliyor. Release modunda çalıştırmak farklı bir DLL ürettiği için genelde sorunu çözer:

```bash
dotnet run --project OgrenciDanismanlik -c Release
```

## Tema

Arayüz Konya Selçuk Üniversitesi için açık temalı olarak tasarlandı.

- Lacivert `#1C458B`: selcuk.edu.tr tema rengi. Sarı `#FCC917`: resmi amblemden ölçüldü. Sarı yalnızca vurgu olarak kullanılır.
- Logo: `wwwroot/img/selcuk-logo.png`, selcuk.edu.tr Görsel Kimlik > Standartlar sayfasındaki resmi PNG. `selcuk-amblem.png` ve `favicon.png` bundan kırpıldı.
- Başlıklarda logodaki serif harflere uyumlu Cinzel, metinlerde Inter kullanılır.
- Figma tasarım dosyası (renk değişkenleri, yazı stilleri, bileşenler, 3 ekran): https://www.figma.com/design/ADJ4JOakmE4nm59rBwUPix

## Proje yapısı

```
OgrenciDanismanlik/
  Controllers/   Account, Home, Admin, AdminDanisman, AdminOgrenci, Ders, Danisman, Gorusme, OgrenciPanel
  Data/          AppDbContext, SeedData (rol + admin)
  Models/        Ogrenci, Danisman, Ders, OgrenciDers, Gorusme, Kullanici, form modelleri
  Services/      GanoHesaplayici, HesapServisi, Türkçe Identity hata mesajları
  Views/         Razor sayfaları; Shared/_OgrenciDetay danışman ve öğrenci ekranında ortak
  Migrations/
```

## Notlar

- GANO, notu girilmiş derslerin AKTS ağırlıklı ortalamasıdır (AA=4.0, BA=3.5 … FF=0.0). Notu boş bırakılan ders "devam ediyor" sayılır ve ortalamaya katılmaz.
- Danışman silinince öğrencileri danışmansız kalır, görüşme kayıtları korunur.
- Öğrenci silinince dersleri ve görüşme kayıtları da silinir.
- Model değişikliğinden sonra: `dotnet ef migrations add <Ad> --project OgrenciDanismanlik`
