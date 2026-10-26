# MonsterASP.NET'te Yayınlama

Uygulama ASP.NET Core (.NET 10) + SQL Server kullandığı için Vercel'de çalışmaz. MonsterASP.NET'in ücretsiz planı ikisini de destekler; site `projeadi.runasp.net` gibi bir adreste yayınlanır.

Canlı site **boş veritabanıyla** başlar: ilk açılışta tablolar ve admin hesabı otomatik oluşur, kayıtlar admin panelinden girilir.

## 1. Hesap, site ve veritabanı

1. [monsterasp.net](https://www.monsterasp.net) adresinde ücretsiz hesap açın (kredi kartı istemez).
2. Kontrol panelinde yeni bir **web sitesi** oluşturun. Adresi not edin (`....runasp.net`).
3. Panelde **Databases** bölümünden yeni bir **MSSQL** veritabanı oluşturun. Panelin gösterdiği bilgileri (sunucu, veritabanı adı, kullanıcı adı, şifre) not edin.

## Kolay yol: `yayinla.ps1`

2. ve 3. adımları tek komutla yapar. Veritabanı ve FTP bilgilerini, şifreleri ve canlı admin şifresini terminalde sorar; ayar dosyasını doldurur, sunucudaki varsayılan "Your site is ready" sayfasını (onayınızla) siler ve `yayin` klasörünü FTP ile yükler. Şifreler yalnızca `appsettings.Production.json` dosyasına yazılır, başka yere kaydedilmez.

Proje kökünde çalıştırın:

```bash
powershell -ExecutionPolicy Bypass -File .\yayinla.ps1
```

Sonraki güncellemelerde ayarlar zaten doluysa yalnızca yüklemek için `-AyarlariAtla` ekleyin. Betik çalışmazsa aşağıdaki elle yapılan adımları izleyin.

## 2. Yayın ayarları

`yayin` klasöründeki `appsettings.Production.json` dosyasını açıp iki yer tutucuyu doldurun:

```json
"Varsayilan": "Server=SUNUCU;Database=VERITABANI;User Id=KULLANICI;Password=SIFRE;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

- `SUNUCU`, `VERITABANI`, `KULLANICI`, `SIFRE` yerine paneldeki bilgileri yazın. Panel hazır bir bağlantı adresi veriyorsa onu kullanın; sonunda yoksa `TrustServerCertificate=True;MultipleActiveResultSets=true` ekleyin.
- `"Sifre": "BURAYA_GUCLU_SIFRE"` yerine canlı admin şifresini yazın. **Şifre en az 6 karakter olmalı, en az bir küçük harf ve bir rakam içermeli**; aksi halde admin hesabı oluşamaz ve site açılmaz.

Aynı değerleri `OgrenciDanismanlik/appsettings.Production.json` dosyasına da yazarsanız sonraki yayın paketlerinde yeniden doldurmanız gerekmez. Bu dosya git'e girmez.

## 3. Dosyaları yükleme

**FTP ile (FileZilla):**
1. Panelde FTP bilgilerini (sunucu, kullanıcı, şifre) bulun ve FileZilla ile bağlanın.
2. Sitenin kök klasörüne (genelde `wwwroot`) `yayin` klasörünün **içindekileri** yükleyin (klasörün kendisini değil).

**Panelin dosya yöneticisiyle:** `yayin.zip` dosyasını sitenin kök klasörüne yükleyip orada açın. Zip içindeki `appsettings.Production.json` yer tutucuyla gelir; açtıktan sonra dosya yöneticisinde düzenleyin.

## 4. İlk açılış

Site adresini açın. İlk açılış birkaç saniye sürebilir (tablolar ve admin hesabı oluşturulur). `admin@selcuk.edu.tr` ve 2. adımda yazdığınız şifreyle giriş yapın.

## Sorun giderme

- **HTTP 500.30 / "An error occurred while starting the application":** Genelde bağlantı adresi veya admin şifresi hatalıdır. Hatayı görmek için sunucudaki `web.config` içinde `stdoutLogEnabled="false"` değerini `"true"` yapın, siteyi yeniden açın ve `logs` klasöründeki dosyayı okuyun. Sorunu çözdükten sonra tekrar `"false"` yapın.
- **Uzun süre ziyaret edilmeyen site yavaş açılır:** Ücretsiz planda uygulama uykuya geçer; ilk istek birkaç saniye sürer.

## Güncelleme

Kodda değişiklik yaptıktan sonra yeni paketi üretin:

```bash
dotnet publish OgrenciDanismanlik -c Release -o yayin
```

Sonra `powershell -ExecutionPolicy Bypass -File .\yayinla.ps1 -AyarlariAtla` ile yükleyin (betik yükleme sırasında siteyi kısa süre bakım moduna alır) ya da değişen dosyaları elle yükleyin. **Sunucudaki `appsettings.Production.json` dosyasının üzerine yer tutuculu bir kopya yazmayın.** Yeni migration'lar uygulama açılırken otomatik çalışır.

Eski Vercel projesi artık kullanılmıyor; Vercel panelinden silebilirsiniz.
