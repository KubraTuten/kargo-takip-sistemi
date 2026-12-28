using System.Globalization;

namespace KargoTakip.Servisler
{
    /// <summary>Büyük küçük harfi Türkçe kurallarına göre (I-ı, İ-i) yok sayan karşılaştırmalar.</summary>
    public static class TurkceMetin
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        public static bool Esit(string a, string b) => Kucuk(a) == Kucuk(b);
        public static bool Icerir(string metin, string aranan) => Kucuk(metin).Contains(Kucuk(aranan));
        private static string Kucuk(string s) => (s ?? "").Trim().ToLower(Turkce);
    }
}
