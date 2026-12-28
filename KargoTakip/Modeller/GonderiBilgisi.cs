using System;

namespace KargoTakip.Modeller
{
    /// <summary>Her gönderide ortak olan bilgiler. Uzun parametre listeleri yerine tek nesne olarak taşınır.</summary>
    public class GonderiBilgisi
    {
        public string TakipNumarasi { get; set; }
        public Musteri Gonderen { get; set; }
        public string GonderenAdres { get; set; }
        public string AliciAd { get; set; }
        public string AliciAdres { get; set; }
        public decimal Agirlik { get; set; }
        public DateTime GonderimTarihi { get; set; } = DateTime.Now;
        public KargoDurum Durum { get; set; } = KargoDurum.Hazirlaniyor;
    }
}
