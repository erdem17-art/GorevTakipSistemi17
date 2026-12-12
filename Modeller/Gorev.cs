using GorevTakipSistemi.Hatalar;

namespace GorevTakipSistemi.Modeller;

public class Gorev : IsKalemi
{
    private int _oncelik;

    public Gorev(string baslik, string aciklama, int oncelik, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        Oncelik = oncelik;
    }

    public int Oncelik
    {
        get => _oncelik;
        set
        {
            if (value < 1 || value > 3)
                throw new GecersizIslemException("Öncelik değeri 1 (Düşük), 2 (Orta) veya 3 (Yüksek) olmalıdır.");
            _oncelik = value;
        }
    }

    public override int TeslimSuresiGun()
    {
        return _oncelik switch
        {
            3 => 3,
            2 => 7,
            1 => 14,
            _ => 14
        };
    }

    public override string ToString()
    {
        return $"{base.ToString()} | Öncelik: {Oncelik} | Süre: {TeslimSuresiGun()} gün";
    }
}