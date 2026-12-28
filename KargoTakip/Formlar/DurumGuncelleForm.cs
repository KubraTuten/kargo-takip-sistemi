using System;
using System.Windows.Forms;
using KargoTakip.Modeller;
using KargoTakip.Servisler;

namespace KargoTakip.Formlar
{
    /// <summary>Bir gönderiyi sıradaki duruma geçirir.</summary>
    public class DurumGuncelleForm : Form
    {
        private readonly KargoYonetici yonetici;
        private readonly TextBox txtTakipNo = Tema.Kutu(280);
        private readonly Label lblSimdiki = Tema.Etiket("");
        private readonly Label lblSonraki = Tema.Etiket("");
        private readonly Button btnGuncelle = Tema.Dugme("Durumu Güncelle", true);

        public DurumGuncelleForm(KargoYonetici yonetici, string takipNo)
        {
            this.yonetici = yonetici;
            Tema.PencereyeUygula(this, "Durum Güncelle");
            lblSonraki.Font = Tema.Kalin;

            var duzen = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Padding = new Padding(22, 18, 22, 18) };
            duzen.Controls.Add(Tema.Etiket("Takip numarası"), 0, 0);
            duzen.Controls.Add(txtTakipNo, 1, 0);
            duzen.Controls.Add(Tema.Etiket("Şu anki durum"), 0, 1);
            duzen.Controls.Add(lblSimdiki, 1, 1);
            duzen.Controls.Add(Tema.Etiket("Yeni durum"), 0, 2);
            duzen.Controls.Add(lblSonraki, 1, 2);
            Button btnVazgec = Tema.Dugme("Vazgeç", false);
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnGuncelle.Click += BtnGuncelle_Click;
            duzen.Controls.Add(Tema.DugmeSatiri(btnGuncelle, btnVazgec), 1, 3);
            Controls.Add(duzen);
            AcceptButton = btnGuncelle;
            CancelButton = btnVazgec;

            txtTakipNo.TextChanged += (s, e) => BilgileriGoster();
            txtTakipNo.Text = takipNo;
            BilgileriGoster();
        }

        private void BilgileriGoster()
        {
            Gonderi g = yonetici.Bul(txtTakipNo.Text);
            KargoDurum? sonraki = g?.Durum.Sonraki();
            lblSimdiki.Text = g != null ? g.Durum.Metin()
                : txtTakipNo.Text.Trim() == "" ? "Takip numarasını yazın" : "Bu numarada gönderi yok";
            lblSonraki.Text = sonraki?.Metin() ?? (g != null ? "Teslim edildi, değiştirilemez" : "-");
            btnGuncelle.Enabled = sonraki != null;
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            Gonderi g = yonetici.Bul(txtTakipNo.Text);
            g.DurumGuncelle(g.Durum.Sonraki().Value);
            DialogResult = DialogResult.OK;
        }
    }
}
