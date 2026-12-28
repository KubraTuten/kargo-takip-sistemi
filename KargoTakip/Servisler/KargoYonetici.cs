using System;
using System.Collections.Generic;
using System.Linq;
using KargoTakip.Modeller;

namespace KargoTakip.Servisler
{
    /// <summary>Gönderileri ve müşterileri yönetir. Listeler dışarıya yalnızca okunur olarak verilir.</summary>
    public class KargoYonetici
    {
        private const int IlkNumara = 1001;

        private readonly List<Gonderi> gonderiler = new List<Gonderi>();
        private readonly List<Musteri> musteriler = new List<Musteri>();

        public IReadOnlyList<Gonderi> Gonderiler => gonderiler.AsReadOnly();
        public IReadOnlyList<Musteri> Musteriler => musteriler.AsReadOnly();

        public Gonderi YurticiEkle(string gonderenAd, string gonderenTelefon, string gonderenAdres, string aliciAd, string aliciAdres,
                                   decimal agirlik, string il, string ilce)
        {
            return Ekle(new YurticiKargo(BilgiHazirla(gonderenAd, gonderenTelefon, gonderenAdres, aliciAd, aliciAdres, agirlik), il, ilce));
        }

        public Gonderi YurtdisiEkle(string gonderenAd, string gonderenTelefon, string gonderenAdres, string aliciAd, string aliciAdres,
                                    decimal agirlik, string ulke, string gumrukKodu)
        {
            return Ekle(new YurtdisiKargo(BilgiHazirla(gonderenAd, gonderenTelefon, gonderenAdres, aliciAd, aliciAdres, agirlik), ulke, gumrukKodu));
        }

        /// <summary>Hazır bir gönderiyi listeye alır. Aynı takip numarası ikinci kez eklenemez.</summary>
        public Gonderi Ekle(Gonderi gonderi)
        {
            if (gonderi == null) throw new ArgumentNullException(nameof(gonderi));
            if (Bul(gonderi.TakipNumarasi) != null)
                throw new InvalidOperationException(gonderi.TakipNumarasi + " takip numarası zaten kullanılıyor.");
            if (musteriler.All(m => m.Numara != gonderi.Gonderen.Numara)) musteriler.Add(gonderi.Gonderen);
            gonderiler.Add(gonderi);
            return gonderi;
        }

        /// <summary>Takip numarasıyla arar; büyük küçük harf ve baştaki, sondaki boşluklar önemsizdir.</summary>
        public Gonderi Bul(string takipNumarasi)
        {
            string aranan = (takipNumarasi ?? "").Trim();
            return gonderiler.FirstOrDefault(g => string.Equals(g.TakipNumarasi, aranan, StringComparison.OrdinalIgnoreCase));
        }

        public IReadOnlyList<Gonderi> MusterininGonderileri(string musteriNumarasi)
        {
            return gonderiler.Where(g => g.Gonderen.Numara == musteriNumarasi).ToList().AsReadOnly();
        }

        private GonderiBilgisi BilgiHazirla(string gonderenAd, string gonderenTelefon, string gonderenAdres, string aliciAd, string aliciAdres, decimal agirlik)
        {
            return new GonderiBilgisi
            {
                TakipNumarasi = "T" + SiradakiNumara(gonderiler.Select(g => g.TakipNumarasi), IlkNumara),
                Gonderen = MusteriBulVeyaOlustur(gonderenAd, gonderenTelefon),
                GonderenAdres = gonderenAdres,
                AliciAd = aliciAd,
                AliciAdres = aliciAdres,
                Agirlik = agirlik
            };
        }

        /// <summary>Müşteri telefonuyla tanınır; aynı adı taşıyan iki kişi karışmaz.</summary>
        private Musteri MusteriBulVeyaOlustur(string ad, string telefon)
        {
            if (string.IsNullOrWhiteSpace(telefon)) throw new ArgumentException("Gönderen telefonu boş olamaz.");
            var yeni = new Musteri("M" + SiradakiNumara(musteriler.Select(m => m.Numara), 1), ad, telefon);
            Musteri kayitli = musteriler.FirstOrDefault(m => m.Telefon == yeni.Telefon);
            if (kayitli == null) return yeni;
            if (!TurkceMetin.Esit(kayitli.Ad, yeni.Ad))
                throw new ArgumentException($"Bu telefon {kayitli.Ad} adına kayıtlı. Adı veya telefonu kontrol edin.");
            return kayitli;
        }

        /// <summary>Kullanılan en büyük numaranın bir fazlası; böylece aynı numara iki kez verilmez.</summary>
        private static int SiradakiNumara(IEnumerable<string> kullanilanlar, int ilk)
        {
            int enBuyuk = ilk - 1;
            foreach (string numara in kullanilanlar)
            {
                int sayi;
                if (int.TryParse(numara.Substring(1), out sayi) && sayi > enBuyuk) enBuyuk = sayi;
            }
            return enBuyuk + 1;
        }
    }
}
