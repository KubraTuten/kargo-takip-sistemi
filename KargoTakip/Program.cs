using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using KargoTakip.Formlar;
using KargoTakip.Servisler;

namespace KargoTakip
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Aynı anda iki pencere açılırsa biri diğerinin kayıtlarının üzerine yazar.
            bool ilkAcilis;
            using (new Mutex(true, "KargoTakipSistemi", out ilkAcilis))
            {
                if (ilkAcilis) Calistir();
                else MessageBox.Show("Program zaten açık.", "Kargo Takip Sistemi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static void Calistir()
        {
            var depo = new KargoDeposu(KargoDeposu.VarsayilanDosya);
            try
            {
                Application.Run(new AnaForm(Baslat(depo), depo));
            }
            catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException)
            {
                MessageBox.Show("Kayıt dosyası açılamadı:\n" + hata.Message, "Kargo Takip Sistemi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static KargoYonetici Baslat(KargoDeposu depo)
        {
            if (!depo.DosyaVarMi) return OrnekVeriler.Olustur();
            try
            {
                return depo.Yukle();
            }
            catch (InvalidDataException hata)
            {
                string yedek = depo.BozukDosyayiAyir();
                MessageBox.Show(hata.Message + "\n\nBozuk dosya silinmedi, şuraya taşındı:\n" + yedek + "\n\nProgram boş listeyle açılacak.",
                    "Kargo Takip Sistemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return new KargoYonetici();
            }
        }
    }
}
