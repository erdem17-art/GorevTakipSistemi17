namespace GorevTakipSistemi.Modeller;

public class HataKaydi : IsKalemi
{
    private bool _kritikMi;

    public HataKaydi(string baslik, string aciklama, bool kritikMi, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        _kritikMi = kritikMi;
    }

    public bool KritikMi
    {
        get => _kritikMi;
        set => _kritikMi = value;
    }

    public override int TeslimSuresiGun()
    {
        return _kritikMi ? 1 : 3;
    }

    public override string ToString()
    {
        string kritikEtiket = _kritikMi ? "Kritik" : "Normal";
        return $"{base.ToString()} | Seviye: {kritikEtiket} | Süre: {TeslimSuresiGun()} gün";
    }
}