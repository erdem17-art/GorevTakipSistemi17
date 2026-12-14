using GorevTakipSistemi.Hatalar;
using GorevTakipSistemi.Modeller;
using GorevTakipSistemi.Servisler;

Console.OutputEncoding = System.Text.Encoding.UTF8;

const string VeriDosyasi = "veriler.json";

Proje proje;
var yuklenenProje = ProjeDeposu.JsonYukle(VeriDosyasi);
if (yuklenenProje != null)
{
    proje = yuklenenProje;
    Console.WriteLine($"'{VeriDosyasi}' dosyasından kayıtlı veriler yüklendi.");
}
else
{
    proje = new Proje("Çekirdek Platform Geliştirme");
    proje.OrnekVerileriYukle();
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"=== {proje.Ad} - Görev ve Proje Takip ===");
    Console.WriteLine("1. Kişi ekle (Çalışan)");
    Console.WriteLine("2. Kayıt ekle (Görev / Hata Kaydı / Araştırma)");
    Console.WriteLine("3. Tümünü listele");
    Console.WriteLine("4. Ara (ada veya başlığa göre)");
    Console.WriteLine("5. Ana işlem 1 (Ata)");
    Console.WriteLine("6. Ana işlem 2 (Tamamla)");
    Console.WriteLine("7. Rapor (Geciken iş kalemleri)");
    Console.WriteLine("8. JSON olarak kaydet (veriler.json)");
    Console.WriteLine("0. Çıkış");
    Console.Write("Seçiminiz: ");

    string? secim = Console.ReadLine()?.Trim();

    try
    {
        switch (secim)
        {
            case "1":
                CalisanEkleMenusu(proje);
                break;
            case "2":
                IsKalemiEkleMenusu(proje);
                break;
            case "3":
                TumunuListele(proje);
                break;
            case "4":
                AramaMenusu(proje);
                break;
            case "5":
                IsAtaMenusu(proje);
                break;
            case "6":
                IsTamamlaMenusu(proje);
                break;
            case "7":
                GecikenlerRaporu(proje);
                break;
            case "8":
                ProjeDeposu.JsonKaydet(proje, VeriDosyasi);
                Console.WriteLine($"Veriler '{VeriDosyasi}' dosyasına başarıyla kaydedildi.");
                break;
            case "0":
                Console.WriteLine("Çıkış yapılıyor...");
                return;
            default:
                Console.WriteLine("Geçersiz menü seçimi. Lütfen 0-8 arasında bir değer girin.");
                break;
        }
    }
    catch (GecersizIslemException ex)
    {
        Console.WriteLine($"[İşlem Hatası]: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Beklenmeyen Hata]: {ex.Message}");
    }
}

static void CalisanEkleMenusu(Proje proje)
{
    Console.Write("Ad Soyad: ");
    string adSoyad = Console.ReadLine() ?? string.Empty;

    Console.Write("Unvan: ");
    string unvan = Console.ReadLine() ?? string.Empty;

    var calisan = proje.CalisanEkle(adSoyad, unvan);
    Console.WriteLine($"Çalışan eklendi: {calisan}");
}

static void IsKalemiEkleMenusu(Proje proje)
{
    Console.WriteLine("İş türü seçin: 1) Görev  2) Hata Kaydı  3) Araştırma");
    Console.Write("Tür: ");
    string? tur = Console.ReadLine()?.Trim();

    Console.Write("Başlık: ");
    string baslik = Console.ReadLine() ?? string.Empty;

    Console.Write("Açıklama: ");
    string aciklama = Console.ReadLine() ?? string.Empty;

    IsKalemi yeniIs = tur switch
    {
        "1" => new Gorev(baslik, aciklama, TamSayiOku("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ")),
        "2" => new HataKaydi(baslik, aciklama, EvetHayirOku("Kritik mi? (e/h): ")),
        "3" => new Arastirma(baslik, aciklama, MetinOku("Araştırma konusu: ")),
        _ => throw new GecersizIslemException("Geçersiz iş türü seçildi.")
    };

    proje.IsKalemiEkle(yeniIs);
    Console.WriteLine($"İş kalemi eklendi: {yeniIs}");
}

static void TumunuListele(Proje proje)
{
    Console.WriteLine("\n--- Çalışanlar ---");
    if (proje.Calisanlar.Count == 0)
        Console.WriteLine("Kayıtlı çalışan yok.");
    else
        foreach (var c in proje.Calisanlar)
            Console.WriteLine(c);

    Console.WriteLine("\n--- İş Kalemleri ---");
    List<IsKalemi> tumIsler = proje.IsKalemleri.ToList();
    if (tumIsler.Count == 0)
        Console.WriteLine("Kayıtlı iş kalemi yok.");
    else
        foreach (var isKalemi in tumIsler)
            Console.WriteLine(isKalemi);
}

static void AramaMenusu(Proje proje)
{
    Console.Write("Aranacak kelime (ad, unvan veya başlık): ");
    string kelime = Console.ReadLine() ?? string.Empty;

    var (bulunanCalisanlar, bulunanIsler) = proje.Ara(kelime);

    Console.WriteLine("\n--- Eşleşen Çalışanlar ---");
    if (bulunanCalisanlar.Count == 0)
        Console.WriteLine("Eşleşen çalışan bulunamadı.");
    else
        foreach (var c in bulunanCalisanlar)
            Console.WriteLine(c);

    Console.WriteLine("\n--- Eşleşen İş Kalemleri ---");
    if (bulunanIsler.Count == 0)
        Console.WriteLine("Eşleşen iş kalemi bulunamadı.");
    else
        foreach (var i in bulunanIsler)
            Console.WriteLine(i);
}

static void IsAtaMenusu(Proje proje)
{
    int isId = TamSayiOku("Atanacak İş ID: ");
    int calisanId = TamSayiOku("Hedef Çalışan ID: ");

    proje.Ata(isId, calisanId);
    Console.WriteLine($"#{isId} numaralı iş, #{calisanId} numaralı çalışana atandı.");
}

static void IsTamamlaMenusu(Proje proje)
{
    int isId = TamSayiOku("Tamamlanacak İş ID: ");

    proje.Tamamla(isId);
    Console.WriteLine($"#{isId} numaralı iş tamamlandı olarak işaretlendi.");
}

static void GecikenlerRaporu(Proje proje)
{
    var gecikenler = proje.GecikenleriGetir();
    Console.WriteLine("\n--- Geciken İş Kalemleri Raporu ---");

    if (gecikenler.Count == 0)
    {
        Console.WriteLine("Geciken iş kalemi bulunmamaktadır.");
        return;
    }

    foreach (var isKalemi in gecikenler)
    {
        string atananAd = isKalemi.AtananCalisan?.AdSoyad ?? "Atanmadı";
        Console.WriteLine($"Tür: {isKalemi.GetType().Name} | Başlık: {isKalemi.Baslik} | Son Tarih: {isKalemi.SonTarih:dd.MM.yyyy} | Atanan: {atananAd}");
    }
}

static int TamSayiOku(string istem)
{
    while (true)
    {
        Console.Write(istem);
        string? girdi = Console.ReadLine();
        if (int.TryParse(girdi, out int deger))
            return deger;

        Console.WriteLine("Lütfen geçerli bir tam sayı girin.");
    }
}

static string MetinOku(string istem)
{
    Console.Write(istem);
    return Console.ReadLine() ?? string.Empty;
}

static bool EvetHayirOku(string istem)
{
    while (true)
    {
        Console.Write(istem);
        string? girdi = Console.ReadLine()?.Trim().ToLowerInvariant();
        if (girdi is "e" or "evet")
            return true;
        if (girdi is "h" or "hayir" or "hayır")
            return false;

        Console.WriteLine("Lütfen 'e' veya 'h' girin.");
    }
}