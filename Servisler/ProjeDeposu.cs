using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using GorevTakipSistemi.Hatalar;
using GorevTakipSistemi.Modeller;

namespace GorevTakipSistemi.Servisler;

public static class ProjeDeposu
{
    private static readonly JsonSerializerOptions Secenekler = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    public static void JsonKaydet(Proje proje, string dosyaYolu = "veriler.json")
    {
        var paket = new KayitPaketi
        {
            ProjeAdi = proje.Ad,
            Calisanlar = proje.Calisanlar.Select(c => new CalisanKaydi
            {
                Id = c.Id,
                AdSoyad = c.AdSoyad,
                Unvan = c.Unvan
            }).ToList(),
            IsKalemleri = proje.IsKalemleri.Select(i => new IsKalemiKaydi
            {
                Tur = i switch
                {
                    Gorev => "Gorev",
                    HataKaydi => "HataKaydi",
                    Arastirma => "Arastirma",
                    _ => throw new GecersizIslemException("Bilinmeyen iş kalemi türü.")
                },
                Id = i.Id,
                Baslik = i.Baslik,
                Aciklama = i.Aciklama,
                OlusturmaTarihi = i.OlusturmaTarihi,
                Durum = i.Durum,
                AtananCalisanId = i.AtananCalisan?.Id,
                Oncelik = i is Gorev g ? g.Oncelik : null,
                KritikMi = i is HataKaydi h ? h.KritikMi : null,
                Konu = i is Arastirma a ? a.Konu : null
            }).ToList()
        };

        string json = JsonSerializer.Serialize(paket, Secenekler);
        File.WriteAllText(dosyaYolu, json);
    }

    public static Proje? JsonYukle(string dosyaYolu = "veriler.json")
    {
        if (!File.Exists(dosyaYolu))
            return null;

        string json = File.ReadAllText(dosyaYolu);
        var paket = JsonSerializer.Deserialize<KayitPaketi>(json, Secenekler);
        if (paket == null)
            return null;

        var proje = new Proje(paket.ProjeAdi);
        var calisanIdHaritasi = new Dictionary<int, Calisan>();

        foreach (var cKayit in paket.Calisanlar)
        {
            var calisan = proje.CalisanEkle(cKayit.AdSoyad, cKayit.Unvan);
            calisanIdHaritasi[cKayit.Id] = calisan;
        }

        foreach (var iKayit in paket.IsKalemleri)
        {
            IsKalemi isKalemi = iKayit.Tur switch
            {
                "Gorev" => new Gorev(iKayit.Baslik, iKayit.Aciklama, iKayit.Oncelik ?? 2, iKayit.OlusturmaTarihi),
                "HataKaydi" => new HataKaydi(iKayit.Baslik, iKayit.Aciklama, iKayit.KritikMi ?? false, iKayit.OlusturmaTarihi),
                "Arastirma" => new Arastirma(iKayit.Baslik, iKayit.Aciklama, iKayit.Konu ?? "Genel", iKayit.OlusturmaTarihi),
                _ => throw new GecersizIslemException($"Geçersiz iş türü: {iKayit.Tur}")
            };

            proje.IsKalemiEkle(isKalemi);

            if (iKayit.AtananCalisanId.HasValue && calisanIdHaritasi.TryGetValue(iKayit.AtananCalisanId.Value, out var hedefCalisan))
            {
                proje.Ata(isKalemi.Id, hedefCalisan.Id);
            }

            if (iKayit.Durum == IsDurumu.Tamamlandi)
            {
                proje.Tamamla(isKalemi.Id);
            }
        }

        return proje;
    }

    private sealed class KayitPaketi
    {
        public string ProjeAdi { get; set; } = string.Empty;
        public List<CalisanKaydi> Calisanlar { get; set; } = new();
        public List<IsKalemiKaydi> IsKalemleri { get; set; } = new();
    }

    private sealed class CalisanKaydi
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Unvan { get; set; } = string.Empty;
    }

    private sealed class IsKalemiKaydi
    {
        public string Tur { get; set; } = string.Empty;
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }
        public IsDurumu Durum { get; set; }
        public int? AtananCalisanId { get; set; }
        public int? Oncelik { get; set; }
        public bool? KritikMi { get; set; }
        public string? Konu { get; set; }
    }
}