using System;
using System.Windows.Forms;
using KargoTakip.Modeller;
using KargoTakip.Servisler;

namespace KargoTakip.Formlar
{
    /// <summary>Yeni yurtiçi veya yurtdışı gönderi oluşturur.</summary>
    public class GonderiEkleForm : Form
    {
        private readonly KargoYonetici yonetici;
        private readonly ComboBox cmbTur = Tema.Secim(280, "Yurtiçi", "Yurtdışı");
        private readonly TextBox txtGonderenAd = Tema.Kutu(280);
        private readonly TextBox txtGonderenTelefon = Tema.Kutu(280);
        private readonly TextBox txtGonderenAdres = Tema.Kutu(280);
        private readonly TextBox txtAliciAd = Tema.Kutu(280);
        private readonly TextBox txtAliciAdres = Tema.Kutu(280);
        private readonly TextBox txtAgirlik = Tema.Kutu(280);
        private readonly TextBox txtEk1 = Tema.Kutu(280);
        private readonly TextBox txtEk2 = Tema.Kutu(280);
        private readonly Label lblEk1 = Tema.Etiket("İl");
        private readonly Label lblEk2 = Tema.Etiket("İlçe");

        public Gonderi YeniGonderi { get; private set; }

        public GonderiEkleForm(KargoYonetici yonetici)
        {
            this.yonetici = yonetici;
            Tema.PencereyeUygula(this, "Gönderi Ekle");

            var duzen = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Padding = new Padding(22, 18, 22, 18) };
            Satir(duzen, Tema.Etiket("Gönderi türü"), cmbTur);
            Satir(duzen, Tema.Etiket("Gönderen adı"), txtGonderenAd);
            Satir(duzen, Tema.Etiket("Gönderen telefonu"), txtGonderenTelefon);
            Satir(duzen, Tema.Etiket("Gönderen adresi"), txtGonderenAdres);
            Satir(duzen, Tema.Etiket("Alıcı adı"), txtAliciAd);
            Satir(duzen, Tema.Etiket("Alıcı adresi"), txtAliciAdres);
            Satir(duzen, lblEk1, txtEk1);
            Satir(duzen, lblEk2, txtEk2);
            Satir(duzen, Tema.Etiket("Ağırlık (kg)"), txtAgirlik);

            Button btnEkle = Tema.Dugme("Gönderi Ekle", true), btnVazgec = Tema.Dugme("Vazgeç", false);
            btnEkle.Click += BtnEkle_Click;
            btnVazgec.DialogResult = DialogResult.Cancel;
            duzen.Controls.Add(Tema.DugmeSatiri(btnEkle, btnVazgec), 1, duzen.RowCount);
            Controls.Add(duzen);
            AcceptButton = btnEkle;
            CancelButton = btnVazgec;

            cmbTur.SelectedIndexChanged += (s, e) => EkAlanlariAyarla();
        }

        private bool YurticiMi => cmbTur.SelectedIndex == 0;

        private void EkAlanlariAyarla()
        {
            lblEk1.Text = YurticiMi ? "İl" : "Ülke";
            lblEk2.Text = YurticiMi ? "İlçe" : "Gümrük kodu";
            txtEk1.Clear();
            txtEk2.Clear();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            decimal agirlik;
            if (!AgirlikOkuyucu.Oku(txtAgirlik.Text, out agirlik))
            {
                Tema.Uyar(this, "Ağırlığı sıfırdan büyük bir sayı olarak yazın. Örnek: 2,5");
                txtAgirlik.Focus();
                return;
            }
            try
            {
                YeniGonderi = YurticiMi
                    ? yonetici.YurticiEkle(txtGonderenAd.Text, txtGonderenTelefon.Text, txtGonderenAdres.Text, txtAliciAd.Text, txtAliciAdres.Text, agirlik, txtEk1.Text, txtEk2.Text)
                    : yonetici.YurtdisiEkle(txtGonderenAd.Text, txtGonderenTelefon.Text, txtGonderenAdres.Text, txtAliciAd.Text, txtAliciAdres.Text, agirlik, txtEk1.Text, txtEk2.Text);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException hata)
            {
                Tema.Uyar(this, hata.Message);
            }
        }

        private static void Satir(TableLayoutPanel duzen, Label etiket, Control kontrol)
        {
            int satir = duzen.RowCount++;
            duzen.Controls.Add(etiket, 0, satir);
            duzen.Controls.Add(kontrol, 1, satir);
        }
    }
}
