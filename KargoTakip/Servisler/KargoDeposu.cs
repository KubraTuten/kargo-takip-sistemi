using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using KargoTakip.Modeller;

namespace KargoTakip.Servisler
{
    /// <summary>Gönderileri bir XML dosyasına yazar ve oradan okur.</summary>
    public class KargoDeposu
    {
        private readonly string dosya;

        public KargoDeposu(string dosya)
        {
            this.dosya = dosya;
        }

        public static string VarsayilanDosya => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KargoTakip", "kargolar.xml");

        public bool DosyaVarMi => File.Exists(dosya);

        public void Kaydet(KargoYonetici yonetici)
        {
            var kok = new XElement("kargolar");
            foreach (Gonderi g in yonetici.Gonderiler) kok.Add(Yaz(g));

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dosya)));
            // Önce geçici dosyaya yazılır; yazma yarıda kalırsa eski kayıtlar bozulmaz.
            string gecici = dosya + ".gecici";
            new XDocument(kok).Save(gecici);
            if (File.Exists(dosya)) File.Replace(gecici, dosya, null);
            else File.Move(gecici, dosya);
        }

        /// <exception cref="InvalidDataException">Dosya okunamıyor veya içeriği bozuk.</exception>
        public KargoYonetici Yukle()
        {
            var yonetici = new KargoYonetici();
            var musteriler = new Dictionary<string, Musteri>();
            try
            {
                foreach (XElement e in XDocument.Load(dosya).Root.Elements("kargo")) yonetici.Ekle(Oku(e, musteriler));
            }
            catch (Exception hata) when (hata is XmlException || hata is FormatException || hata is ArgumentException
                                         || hata is OverflowException || hata is InvalidOperationException)
            {
                throw new InvalidDataException("Kayıt dosyası bozuk: " + hata.Message, hata);
            }
            return yonetici;
        }

        /// <summary>Bozuk dosyayı silmeden kenara ayırır ve yeni adını döndürür.</summary>
        public string BozukDosyayiAyir()
        {
            string yeni = dosya + ".bozuk-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture);
            File.Move(dosya, yeni);
            return yeni;
        }

        private static XElement Yaz(Gonderi g)
        {
            var e = new XElement("kargo",
                new XAttribute("takipNo", g.TakipNumarasi),
                new XAttribute("durum", g.Durum.ToString()),
                new XAttribute("tarih", g.GonderimTarihi.ToString("s", CultureInfo.InvariantCulture)),
                new XAttribute("agirlik", g.Agirlik.ToString(CultureInfo.InvariantCulture)),
                new XElement("gonderen", new XAttribute("musteriNo", g.Gonderen.Numara), new XAttribute("ad", g.Gonderen.Ad), new XAttribute("telefon", g.Gonderen.Telefon), new XAttribute("adres", g.GonderenAdres)),
                new XElement("alici", new XAttribute("ad", g.AliciAd), new XAttribute("adres", g.AliciAdres)));

            if (g is YurticiKargo yurtici)
                e.Add(new XElement("yurtici", new XAttribute("il", yurtici.Il), new XAttribute("ilce", yurtici.Ilce)));
            else if (g is YurtdisiKargo yurtdisi)
                e.Add(new XElement("yurtdisi", new XAttribute("ulke", yurtdisi.Ulke), new XAttribute("gumrukKodu", yurtdisi.GumrukKodu)));
            else
                throw new NotSupportedException(g.GetType().Name + " türü kaydedilemiyor.");
            return e;
        }

        private static Gonderi Oku(XElement e, IDictionary<string, Musteri> musteriler)
        {
            XElement gonderen = Alt(e, "gonderen"), alici = Alt(e, "alici");
            string musteriNo = Oznitelik(gonderen, "musteriNo");
            Musteri musteri;
            if (!musteriler.TryGetValue(musteriNo, out musteri))
                musteriler[musteriNo] = musteri = new Musteri(musteriNo, Oznitelik(gonderen, "ad"), (string)gonderen.Attribute("telefon"));

            var bilgi = new GonderiBilgisi
            {
                TakipNumarasi = Oznitelik(e, "takipNo"),
                Durum = (KargoDurum)Enum.Parse(typeof(KargoDurum), Oznitelik(e, "durum")),
                GonderimTarihi = DateTime.ParseExact(Oznitelik(e, "tarih"), "s", CultureInfo.InvariantCulture),
                Agirlik = decimal.Parse(Oznitelik(e, "agirlik"), CultureInfo.InvariantCulture),
                Gonderen = musteri,
                GonderenAdres = Oznitelik(gonderen, "adres"),
                AliciAd = Oznitelik(alici, "ad"),
                AliciAdres = Oznitelik(alici, "adres")
            };

            XElement yurtici = e.Element("yurtici");
            if (yurtici != null) return new YurticiKargo(bilgi, Oznitelik(yurtici, "il"), Oznitelik(yurtici, "ilce"));
            XElement yurtdisi = Alt(e, "yurtdisi");
            return new YurtdisiKargo(bilgi, Oznitelik(yurtdisi, "ulke"), Oznitelik(yurtdisi, "gumrukKodu"));
        }

        private static XElement Alt(XElement e, string ad)
        {
            XElement alt = e.Element(ad);
            if (alt == null) throw new FormatException(ad + " bilgisi eksik.");
            return alt;
        }

        private static string Oznitelik(XElement e, string ad)
        {
            XAttribute a = e.Attribute(ad);
            if (a == null) throw new FormatException(ad + " bilgisi eksik.");
            return a.Value;
        }
    }
}
