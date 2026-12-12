using GorevTakipSistemi.Arayuzler;
using GorevTakipSistemi.Hatalar;

namespace GorevTakipSistemi.Modeller;

public class Calisan : IAranabilir
{
    private static int _sayac = 0;

    private int _id;
    private string _adSoyad = string.Empty;
    private string _unvan = string.Empty;
    private readonly List<IsKalemi> _atananIsler = new();

    public Calisan(string adSoyad, string unvan)
    {
        _id = ++_sayac;
        AdSoyad = adSoyad;
        Unvan = unvan;
    }

    public int Id => _id;

    public string AdSoyad
    {
        get => _adSoyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Çalışan adı soyadı boş olamaz.");
            _adSoyad = value.Trim();
        }
    }

    public string Unvan
    {
        get => _unvan;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Çalışan unvanı boş olamaz.");
            _unvan = value.Trim();
        }
    }

    public IReadOnlyList<IsKalemi> AtananIsler => _atananIsler.AsReadOnly();

    internal void IsEkle(IsKalemi isKalemi)
    {
        if (!_atananIsler.Contains(isKalemi))
            _atananIsler.Add(isKalemi);
    }

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return false;

        string aranan = metin.Trim();
        return _adSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase)
            || _unvan.Contains(aranan, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        int aktifIsSayisi = _atananIsler.Count(i => i.Durum != IsDurumu.Tamamlandi);
        return $"[Çalışan #{Id}] {AdSoyad} ({Unvan}) | Toplam Atanan: {_atananIsler.Count} | Aktif: {aktifIsSayisi}";
    }
}