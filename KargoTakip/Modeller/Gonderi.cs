using System;

namespace KargoTakip.Modeller
{
    /// <summary>
    /// Bütün kargo türlerinin ortak sınıfı. Doğrudan nesnesi oluşturulamaz (soyut sınıf);
    /// türe göre değişen kısımları alt sınıflar tamamlar.
    /// </summary>
    public abstract class Gonderi : ITakipEdilebilir
    {
        public const decimal EnAzAgirlik = 0.01m;
        public const decimal EnCokAgirlik = 1000m;

        public string TakipNumarasi { get; }
        public Musteri Gonderen { get; }
        public string GonderenAdres { get; }
        public string AliciAd { get; }
        public string AliciAdres { get; }
        public decimal Agirlik { get; }
        public DateTime GonderimTarihi { get; }

        /// <summary>Dışarıdan yalnızca okunur; değiştirmenin tek yolu DurumGuncelle metodudur.</summary>
        public KargoDurum Durum { get; private set; }

        protected Gonderi(GonderiBilgisi bilgi)
        {
            if (bilgi == null) throw new ArgumentNullException(nameof(bilgi));
            if (bilgi.Gonderen == null) throw new ArgumentException("Gönderen bilgisi eksik.");
            if (bilgi.Agirlik < EnAzAgirlik || bilgi.Agirlik > EnCokAgirlik)
                throw new ArgumentException("Ağırlık 0,01 ile 1000 kilo arasında olmalı.");
            if (!Enum.IsDefined(typeof(KargoDurum), bilgi.Durum)) throw new ArgumentException("Tanımsız kargo durumu.");

            TakipNumarasi = Zorunlu(bilgi.TakipNumarasi, "Takip numarası");
            Gonderen = bilgi.Gonderen;
            GonderenAdres = Zorunlu(bilgi.GonderenAdres, "Gönderen adresi");
            AliciAd = Zorunlu(bilgi.AliciAd, "Alıcı adı");
            AliciAdres = Zorunlu(bilgi.AliciAdres, "Alıcı adresi");
            Agirlik = bilgi.Agirlik;
            GonderimTarihi = bilgi.GonderimTarihi;
            Durum = bilgi.Durum;
        }

        // Alt sınıfların tamamladığı kısımlar (çok biçimlilik).
        public abstract string Tur { get; }
        public abstract string Varis { get; }
        protected abstract decimal KiloUcreti { get; }

        /// <summary>Kendi ücret kuralı olan bir kargo türü bu metodu ezebilir.</summary>
        public virtual decimal TeslimatUcreti()
        {
            return Agirlik * KiloUcreti;
        }

        public void DurumGuncelle(KargoDurum yeniDurum)
        {
            KargoDurum? sonraki = Durum.Sonraki();
            if (sonraki == null)
                throw new InvalidOperationException("Teslim edilen kargonun durumu değiştirilemez.");
            if (yeniDurum != sonraki)
                throw new InvalidOperationException($"\"{Durum.Metin()}\" durumundaki kargo yalnızca \"{sonraki.Value.Metin()}\" yapılabilir.");
            Durum = yeniDurum;
        }

        public string TakipBilgisi()
        {
            return $"{TakipNumarasi} | {Tur} | {Gonderen.Ad} → {AliciAd} | {Varis} | {Durum.Metin()} | {Agirlik:0.##} kg | {TeslimatUcreti():0.00} TL";
        }

        protected static string Zorunlu(string deger, string alan)
        {
            if (string.IsNullOrWhiteSpace(deger)) throw new ArgumentException(alan + " boş olamaz.");
            return deger.Trim();
        }
    }
}
