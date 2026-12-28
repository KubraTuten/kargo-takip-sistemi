using System;

namespace KargoTakip.Modeller
{
    /// <summary>Kargo gönderen kişi. Telefonuyla tanınır; aynı müşterinin bütün kargoları aynı müşteri numarasını taşır.</summary>
    public class Musteri
    {
        public string Numara { get; }
        public string Ad { get; }

        /// <summary>10 haneli numara. Telefon alanı eklenmeden önce kaydedilen müşterilerde boştur.</summary>
        public string Telefon { get; }

        public Musteri(string numara, string ad, string telefon)
        {
            if (string.IsNullOrWhiteSpace(numara)) throw new ArgumentException("Müşteri numarası boş olamaz.");
            if (string.IsNullOrWhiteSpace(ad)) throw new ArgumentException("Gönderen adı boş olamaz.");
            Numara = numara;
            Ad = ad.Trim();
            Telefon = "";
            if (string.IsNullOrEmpty(telefon)) return;
            Telefon = Modeller.Telefon.Duzelt(telefon);
            if (Telefon == null) throw new ArgumentException("Telefonu 10 haneli yazın. Örnek: 0532 123 45 67");
        }
    }
}
