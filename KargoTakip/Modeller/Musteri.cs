using System;

namespace KargoTakip.Modeller
{
    /// <summary>Kargo gönderen kişi. Aynı müşterinin bütün kargoları aynı müşteri numarasını taşır.</summary>
    public class Musteri
    {
        public string Numara { get; }
        public string Ad { get; }

        public Musteri(string numara, string ad)
        {
            if (string.IsNullOrWhiteSpace(numara)) throw new ArgumentException("Müşteri numarası boş olamaz.");
            if (string.IsNullOrWhiteSpace(ad)) throw new ArgumentException("Gönderen adı boş olamaz.");
            Numara = numara;
            Ad = ad.Trim();
        }
    }
}
