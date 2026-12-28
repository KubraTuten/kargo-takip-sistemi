using System.Linq;

namespace KargoTakip.Modeller
{
    /// <summary>Türkiye telefon numaralarını tek biçime getirir: "0532 123 45 67" ve "+90 5321234567" aynı numaradır.</summary>
    public static class Telefon
    {
        /// <summary>Numaranın başında sıfır olmayan 10 hanesini döndürür. Numara geçersizse null döner.</summary>
        public static string Duzelt(string metin)
        {
            string s = new string((metin ?? "").Where(c => !char.IsWhiteSpace(c) && "-().".IndexOf(c) < 0).ToArray());
            if (s.StartsWith("+90")) s = s.Substring(3);
            else if (s.StartsWith("0090")) s = s.Substring(4);
            else if (s.StartsWith("90") && s.Length == 12) s = s.Substring(2);
            else if (s.StartsWith("0")) s = s.Substring(1);
            return s.Length == 10 && s[0] != '0' && s.All(c => c >= '0' && c <= '9') ? s : null;
        }

        /// <summary>10 haneli numarayı ekranda okunacak biçimde yazar: 0532 123 45 67</summary>
        public static string Goster(string numara)
        {
            return $"0{numara.Substring(0, 3)} {numara.Substring(3, 3)} {numara.Substring(6, 2)} {numara.Substring(8, 2)}";
        }
    }
}
