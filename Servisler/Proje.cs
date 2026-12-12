using GorevTakipSistemi.Hatalar;
using GorevTakipSistemi.Modeller;

namespace GorevTakipSistemi.Servisler;

public class Proje
{
    private const int MaksimumAktifIsSayisi = 5;

    private string _ad = string.Empty;
    private readonly List<Calisan> _calisanlar = new();
    private readonly List<IsKalemi> _isKalemleri = new();

    public Proje(string ad)
    {
        Ad = ad;
    }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Proje adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public IReadOnlyList<Calisan> Calisanlar => _calisanlar.AsReadOnly();
    public IReadOnlyList<IsKalemi> IsKalemleri => _isKalemleri.AsReadOnly();

    public Calisan CalisanEkle(string adSoyad, string unvan)
    {
        var calisan = new Calisan(adSoyad, unvan);
        _calisanlar.Add(calisan);
        return calisan;
    }

    public IsKalemi IsKalemiEkle(IsKalemi isKalemi)
    {
        if (isKalemi == null)
            throw new GecersizIslemException("Geçerli bir iş kalemi girilmelidir.");

        _isKalemleri.Add(isKalemi);
        return isKalemi;
    }

    public (List<Calisan> Calisanlar, List<IsKalemi> IsKalemleri) Ara(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new GecersizIslemException("Arama metni boş olamaz.");

        var eslesenCalisanlar = _calisanlar.Where(c => c.Eslesir(metin)).ToList();
        var eslesenIsler = _isKalemleri.Where(i => i.Eslesir(metin)).ToList();
        return (eslesenCalisanlar, eslesenIsler);
    }

    public void Ata(int isId, int calisanId)
    {
        var isKalemi = _isKalemleri.FirstOrDefault(i => i.Id == isId)
            ?? throw new GecersizIslemException($"{isId} ID'li bir iş kalemi bulunamadı.");

        var calisan = _calisanlar.FirstOrDefault(c => c.Id == calisanId)
            ?? throw new GecersizIslemException($"{calisanId} ID'li bir çalışan bulunamadı.");

        if (isKalemi.Durum == IsDurumu.Tamamlandi)
            throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");

        int aktifIsSayisi = calisan.AtananIsler.Count(i => i.Durum != IsDurumu.Tamamlandi);
        bool zatenAtanmisMi = isKalemi.AtananCalisan?.Id == calisan.Id && isKalemi.Durum != IsDurumu.Tamamlandi;

        if (!zatenAtanmisMi && aktifIsSayisi >= MaksimumAktifIsSayisi)
            throw new GecersizIslemException($"Bir çalışanın aynı anda en fazla {MaksimumAktifIsSayisi} tamamlanmamış işi olabilir.");

        isKalemi.Ata(calisan);
    }

    public void Tamamla(int isId)
    {
        var isKalemi = _isKalemleri.FirstOrDefault(i => i.Id == isId)
            ?? throw new GecersizIslemException($"{isId} ID'li bir iş kalemi bulunamadı.");

        isKalemi.Tamamla();
    }

    public List<IsKalemi> GecikenleriGetir()
    {
        return _isKalemleri.Where(i => i.GeciktiMi()).ToList();
    }

    public void OrnekVerileriYukle()
    {
        var c1 = CalisanEkle("Ahmet Yılmaz", "Backend Geliştirici");
        var c2 = CalisanEkle("Zeynep Kaya", "QA & Test Mühendisi");
        var c3 = CalisanEkle("Mert Demir", "Yazılım Mimarı");

        var i1 = IsKalemiEkle(new Gorev("API Kimlik Doğrulama", "JWT refresh token akışı eklenecek", 3, DateTime.Now.AddDays(-6)));
        var i2 = IsKalemiEkle(new HataKaydi("Ödeme Ekranı Çökmesi", "Geçersiz kart numarasında null referans hatası", true, DateTime.Now.AddDays(-3)));
        var i3 = IsKalemiEkle(new Arastirma("Önbellek Stratejileri", "Redis ve bellek içi önbellek karşılaştırması", "Performans", DateTime.Now.AddDays(-20)));
        var i4 = IsKalemiEkle(new Gorev("Loglama Altyapısı", "Serilog yapılandırması tamamlanacak", 2));
        var i5 = IsKalemiEkle(new HataKaydi("Filtre Sıralama Hatası", "Tarih filtresi ters çalışıyor", false));

        Ata(i1.Id, c1.Id);
        Ata(i2.Id, c2.Id);
        Ata(i3.Id, c3.Id);
        Ata(i4.Id, c1.Id);
    }
}