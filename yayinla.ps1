# MonsterASP.NET'e yayınlama betiği.
# Bağlantı bilgilerini ve şifreleri bu terminalde sorar; hiçbir yere kaydetmez,
# yalnızca yayin\appsettings.Production.json dosyasına yazar (git'e girmez).
#
# Kullanım (proje kökünde):
#   powershell -ExecutionPolicy Bypass -File .\yayinla.ps1
#   powershell -ExecutionPolicy Bypass -File .\yayinla.ps1 -AyarlariAtla   # ayarlar zaten doluysa yalnızca yükler

param(
    [switch]$AyarlariAtla,
    [switch]$YuklemeyiAtla
)

$ErrorActionPreference = 'Stop'
$kok = $PSScriptRoot
$yayin = Join-Path $kok 'yayin'
$ayarDosyasi = Join-Path $yayin 'appsettings.Production.json'
$kaynakAyarDosyasi = Join-Path $kok 'OgrenciDanismanlik\appsettings.Production.json'

function Sor([string]$soru, [string]$varsayilan = '') {
    $ek = if ($varsayilan) { " [$varsayilan]" } else { '' }
    $cevap = Read-Host "$soru$ek"
    if ([string]::IsNullOrWhiteSpace($cevap)) { return $varsayilan }
    return $cevap.Trim()
}

function GizliSor([string]$soru) {
    $guvenli = Read-Host $soru -AsSecureString
    $bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($guvenli)
    try { return [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr) }
}

# Uygulamadaki şifre kuralı: en az 6 karakter, en az bir küçük harf ve bir rakam.
function SifreUygunMu([string]$sifre) {
    return $sifre.Length -ge 6 -and $sifre -cmatch '[a-zçğıöşü]' -and $sifre -match '\d'
}

function AyarlariYaz {
    Write-Host "`n== 1/2 Veritabanı ve admin ayarları ==" -ForegroundColor Cyan
    Write-Host 'Bilgileri MonsterASP panelinde Veritabanları -> veritabanınız sayfasında bulabilirsiniz.'

    $sunucu = Sor 'Veritabanı sunucusu (Server)'
    $veritabani = Sor 'Veritabanı adı (Database)'
    $kullanici = Sor 'Veritabanı kullanıcısı (User Id)'
    $dbSifre = GizliSor 'Veritabanı şifresi'

    do {
        $adminSifre = GizliSor 'Canlı admin şifresi (en az 6 karakter, küçük harf ve rakam içermeli)'
        $uygun = SifreUygunMu $adminSifre
        if (-not $uygun) { Write-Host 'Şifre kurala uymuyor, tekrar girin.' -ForegroundColor Yellow }
    } while (-not $uygun)

    # Builder özel karakterli şifreleri doğru şekilde tırnaklar.
    $baglanti = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
    $baglanti['Server'] = $sunucu
    $baglanti['Database'] = $veritabani
    $baglanti['User ID'] = $kullanici
    $baglanti['Password'] = $dbSifre
    $baglanti['TrustServerCertificate'] = $true
    $baglanti['MultipleActiveResultSets'] = $true

    $ayarlar = [ordered]@{
        ConnectionStrings = [ordered]@{ Varsayilan = $baglanti.ConnectionString }
        VarsayilanAdmin   = [ordered]@{ Eposta = 'admin@selcuk.edu.tr'; Sifre = $adminSifre }
        Logging           = [ordered]@{ LogLevel = [ordered]@{ Default = 'Warning'; 'Microsoft.Hosting.Lifetime' = 'Information' } }
    }
    $json = $ayarlar | ConvertTo-Json -Depth 5
    $utf8 = New-Object System.Text.UTF8Encoding($false)
    [IO.File]::WriteAllText($ayarDosyasi, $json, $utf8)
    [IO.File]::WriteAllText($kaynakAyarDosyasi, $json, $utf8)
    Write-Host 'Ayarlar yazıldı (yayin\ ve OgrenciDanismanlik\ altındaki appsettings.Production.json).' -ForegroundColor Green
}

$curl = Join-Path $env:SystemRoot 'System32\curl.exe'

# Listeleme ve silme için .NET'in FTP istemcisi yeterli.
function FtpIstegi([string]$adres, [string]$yontem) {
    $istek = [Net.FtpWebRequest]::Create($adres)
    $istek.Method = $yontem
    $istek.Credentials = $script:ftpKimlik
    $istek.EnableSsl = $script:ftpSsl
    $istek.UsePassive = $true
    $istek.UseBinary = $true
    $istek.KeepAlive = $false
    return $istek
}

function FtpSil([string]$uzak) {
    try { (FtpIstegi $uzak ([Net.WebRequestMethods+Ftp]::DeleteFile)).GetResponse().Close() } catch { }
}

function FtpListele([string]$uzak) {
    $yanit = (FtpIstegi $uzak ([Net.WebRequestMethods+Ftp]::ListDirectory)).GetResponse()
    $okuyucu = New-Object IO.StreamReader($yanit.GetResponseStream())
    try { return ($okuyucu.ReadToEnd() -split "`r?`n") | Where-Object { $_ } | ForEach-Object { Split-Path $_ -Leaf } }
    finally { $okuyucu.Close(); $yanit.Close() }
}

# curl yapılandırma dosyasındaki tırnaklı değer.
function CurlDegeri([string]$deger) {
    return '"' + ($deger -replace '\\', '\\' -replace '"', '\"') + '"'
}

function UzakAdres([string]$taban, [string]$goreli) {
    $parcalar = $goreli -split '/' | ForEach-Object { [Uri]::EscapeDataString($_) }
    return "$taban/$($parcalar -join '/')"
}

# Yükleme curl ile yapılır: .NET'in FTP istemcisi şifreli bağlantıda dosya gönderdikten
# sonra veri bağlantısını düzgün kapatmadığı için bazı sunucular aktarımı reddediyor.
# Kimlik bilgileri komut satırına değil, curl'e ayar dosyasıyla verilir.
# $ciftler: @(@(yerelDosya, uzakAdres), ...)
function CurlYukle($ciftler) {
    $ayar = @(
        "user = $(CurlDegeri "$($script:ftpKimlik.UserName):$($script:ftpKimlik.Password)")",
        'ftp-create-dirs', 'ftp-pasv', 'silent', 'show-error', 'fail-early'
    )
    if ($script:ftpSsl) { $ayar += 'ssl-reqd'; $ayar += 'ssl-no-revoke' }
    foreach ($c in $ciftler) {
        $ayar += "upload-file = $(CurlDegeri ($c[0] -replace '\\', '/'))"
        $ayar += "url = $(CurlDegeri $c[1])"
    }

    # Ayarlar BOM'suz geçici bir dosyaya yazılır (PowerShell 5.1 boruya BOM ekliyor) ve hemen silinir.
    $ayarDosyasi = Join-Path $env:TEMP "curl_$([guid]::NewGuid().ToString('N')).txt"
    try {
        [IO.File]::WriteAllText($ayarDosyasi, ($ayar -join "`n"), (New-Object Text.UTF8Encoding($false)))
        $cikti = & $curl -K $ayarDosyasi 2>&1
    }
    finally { Remove-Item $ayarDosyasi -Force -ErrorAction SilentlyContinue }
    if ($LASTEXITCODE -ne 0) { throw "$($cikti -join ' ')".Trim() }
}

function Yukle {
    Write-Host "`n== 2/2 FTP ile yükleme ==" -ForegroundColor Cyan
    Write-Host 'Bilgileri MonsterASP panelinde Web Siteleri -> siteniz -> FTP bölümünde bulabilirsiniz.'

    if (-not (Test-Path $curl)) { throw "curl.exe bulunamadı ($curl). Dosyaları FileZilla ile yükleyin (YAYINLAMA.md)." }

    $sunucu = Sor 'FTP sunucusu (ör. siteXXXX.siteasp.net)'
    $sunucu = $sunucu -replace '^ftps?://', '' -replace '/+$', ''
    $kullanici = Sor 'FTP kullanıcı adı'
    $sifre = GizliSor 'FTP şifresi'
    $klasor = (Sor 'Sitenin kök klasörü' 'wwwroot').Trim('/')

    $script:ftpKimlik = New-Object Net.NetworkCredential($kullanici, $sifre)
    $taban = if ($klasor) { "ftp://$sunucu/$klasor" } else { "ftp://$sunucu" }

    # Önce şifreli (FTPS) bağlantı denenir.
    $script:ftpSsl = $true
    try { $mevcut = @(FtpListele "$taban/") }
    catch {
        Write-Host "Şifreli bağlantı kurulamadı: $($_.Exception.Message)" -ForegroundColor Yellow
        if ((Sor 'Şifresiz FTP ile denensin mi? (e/h)' 'h') -ne 'e') { throw 'Yükleme iptal edildi.' }
        $script:ftpSsl = $false
        $mevcut = @(FtpListele "$taban/")
    }
    Write-Host "Bağlantı tamam. '$klasor' klasöründe şu an: $($mevcut -join ', ')"

    # Yazma denemesi: sorun varsa 249 dosyayla uğraşmadan burada anlaşılsın.
    $deneme = Join-Path $env:TEMP 'yazma_testi.txt'
    [IO.File]::WriteAllText($deneme, 'test')
    try { CurlYukle @(, @($deneme, "$taban/yazma_testi.txt")) }
    catch {
        Write-Host "`nDeneme dosyası yüklenemedi: $_" -ForegroundColor Red
        if ($script:ftpSsl -and (Sor 'Şifresiz FTP ile denensin mi? (e/h)' 'h') -eq 'e') {
            $script:ftpSsl = $false
            CurlYukle @(, @($deneme, "$taban/yazma_testi.txt"))
        }
        else { throw 'Yükleme yapılmadı.' }
    }
    FtpSil "$taban/yazma_testi.txt"
    Write-Host 'Yazma denemesi başarılı.' -ForegroundColor Green

    # Hosting'in varsayılan sayfası uygulamanın önüne geçmesin.
    $varsayilanSayfalar = $mevcut | Where-Object { $_ -match '^(index|default|iisstart)\.html?$' }
    if ($varsayilanSayfalar) {
        if ((Sor "Varsayılan sayfa(lar) silinsin mi: $($varsayilanSayfalar -join ', ')? (e/h)" 'e') -eq 'e') {
            foreach ($s in $varsayilanSayfalar) { FtpSil "$taban/$s" }
        }
    }

    # Yükleme sürerken uygulama durdurulur (çalışan DLL'lerin üzerine yazılabilsin).
    $bakim = Join-Path $env:TEMP 'app_offline.htm'
    [IO.File]::WriteAllText($bakim, '<!doctype html><meta charset="utf-8"><p>Site güncelleniyor, birkaç dakika sonra tekrar deneyin.</p>')
    CurlYukle @(, @($bakim, "$taban/app_offline.htm"))

    $dosyalar = @(Get-ChildItem $yayin -Recurse -File | Where-Object { $_.FullName -notmatch '\\keys\\' })
    # 25'erli gruplar: her grup tek bağlantıda gider, ilerleme de görünür.
    for ($i = 0; $i -lt $dosyalar.Count; $i += 25) {
        $grup = $dosyalar[$i..([Math]::Min($i + 24, $dosyalar.Count - 1))]
        Write-Progress -Activity 'Dosyalar yükleniyor' -Status "$i / $($dosyalar.Count)" -PercentComplete ($i * 100 / $dosyalar.Count)
        $ciftler = @($grup | ForEach-Object {
            , @($_.FullName, (UzakAdres $taban ($_.FullName.Substring($yayin.Length + 1) -replace '\\', '/')))
        })
        try { TekrarlaYukle $ciftler }
        catch {
            # Grup hâlâ olmuyorsa dosyaları tek tek dene.
            Write-Host "Grup yüklenemedi ($i. dosya civarı), dosyalar tek tek deneniyor: $_" -ForegroundColor Yellow
            foreach ($c in $ciftler) {
                try { TekrarlaYukle @(, $c) }
                catch {
                    Write-Host "`nYükleme yarıda kaldı: $($c[1])`n$_" -ForegroundColor Red
                    Write-Host 'Site, yarım sürüm açılmasın diye bakım modunda bırakıldı. Betiği aynı komutla tekrar çalıştırın.' -ForegroundColor Yellow
                    throw 'Yükleme tamamlanmadı.'
                }
            }
        }
    }
    Write-Progress -Activity 'Dosyalar yükleniyor' -Completed
    Write-Host "$($dosyalar.Count) dosya yüklendi." -ForegroundColor Green

    # Bakım sayfası yalnızca yükleme tamamen bittiyse kaldırılır.
    FtpSil "$taban/app_offline.htm"
}

# Windows'un TLS katmanı (Schannel) uzun FTPS aktarımlarında bağlantıyı ara sıra kesiyor
# (ör. SEC_E_CONTEXT_EXPIRED); bu yüzden her yükleme birkaç kez denenir.
function TekrarlaYukle($ciftler, [int]$deneme = 3) {
    for ($n = 1; ; $n++) {
        try { CurlYukle $ciftler; return }
        catch {
            if ($n -ge $deneme) { throw }
            Start-Sleep -Seconds (2 * $n)
        }
    }
}

if (-not (Test-Path (Join-Path $yayin 'OgrenciDanismanlik.dll'))) {
    throw "Yayın paketi bulunamadı. Önce şunu çalıştırın: dotnet publish OgrenciDanismanlik -c Release -o yayin"
}

if (-not $AyarlariAtla) { AyarlariYaz }
elseif ((Get-Content $ayarDosyasi -Raw) -match 'BURAYA_') { throw 'yayin\appsettings.Production.json hâlâ yer tutucu içeriyor; -AyarlariAtla olmadan çalıştırın.' }

if (-not $YuklemeyiAtla) { Yukle }

Write-Host "`nBitti. Siteyi açın; ilk açılış birkaç saniye sürebilir. Giriş: admin@selcuk.edu.tr" -ForegroundColor Green
