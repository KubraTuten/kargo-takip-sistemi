using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using KargoTakip.Formlar;
using KargoTakip.Modeller;
using KargoTakip.Servisler;

namespace KargoTakip.Testler
{
    /// <summary>Ek paket gerektirmeyen testler. Biri bile kalırsa program hata koduyla kapanır.</summary>
    internal static class Program
    {
        private const string Tel = "0500 000 00 09", Tel2 = "0500 000 00 08";
        private static int gecen, kalan;

        [STAThread]
        private static int Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");
            if (args.Length == 2 && args[0] == "--ekran") return EkranGoruntuleri(args[1]);

            Test("Bin gönderinin takip numarası birbirinden farklı", () =>
            {
                var y = new KargoYonetici();
                for (int i = 0; i < 1000; i++) Yurtici(y, "Ali");
                return y.Gonderiler.Select(g => g.TakipNumarasi).Distinct().Count() == 1000 && y.Gonderiler[0].TakipNumarasi == "T1001";
            });
            Test("2.5 ve 2,5 aynı ağırlık okunuyor", () => Oku("2.5") == 2.5m && Oku("2,5") == 2.5m && Oku(" 3 ") == 3m);
            Test("Geçersiz ağırlıklar okunmuyor", () => new[] { "", null, "0", "-5", "abc", "1.2.3", "1,234.5" }.All(m => Oku(m) == null));
            Hata<ArgumentException>("Eksi ağırlıkla gönderi oluşturulamıyor", () => new KargoYonetici().YurticiEkle("a", Tel, "b", "c", "d", -5, "e", "f"));
            Hata<ArgumentException>("Aşırı büyük ağırlıkla gönderi oluşturulamıyor", () => new KargoYonetici().YurticiEkle("a", Tel, "b", "c", "d", 9999999999999999999999999999m, "e", "f"));
            Test("Ağırlık sınırları", () => Tartilir(0.01m) && Tartilir(1000m) && !Tartilir(0.004m) && !Tartilir(1000.01m));
            Hata<ArgumentException>("Boş alıcıyla gönderi oluşturulamıyor", () => new KargoYonetici().YurticiEkle("a", Tel, "b", " ", "d", 1, "e", "f"));
            Test("Başarısız ekleme listeyi değiştirmiyor", () =>
            {
                var y = new KargoYonetici();
                try { y.YurticiEkle("a", Tel, "b", "", "d", 1, "e", "f"); } catch (ArgumentException) { }
                return y.Gonderiler.Count == 0 && y.Musteriler.Count == 0;
            });
            Test("Ücret türe göre hesaplanıyor (çok biçimlilik)", () =>
            {
                var y = new KargoYonetici();
                Gonderi ic = y.YurticiEkle("a", Tel, "b", "c", "d", 2.5m, "e", "f"), dis = y.YurtdisiEkle("a", Tel, "b", "c", "d", 2.5m, "e", "f");
                return ic.TeslimatUcreti() == 50m && dis.TeslimatUcreti() == 125m;
            });
            Test("Durum sırayla ilerliyor", () =>
            {
                Gonderi g = Yurtici(new KargoYonetici(), "Ali");
                g.DurumGuncelle(KargoDurum.Yolda);
                g.DurumGuncelle(KargoDurum.TeslimEdildi);
                return g.Durum == KargoDurum.TeslimEdildi;
            });
            Hata<InvalidOperationException>("Adım atlanamıyor", () => Yurtici(new KargoYonetici(), "Ali").DurumGuncelle(KargoDurum.TeslimEdildi));
            Hata<InvalidOperationException>("Teslim edilen kargo geri alınamıyor", () =>
            {
                Gonderi g = Yurtici(new KargoYonetici(), "Ali");
                g.DurumGuncelle(KargoDurum.Yolda);
                g.DurumGuncelle(KargoDurum.TeslimEdildi);
                g.DurumGuncelle(KargoDurum.Hazirlaniyor);
            });
            Test("Aynı müşteri aynı numarayı alıyor", () =>
            {
                var y = new KargoYonetici();
                Gonderi a = Yurtici(y, "Işıl İnce"), b = Yurtici(y, " ışıl ince ", "+90 (500) 000-00-09"), c = Yurtici(y, "Veli", Tel2);
                return a.Gonderen == b.Gonderen && c.Gonderen.Numara == "M2" && y.MusterininGonderileri("M1").Count == 2;
            });
            Test("Aynı adı taşıyan iki kişi ayrı müşteri sayılıyor", () =>
            {
                var y = new KargoYonetici();
                Gonderi a = Yurtici(y, "Ahmet Yılmaz", Tel), b = Yurtici(y, "Ahmet Yılmaz", Tel2);
                return a.Gonderen.Numara == "M1" && b.Gonderen.Numara == "M2" && y.MusterininGonderileri("M1").Count == 1;
            });
            Hata<ArgumentException>("Bir telefon iki farklı ada kaydedilemiyor", () =>
            {
                var y = new KargoYonetici();
                Yurtici(y, "Ahmet");
                Yurtici(y, "Mehmet");
            });
            Test("Telefonun farklı yazımları aynı okunuyor", () =>
                new[] { "0532 123 45 67", "05321234567", "5321234567", "+90 532 123 45 67", "0090 5321234567", "905321234567", "(0532) 123-45-67" }
                    .All(t => Telefon.Duzelt(t) == "5321234567") && Telefon.Goster("5321234567") == "0532 123 45 67");
            Test("Geçersiz telefonlar kabul edilmiyor", () =>
                new[] { null, "", " ", "123", "0532 123 45 6", "0532 123 45 678", "0532 abc 45 67" }.All(t =>
                {
                    try { Yurtici(new KargoYonetici(), "Ali", t); return false; } catch (ArgumentException) { return Telefon.Duzelt(t) == null; }
                }));
            Test("Takip numarası küçük harfle de bulunuyor", () =>
            {
                var y = new KargoYonetici();
                Gonderi g = Yurtici(y, "Ali");
                return y.Bul(" t1001 ") == g && y.Bul("T9999") == null && y.Bul(null) == null;
            });
            Hata<NotSupportedException>("Liste dışarıdan değiştirilemiyor", () => ((System.Collections.IList)OrnekVeriler.Olustur().Gonderiler).Clear());

            string klasor = Path.Combine(Path.GetTempPath(), "KargoTakipTest-" + Guid.NewGuid().ToString("N"));
            var depo = new KargoDeposu(Path.Combine(klasor, "kargolar.xml"));
            Test("Kayıtlar dosyadan aynen geri geliyor", () =>
            {
                KargoYonetici once = OrnekVeriler.Olustur();
                once.YurticiEkle("Özel <\"&'> Ad", Tel, "Ş", "Ğ", "Ü", 0.25m, "İ", "ı");
                depo.Kaydet(once);
                depo.Kaydet(once);
                KargoYonetici sonra = depo.Yukle();
                return once.Gonderiler.Select(g => g.TakipBilgisi() + g.Gonderen.Numara + g.Gonderen.Telefon + g.GonderimTarihi.ToString("s"))
                    .SequenceEqual(sonra.Gonderiler.Select(g => g.TakipBilgisi() + g.Gonderen.Numara + g.Gonderen.Telefon + g.GonderimTarihi.ToString("s")))
                    && Yurtici(sonra, "Ahmet Yılmaz", "0500 000 00 01").TakipNumarasi == "T1006" && sonra.MusterininGonderileri("M1").Count == 3;
            });
            Test("Telefonsuz eski kayıtlar açılıyor", () =>
            {
                string dosya = Path.Combine(klasor, "kargolar.xml");
                File.WriteAllText(dosya, System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(dosya), " telefon=\"[^\"]*\"", ""));
                KargoYonetici eski = depo.Yukle();
                depo.Kaydet(eski);
                eski = depo.Yukle();
                using (new GonderiSorgulaForm(eski, "T1001"))
                    return eski.Gonderiler.Count == 5 && eski.Musteriler.All(m => m.Telefon == "") && Yurtici(eski, "Ahmet Yılmaz").Gonderen.Numara == "M5";
            });
            Test("Bozuk dosya silinmeden kenara ayrılıyor", () =>
            {
                File.WriteAllText(Path.Combine(klasor, "kargolar.xml"), "<kargolar><kargo takipNo='T1'/></kargolar>");
                try { depo.Yukle(); return false; } catch (InvalidDataException) { }
                return File.Exists(depo.BozukDosyayiAyir()) && !depo.DosyaVarMi;
            });
            Test("Pencereler açılabiliyor", () =>
            {
                KargoYonetici y = OrnekVeriler.Olustur();
                using (new AnaForm(y, depo)) using (new GonderiEkleForm(y)) using (new DurumGuncelleForm(y, "T1001")) using (new GonderiSorgulaForm(y, "T1001")) return true;
            });
            if (Directory.Exists(klasor)) Directory.Delete(klasor, true);

            Console.WriteLine($"\n{gecen}/{gecen + kalan} test geçti");
            return kalan == 0 ? 0 : 1;
        }

        private static Gonderi Yurtici(KargoYonetici y, string gonderen, string telefon = Tel)
        {
            return y.YurticiEkle(gonderen, telefon, "Adres", "Alıcı", "Adres", 1, "Elazığ", "Merkez");
        }

        private static decimal? Oku(string metin)
        {
            decimal a;
            return AgirlikOkuyucu.Oku(metin, out a) ? a : (decimal?)null;
        }

        private static bool Tartilir(decimal agirlik)
        {
            try { new KargoYonetici().YurticiEkle("a", Tel, "b", "c", "d", agirlik, "e", "f"); return true; }
            catch (ArgumentException) { return false; }
        }

        private static void Test(string ad, Func<bool> kosul)
        {
            string not = "";
            bool oldu = false;
            try { oldu = kosul(); } catch (Exception hata) { not = " -> " + hata; }
            if (oldu) gecen++; else kalan++;
            Console.WriteLine((oldu ? "TAMAM: " : "HATA : ") + ad + not);
        }

        private static void Hata<T>(string ad, Action is_) where T : Exception
        {
            Test(ad, () => { try { is_(); return false; } catch (T) { return true; } });
        }

        /// <summary>README için pencerelerin görüntüsünü alır.</summary>
        private static int EkranGoruntuleri(string klasor)
        {
            Application.EnableVisualStyles();
            Directory.CreateDirectory(klasor);
            KargoYonetici y = OrnekVeriler.Olustur();
            var depo = new KargoDeposu(Path.Combine(klasor, "kullanilmaz.xml"));
            Cek(new AnaForm(y, depo), Path.Combine(klasor, "ana-pencere.png"));
            Cek(new GonderiEkleForm(y), Path.Combine(klasor, "gonderi-ekle.png"));
            Cek(new DurumGuncelleForm(y, "T1001"), Path.Combine(klasor, "durum-guncelle.png"));
            Cek(new GonderiSorgulaForm(y, "T1001"), Path.Combine(klasor, "gonderi-sorgula.png"));
            return 0;
        }

        private static void Cek(Form form, string dosya)
        {
            using (form)
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(0, 0);
                form.Show();
                Application.DoEvents();
                using (var resim = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(resim, new Rectangle(0, 0, form.Width, form.Height));
                    resim.Save(dosya);
                }
            }
        }
    }
}
