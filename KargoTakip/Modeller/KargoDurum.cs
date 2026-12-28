using System;

namespace KargoTakip.Modeller
{
    /// <summary>Bir kargonun geçtiği adımlar. Sıra önemlidir: kargo yalnızca bir sonraki adıma geçebilir.</summary>
    public enum KargoDurum
    {
        Hazirlaniyor,
        Yolda,
        TeslimEdildi
    }

    public static class KargoDurumUzantilari
    {
        /// <summary>Durumun ekranda görünen adı.</summary>
        public static string Metin(this KargoDurum durum)
        {
            switch (durum)
            {
                case KargoDurum.Hazirlaniyor: return "Hazırlanıyor";
                case KargoDurum.Yolda: return "Yolda";
                case KargoDurum.TeslimEdildi: return "Teslim Edildi";
                default: throw new ArgumentOutOfRangeException(nameof(durum), "Tanımsız kargo durumu.");
            }
        }

        /// <summary>Sıradaki durum. Kargo teslim edildiyse null döner.</summary>
        public static KargoDurum? Sonraki(this KargoDurum durum)
        {
            switch (durum)
            {
                case KargoDurum.Hazirlaniyor: return KargoDurum.Yolda;
                case KargoDurum.Yolda: return KargoDurum.TeslimEdildi;
                default: return null;
            }
        }
    }
}
