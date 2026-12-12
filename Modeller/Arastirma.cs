using GorevTakipSistemi.Hatalar;

namespace GorevTakipSistemi.Modeller;

public class Arastirma : IsKalemi
{
    private string _konu = string.Empty;

    public Arastirma(string baslik, string aciklama, string konu, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        Konu = konu;
    }

    public string Konu
    {
        get => _konu;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Araştırma konusu boş olamaz.");
            _konu = value.Trim();
        }
    }

    public override int TeslimSuresiGun()
    {
        return 14;
    }

    public override string ToString()
    {
        return $"{base.ToString()} | Konu: {Konu} | Süre: {TeslimSuresiGun()} gün";
    }
}