using System.Globalization;

namespace KargoTakip.Servisler
{
    /// <summary>
    /// "2,5" ve "2.5" yazımlarının ikisini de 2,5 kilo olarak okur.
    /// decimal.Parse Türkçe ayarda noktayı binlik ayırıcı sayar ve "2.5" değerini 25 yapar.
    /// </summary>
    public static class AgirlikOkuyucu
    {
        public static bool Oku(string metin, out decimal agirlik)
        {
            string duz = (metin ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(duz, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out agirlik)
                && agirlik > 0;
        }
    }
}
