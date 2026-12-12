using GorevTakipSistemi.Arayuzler;
using GorevTakipSistemi.Hatalar;

namespace GorevTakipSistemi.Modeller;

public abstract class IsKalemi : IAranabilir
{
    private static int _sayac = 0;

    private int _id;
    private string _baslik = string.Empty;
    private string _aciklama = string.Empty;
    private DateTime _olusturmaTarihi;
    private IsDurumu _durum;
    private Calisan? _atananCalisan;

    protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
    {
        _id = ++_sayac;
        Baslik = baslik;
        Aciklama = aciklama;
        _olusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
        _durum = IsDurumu.Yapilacak;
    }

    public int Id => _id;

    public string Baslik
    {
        get => _baslik;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("İş kalemi başlığı boş olamaz.");
            _baslik = value.Trim();
        }
    }

    public string Aciklama
    {
        get => _aciklama;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("İş kalemi açıklaması boş olamaz.");
            _aciklama = value.Trim();
        }
    }

    public DateTime OlusturmaTarihi => _olusturmaTarihi;

    public IsDurumu Durum
    {
        get => _durum;
        protected set => _durum = value;
    }

    public Calisan? AtananCalisan
    {
        get => _atananCalisan;
        protected set => _atananCalisan = value;
    }

    public DateTime SonTarih => _olusturmaTarihi.AddDays(TeslimSuresiGun());

    public abstract int TeslimSuresiGun();

    public bool GeciktiMi()
    {
        return Durum != IsDurumu.Tamamlandi && DateTime.Now > SonTarih;
    }

    internal void Ata(Calisan calisan)
    {
        if (Durum == IsDurumu.Tamamlandi)
            throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");

        AtananCalisan = calisan;
        Durum = IsDurumu.DevamEdiyor;
        calisan.IsEkle(this);
    }

    internal void Tamamla()
    {
        if (AtananCalisan == null)
            throw new GecersizIslemException("Atanmamış bir iş tamamlanamaz.");

        if (Durum == IsDurumu.Tamamlandi)
            throw new GecersizIslemException("Bu iş zaten tamamlanmış.");

        Durum = IsDurumu.Tamamlandi;
    }

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return false;

        string aranan = metin.Trim();
        return _baslik.Contains(aranan, StringComparison.OrdinalIgnoreCase)
            || _aciklama.Contains(aranan, StringComparison.OrdinalIgnoreCase)
            || (_atananCalisan != null && _atananCalisan.AdSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase));
    }

    public override string ToString()
    {
        string atananBilgi = AtananCalisan != null ? AtananCalisan.AdSoyad : "Atanmadı";
        string gecikmeBilgi = GeciktiMi() ? " [GECİKMİŞ]" : string.Empty;
        return $"[#{Id}] {Baslik} | Tür: {GetType().Name} | Durum: {Durum} | Son Tarih: {SonTarih:dd.MM.yyyy} | Atanan: {atananBilgi}{gecikmeBilgi}";
    }
}